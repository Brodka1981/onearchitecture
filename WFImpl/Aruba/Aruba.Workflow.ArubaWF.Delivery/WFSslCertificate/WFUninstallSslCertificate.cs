using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFUninstallSslCertificate : WorkflowBase<SslCertificateUninstallation, SslCertificateUninstallationResult, WFUninstallSslCertificateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public SslCertificateInstallServicesResult SslCertificateInstallServicesResult
        {
            get
            {
                if (_SslCertificateInstallServicesResult == null)
                {
                    var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    _SslCertificateInstallServicesResult = delivery_ReadModelInterface
                        .GetSslCertificateInstallServices(this.Parameter.DomainName_Uninstalling,
                            (int)this.Parameter.HostingType, null, this.Parameter.ServiceID)
                        .Single();
                }
                return _SslCertificateInstallServicesResult;
            }
        }
        private SslCertificateInstallServicesResult _SslCertificateInstallServicesResult;

        public WFUninstallSslCertificate(MessageBrokerRequest message)
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetSslCertificateInstallServiceHostingType(new GetSslCertificateInstallServiceHostingType
            {
                DomainName = this.Parameter.DomainName,
                DomainName_Install = this.Parameter.DomainName_Uninstalling,
                HostingType = this.Parameter.HostingType,
                UnprovisioningIpAddress = this.Parameter.UnprovisioningIpAddress,
                ProvisioningDomainIP = this.Parameter.UnprovisioningIpAddress
            }));

            steps.Add(new OPChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
            {
                ServiceID_Install = this.SslCertificateInstallServicesResult.ServiceID,
                Status = Business.DTO.Enums.SslCertificateInstallServiceStatus.Unprovisioning,
                UserIpAddress = Parameter.UserIpAddress,
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                Operator = Parameter.UserIns
            }));

            steps.Add(new OPUninstallSslCertificate(new SslCertificateUninstallationAsync
            {
                CompanyCode = this.Parameter.CompanyCode,
                CustomerCode = this.Parameter.CustomerCode,
                DomainName = this.Parameter.DomainName,
                DomainName_Uninstalling = this.Parameter.DomainName_Uninstalling,
                ServiceID = (int)this.SslCertificateInstallServicesResult.ParentServiceID,
                ServiceID_Uninstalling = this.SslCertificateInstallServicesResult.ServiceID,
                Notes = this.Parameter.DomainName_Uninstalling + " - " + this.Parameter.Notes,
                UserIns = this.Parameter.UserIns,
                SkipEmailNotification = this.Parameter.SkipEmailNotification
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var opUninstallSslCertificate = operation as OPUninstallSslCertificate;
            if (opUninstallSslCertificate != null)
            {
                var opGetSslCertificateInstallServiceHostingType =
                     GetStepOperation<OPGetSslCertificateInstallServiceHostingType>();

                opUninstallSslCertificate.Parameter.HostingType = opGetSslCertificateInstallServiceHostingType == null ||
                    opGetSslCertificateInstallServiceHostingType?.Result == null ? this.Parameter.HostingType :
                       (SslCertificateInstallServiceHostingType)opGetSslCertificateInstallServiceHostingType.Result.HostingType;

                return;
            }
        }

        public override SslCertificateUninstallationResult GetResult()
        {
            return new SslCertificateUninstallationResult { };
        }

    }
}
