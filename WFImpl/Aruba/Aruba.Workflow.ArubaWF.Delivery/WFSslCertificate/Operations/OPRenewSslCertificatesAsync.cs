using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Technorail.DAL;
using System;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPRenewSslCertificatesAsync : OperationBase<SslCertificatesRenovation, SslCertificatesRenovationResult, NullWorkflowOperationValidator<SslCertificatesRenovation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly DELIVERY_ModelInterface _delivery_ModelInterface;
        private readonly ServiceWrapper.HostingTypeRecognizer _hostingTypeRecognizer;

        public OPRenewSslCertificatesAsync(SslCertificatesRenovation parameter)
            : base(parameter)
        {
            _delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            _hostingTypeRecognizer = new ServiceWrapper.HostingTypeRecognizer();
        }

        public override void Run()
        {
            var processId = Guid.NewGuid().ToString();
            var technorailDAL = new ArubaTechnorailDAL();
            var deliveryModel = new DELIVERY_ReadModelInterface(UserContext);

            /* Get all Expiring certificate in next 7 days (lesser than 8 days or 192 HH) */
            var expiringCerts = deliveryModel.GetExpiringSslCertificateServices(new GetExpiringSslCertificateServicesQuery
            {
                ExpireBeforeHours = Convert.ToInt32(ConfigurationManager.AppSettings["SslCertificate_Renew_ExpireBeforeHours"]),
            });

            foreach (var itemCert in expiringCerts.SslCertificateServices)
            {
                var log = new SslCertificateRenewLog()
                {
                    ProcessId = processId,
                    DomainName = itemCert.DomainName,
                    ServiceId = itemCert.ServiceID,
                    StartTime = DateTime.UtcNow,
                    HasError = false
                };

                try
                {
                    // For each services load technorail service order and check Expiring date
                    var ordineHosting = technorailDAL.ArubaTechnorailContext.USP_SSLRenew_OrdineHosting(itemCert.DomainName).SingleOrDefault();

                    /*  1) The order is not null
                        2) The expiration date is valid (it should always be)
                        3) We are not at the limit of the grace period
                    NB: the limit is -1 day with respect to when the automatic revocation console runs x*/

                    if (ordineHosting != null && ordineHosting.DataScadenza.HasValue)
                    {
                        var canRenew = OperationsCommon.DomainCanRenew(itemCert.DomainName, ordineHosting.DataScadenza.Value.Date);
                        if (canRenew)
                        {
                            // get old certificate
                            var sslCertificateServicesResult = deliveryModel.GetSslCertificateService(itemCert.ServiceID);

                            // Check if certificate is provisioned (get domains with installed certificates)
                            var oldItems = deliveryModel.GetSslCertificateInstallServices(null, null, null, itemCert.ServiceID);
                            var installItems = oldItems.Where(s => s.SslCertificateInstallServiceStatusID == (int)SslCertificateInstallServiceStatus.Provisioned ||
                                                                   s.SslCertificateInstallServiceStatusID == (int)SslCertificateInstallServiceStatus.ProvisioningError)
                                                    .Select(p => new SslCertificateRenewal.Installation()
                                                    {
                                                        DomainName = sslCertificateServicesResult.DomainName,
                                                        HostingType = (SslCertificateInstallServiceHostingType)p.SslCertificateInstallServiceHostingTypeID,
                                                        IdDominio = p.IdDominio,
                                                        IdDominioTerzoLivello = p.IdDominioTerzoLivello,
                                                        IdArticolo = p.IdArticolo,
                                                        DomainName_Installing = p.DomainName
                                                    }).Distinct().ToList();

                            var activeItems = technorailDAL.ArubaTechnorailContext.USP_SSLGetInstallDomainsByDomainName(itemCert.DomainName).ToList();

                            log.OrderId = ordineHosting.IDOrdine;
                            log.ExpiryDate = ordineHosting.DataScadenza;

                            // Create installation new info
                            if (activeItems != null && activeItems.Count > 0)
                            {
                                var currentInstallations = activeItems.Select(p => new SslCertificateRenewal.Installation()
                                {
                                    DomainName = sslCertificateServicesResult.DomainName,
                                    HostingType = _hostingTypeRecognizer.GetSslCertificateInstallServiceHostingType(
                                        p.DomainName,
                                        p.DomainName_Installing,
                                        (SslCertificateInstallServiceHostingType)p.HostingType
                                    ),
                                    IdDominio = p.IdDominio,
                                    IdDominioTerzoLivello = p.IdDominioTerzoLivello,
                                    IdArticolo = p.IdArticolo,
                                    DomainName_Installing = p.DomainName_Installing
                                })
                                  // analyze interections of 2 lists (previous installations and active services). Linux == LinuxNew in this comparison
                                  .Where(t =>
                                    installItems.Exists(i =>
                                        i.DomainName == t.DomainName &&
                                        (i.DomainName_Installing == t.DomainName_Installing
                                            || i.HostingType == SslCertificateInstallServiceHostingType.BaseKit) &&
                                        (i.HostingType == t.HostingType
                                            || i.HostingType == SslCertificateInstallServiceHostingType.Linux && t.HostingType == SslCertificateInstallServiceHostingType.LinuxNew
                                            || i.HostingType == SslCertificateInstallServiceHostingType.LinuxNew && t.HostingType == SslCertificateInstallServiceHostingType.Linux
                                        )
                                    )).ToList();

                                var sslCertificateRenewalAsync = new SslCertificateRenewalAsync()
                                {
                                    CompanyCode = itemCert.CompanyCode,
                                    CustomerCode = ordineHosting.IDAnagrafica.ToString(),
                                    DomainName = itemCert.DomainName,
                                    Installations = currentInstallations.ToArray(),
                                    CA_Certificate_ID = sslCertificateServicesResult.CA_Certificate_ID,
                                    ServiceID = sslCertificateServicesResult.ServiceID,
                                    Name = ordineHosting.Name,
                                    Surname = ordineHosting.Surname,
                                    CodiceFiscale = ordineHosting.CodiceFiscale,
                                    PartitaIva = ordineHosting.PartitaIva,
                                    Email = ordineHosting.Email,
                                    SkipEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                                    SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                                    Notes = string.Format("Rinnovo automatico ordine {0} data scadenza dominio {1} ServiceId {2}", ordineHosting.IDOrdine, ordineHosting.DataScadenza.Value.ToLocalTime(), sslCertificateServicesResult.ServiceID),
                                    UserIns = this.Parameter.UserIns
                                };

                                // Activate WFRenewSslCertificatesAsync workflow
                                var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                                    "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificatesAsync",
                                    sslCertificateRenewalAsync);
                                if (wfResult != null && !wfResult.Success)
                                    throw new ApplicationException($"ExecuteWorkflowAsync error:{wfResult.ResultMessage}");

                                log.HasInstallation = (currentInstallations != null && currentInstallations.Count > 0);

                                var renewLog = new SslCertificateRenewalAsyncLog(sslCertificateRenewalAsync) { MessageID = ParentWorkflow?.Message?.MessageId };
                                log.ObjectSerialized = renewLog.XmlSerializeObject();
                            }
                            else
                            {
                                // Caso in cui il certificato sarebbe da rinnovare ma non c'è una installazione in stato 2
                                log.HasInstallation = false;
                            }
                        }
                        else
                        {
                            OperationsCommon.SetDomainNotValid(_delivery_ModelInterface, itemCert.ServiceID, log);
                        }
                    }
                    else
                    {
                        OperationsCommon.SetDomainNotValid(_delivery_ModelInterface, itemCert.ServiceID, log);
                    }
                }
                catch (Exception ex)
                {
                    log.Error = ex.ToString();
                    log.HasError = true;
                }
                finally
                {
                    log.EndTime = DateTime.UtcNow;
                    this._delivery_ModelInterface.SslInsertRenewLog(log.ProcessId, log.StartTime, log.EndTime, log.ServiceId, log.DomainName, log.OrderId, log.ExpiryDate, log.HasInstallation, log.DomainExpiredOrNotValidOrder, log.ObjectSerialized, log.HasError, log.Error);
                }
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
