using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPCheckInstallationSslCertificatesAsync : OperationBase<SslCertificatesCheckInstallationAsync, SslCertificatesCheckInstallationResult, NullWorkflowOperationValidator<SslCertificatesCheckInstallationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly DELIVERY_ReadModelInterface Delivery_ReadModelInterface;
        private readonly DELIVERY_ModelInterface Delivery_ModelInterface;
        private readonly ArubaTechnorailDAL TechnorailDAL;
        private readonly HostingTypeRecognizer HostingTypeRecognizer;

        private readonly GetSslCertificateToBeCheckedInstallationItem CertificateToBeCheckedInstallation;

        private int MaxAttempt { get; set; }
        private int MinDelayMilliseconds { get; set; }
        private int MaxDelayMilliseconds { get; set; }

        public OPCheckInstallationSslCertificatesAsync(SslCertificatesCheckInstallationAsync parameter)
            : base(parameter)
        {
            this.Result = new SslCertificatesCheckInstallationResult();

            this.Delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.Delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            this.TechnorailDAL = new ArubaTechnorailDAL();
            this.HostingTypeRecognizer = new HostingTypeRecognizer();

            this.CertificateToBeCheckedInstallation = parameter.CertificateToBeCheckedInstallation;

            int _maxAttempt;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_MaxAttempt"], out _maxAttempt);
            this.MaxAttempt = _maxAttempt > 0 ? _maxAttempt : 30;

            int _minDelayMilliseconds;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_MinDelayMilliseconds"], out _minDelayMilliseconds);
            this.MinDelayMilliseconds = _minDelayMilliseconds > 0 ? _minDelayMilliseconds : 2000;

            int _maxDelayMilliseconds;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_MaxDelayMilliseconds"], out _maxDelayMilliseconds);
            this.MaxDelayMilliseconds = _maxDelayMilliseconds > 0 ? _maxDelayMilliseconds : 300000;
        }

        public override void Run()
        {
            try
            {
                SslCertificateRenewalAsync sslCertificateRenewalObjectSerialized;
                XmlSerializer serializer = new XmlSerializer(typeof(SslCertificateRenewalAsyncLog));
                string _message = string.Empty;

                using (TextReader reader = new StringReader(CertificateToBeCheckedInstallation.ObjectSerialized))
                {
                    sslCertificateRenewalObjectSerialized = (SslCertificateRenewalAsyncLog)serializer.Deserialize(reader);
                }

                _message += "Domain " + sslCertificateRenewalObjectSerialized.DomainName + " . ";

                if (CertificateToBeCheckedInstallation.NewServiceId.HasValue)
                {
                    bool _toCheck = false;
                    SslCertificateServicesResult sslCertificateServicesResult = Delivery_ReadModelInterface.GetSslCertificateService(CertificateToBeCheckedInstallation.NewServiceId.Value);

                    if ((sslCertificateServicesResult.DeactivatedOnUtc.HasValue && sslCertificateServicesResult.DeactivatedOnUtc <= DateTime.Now)
                        || (sslCertificateServicesResult.ExpiresOnUtc.HasValue && sslCertificateServicesResult.ExpiresOnUtc <= DateTime.Now))
                    {
                        _message += "The certificate " + CertificateToBeCheckedInstallation.NewServiceId.Value + " is expired, it is not possible to continue. ";
                    }
                    else
                    {
                        switch (sslCertificateServicesResult.SslCertificateServiceStatusID)
                        {
                            case (int)SslCertificateServiceStatus.Renewing: // to check  ---si
                            case (int)SslCertificateServiceStatus.Renewed: // to check  ---si
                            case (int)SslCertificateServiceStatus.Generated: // to check  ---si
                                _toCheck = true;
                                break;
                            case (int)SslCertificateServiceStatus.Generating: //no
                            case (int)SslCertificateServiceStatus.Revoking: //no
                            case (int)SslCertificateServiceStatus.Revoked: //no
                            case (int)SslCertificateServiceStatus.Suspending: //no
                            case (int)SslCertificateServiceStatus.Suspended: //no
                            case (int)SslCertificateServiceStatus.Reactivating: //no
                            case (int)SslCertificateServiceStatus.Reactivated: //no
                            case (int)SslCertificateServiceStatus.Cancelled: //no
                            case (int)SslCertificateServiceStatus.ToBeRevoke: //no
                            case (int)SslCertificateServiceStatus.GeneratingError: //no
                            case (int)SslCertificateServiceStatus.RevokingError: //no
                            case (int)SslCertificateServiceStatus.GeneratingErrorBlackList: //no
                            case (int)SslCertificateServiceStatus.RenewingError: //no
                            case (int)SslCertificateServiceStatus.RenewingErrorBlackList: //no
                            default:
                                _toCheck = false;
                                break;
                        }

                        _message += "Certificate in status " + sslCertificateServicesResult.SslCertificateServiceStatusID.ToString() + " - " + Enum.GetName(typeof(SslCertificateServiceStatus), sslCertificateServicesResult.SslCertificateServiceStatusID) + ". ";

                        if (!_toCheck)
                        {
                            _message += "The domain is not to be checked. ";
                        }
                        else
                        {
                            _message += "The domain is to be checked. ";

                            // Get all active items
                            List<SslCertificateRenewal.Installation> allActiveItems = TechnorailDAL.ArubaTechnorailContext
                                .USP_SSLGetInstallDomainsByDomainName(sslCertificateRenewalObjectSerialized.DomainName)
                                .Select(p => new SslCertificateRenewal.Installation()
                                {
                                    DomainName = sslCertificateRenewalObjectSerialized.DomainName,
                                    HostingType = HostingTypeRecognizer.GetSslCertificateInstallServiceHostingType(
                                                                                        p.DomainName,
                                                                                        p.DomainName_Installing,
                                                                                        (SslCertificateInstallServiceHostingType)p.HostingType),
                                    IdDominio = p.IdDominio,
                                    IdDominioTerzoLivello = p.IdDominioTerzoLivello,
                                    IdArticolo = p.IdArticolo,
                                    DomainName_Installing = p.DomainName_Installing
                                })
                                .ToList();

                            if (allActiveItems.Any())
                            {
                                // Get current installations
                                var currentInstallation = Delivery_ReadModelInterface.GetSslCertificateInstallServices(null, null, null, CertificateToBeCheckedInstallation.NewServiceId.Value);
                                List<SslCertificateRenewal.Installation> allCurrentInstallations = currentInstallation
                                    .Select(p => new SslCertificateRenewal.Installation()
                                    {
                                        DomainName = sslCertificateRenewalObjectSerialized.DomainName,
                                        HostingType = (SslCertificateInstallServiceHostingType)
                                            p.SslCertificateInstallServiceHostingTypeID,
                                        IdDominio = p.IdDominio,
                                        IdDominioTerzoLivello = p.IdDominioTerzoLivello,
                                        IdArticolo = p.IdArticolo,
                                        DomainName_Installing = p.DomainName,
                                        IdStatus = p.SslCertificateInstallServiceStatusID // is not known in the previous step
                                    })
                                    .Distinct()
                                    .ToList();

                                // Check if domain is blocked
                                bool _domainBlocked = TechnorailDAL.Is_DomainBlocked_By_OrderID(CertificateToBeCheckedInstallation.OrderId.Value);

                                foreach (SslCertificateRenewal.Installation activeItem in allActiveItems)
                                {
                                    if (_domainBlocked && activeItem.HostingType == SslCertificateInstallServiceHostingType.Linux) // If hostingType linux and domain is block -> Nothing to do
                                    {
                                        _message += "The host " + activeItem.DomainName_Installing + " is blocked, HostingType Linux. It is not possible to continue. ";
                                    }
                                    else
                                    {
                                        bool toInstall = false;
                                        if (allCurrentInstallations.Contains(activeItem))  // Check in all current installations
                                        {
                                            // Check status
                                            int? _status = allCurrentInstallations.Where(x => x.Equals(activeItem)).Select(y => y.IdStatus).FirstOrDefault();
                                            if (_status.HasValue)
                                            {
                                                // Install only in case of error
                                                switch (_status)
                                                {
                                                    case (int)SslCertificateInstallServiceStatus.Provisioning: // install
                                                    case (int)SslCertificateInstallServiceStatus.ProvisioningError: // install
                                                        toInstall = true;
                                                        break;
                                                    case (int)SslCertificateInstallServiceStatus.Provisioned:  // don't install
                                                    case (int)SslCertificateInstallServiceStatus.Unprovisioning: // don't install
                                                    case (int)SslCertificateInstallServiceStatus.Unprovisioned: // don't install
                                                    case (int)SslCertificateInstallServiceStatus.UnprovisioningError: // don't install
                                                        break;
                                                }
                                                _message += "Host " + activeItem.DomainName_Installing + ", the installation has status " + _status.Value.ToString() + " - " + Enum.GetName(typeof(SslCertificateInstallServiceStatus), _status.Value) + ". ";
                                            }
                                            else
                                            {
                                                _message += "Host " + activeItem.DomainName_Installing + ", the installation has not status. ";
                                            }
                                        }
                                        else if (OperationsCommon.VerifyCertificateWithOpenSSL(activeItem.DomainName, activeItem.DomainName_Installing, activeItem.HostingType)) // Active but not installed
                                        {
                                            toInstall = true;
                                            _message += "Host " + activeItem.DomainName_Installing + ", service active but without installation. ";
                                        }

                                        if (toInstall)
                                        {
                                            var sslCertificateInstallation = new SslCertificateInstallation
                                            {
                                                CompanyCode = sslCertificateRenewalObjectSerialized.CompanyCode,
                                                CustomerCode = sslCertificateRenewalObjectSerialized.CustomerCode,
                                                ServiceID = CertificateToBeCheckedInstallation.NewServiceId.Value,
                                                DomainName = sslCertificateRenewalObjectSerialized.DomainName,
                                                DomainName_Installing = activeItem.DomainName_Installing,
                                                HostingType = activeItem.HostingType,
                                                Note = sslCertificateRenewalObjectSerialized.Notes,
                                                UserIns = sslCertificateRenewalObjectSerialized.UserIns,
                                                CodiceFiscale = sslCertificateRenewalObjectSerialized.CodiceFiscale,
                                                Email = sslCertificateRenewalObjectSerialized.Email,
                                                IdArticolo = activeItem.IdArticolo,
                                                IdDominio = activeItem.IdDominio,
                                                IdDominioTerzoLivello = activeItem.IdDominioTerzoLivello,
                                                Name = sslCertificateRenewalObjectSerialized.Name,
                                                Surname = sslCertificateRenewalObjectSerialized.Surname,
                                                PartitaIva = sslCertificateRenewalObjectSerialized.PartitaIva,
                                                IsRenew = true,
                                                SkipEmailNotification = true
                                            };

                                            _message += "Host " + activeItem.DomainName_Installing + " has not the installation, Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificate called. ";

                                            var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                                                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificate",
                                                sslCertificateInstallation);

                                            if (wfResult.Success)
                                            {
                                                _message += "Installation done. ";
                                            }
                                            else
                                            {
                                                _message += "Installation failed. Some error occurred during the installation. ";
                                            }
                                        }
                                        else
                                        {
                                            _message += "Check OK. ";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _message += "There aren't active items on domain. ";
                            }
                        }
                    }
                }
                else
                {
                    _message += "The domain is not to be checked, the new ServiceId is not available. ";
                }

                // Update of log
                Delivery_ModelInterface.SslUpdateRenewLogWithCheckInstallation(CertificateToBeCheckedInstallation.LogId, sslCertificateRenewalObjectSerialized.DomainName, _message, MaxAttempt, MinDelayMilliseconds, MaxDelayMilliseconds);
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATES_CHECK_RENEW_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
