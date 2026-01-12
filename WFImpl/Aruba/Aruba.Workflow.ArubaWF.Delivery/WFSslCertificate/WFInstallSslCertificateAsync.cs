using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFInstallSslCertificateAsync : WorkflowBase<SslCertificateInstallationAsync, SslCertificateInstallationResult, WFInstallSslCertificateAsyncValidator>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return _canretry; } }

        public SslCertificateServicesResult SslCertificateServicesResult
        {
            get
            {
                if (_SslCertificateServicesResult == null)
                {
                    var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    _SslCertificateServicesResult = delivery_ReadModelInterface
                      .GetSslCertificateService(this.Parameter.ServiceID);
                }
                return _SslCertificateServicesResult;
            }
        }
        private SslCertificateServicesResult _SslCertificateServicesResult;

        public WFInstallSslCertificateAsync(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Note
            }));

            steps.Add(new OPGetSslCertificateStored(new SslCertificateStoredQuery
            {
                ServiceID_Install = this.Parameter.ServiceID_Installing,
                DomainName = this.Parameter.DomainName,
                CSR_ID = this.Parameter.CSR_ID,
            }));

            steps.Add(new OPMakeSslCertificateProvision(new SslCertificateProvisioning
            {
                ServiceID_Install = this.Parameter.ServiceID_Installing,
                DomainName = this.Parameter.DomainName,
                CSR_ID = this.Parameter.CSR_ID,
                DomainName_Installing = this.Parameter.DomainName_Installing,
                HostingType = this.Parameter.HostingType,
                IsRenew = this.Parameter.IsRenew,
                ProvisioningIpAddress = this.Parameter.ProvisioningIpAddress
            }));

            steps.Add(new OPVerifySslCertificateProvision(new SslCertificateProvisionVerification
            {
                ServiceID_Install = this.Parameter.ServiceID_Installing,
                DomainName = this.Parameter.DomainName,
                DomainName_Install = this.Parameter.DomainName_Installing,
                HostingType = this.Parameter.HostingType,
                Certificate_SerialNumber = this.Parameter.Certificate_SerialNumber,
                ProvisioningIpAddress = this.Parameter.ProvisioningIpAddress
            }));

            if (!this.Parameter.SkipForceSsl && !this.Parameter.IsRenew)
            {
                steps.Add(new OPSetHttpsRedirect(new SetHttpsRedirect
                {
                    ServiceID_Install = this.Parameter.ServiceID_Installing,
                    DomainName = this.Parameter.DomainName,
                    DomainName_Install = this.Parameter.DomainName_Installing,
                    HostingType = this.Parameter.HostingType,
                    ProvisioningIpAddress = this.Parameter.ProvisioningIpAddress,
                    Enabled = true
                }));
            }            

            steps.Add(new OPChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
            {
                ServiceID_Install = this.Parameter.ServiceID_Installing,
                Status = Business.DTO.Enums.SslCertificateInstallServiceStatus.Provisioned,
                Operator = this.Parameter.UserIns
            }));

            if (!this.Parameter.SkipEmailNotification)
            {
                steps.Add(new OPSendMailSslCertificateInstallationAsync(new SslCertificateInstallationSendMailAsync
                {
                    SslCertificateInstallationAsync = this.Parameter,
                    ExpiresOnUtc = this.SslCertificateServicesResult.ExpiresOnUtc
                }));
            }

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            OPMakeSslCertificateProvision opMakeSslCertificateProvision = null;
           
            switch (CurrentStepNumber)
            {
                case 3:

                    var opGetSslCertificateStored = previousOperation as OPGetSslCertificateStored;

                    opMakeSslCertificateProvision = operation as OPMakeSslCertificateProvision;
                    opMakeSslCertificateProvision.Parameter.Certificate_PEM = opGetSslCertificateStored.Result.Certificate_PEM;
                    opMakeSslCertificateProvision.Parameter.Certificate_PFX = opGetSslCertificateStored.Result.Certificate_PFX;
                    opMakeSslCertificateProvision.Parameter.Certificate_PFX_EXPORT_PASSWORD = opGetSslCertificateStored.Result.Certificate_PFX_EXPORT_PASSWORD;
                    break;
         
                case 6:
                case 7:
                 
                    var opSendMailSslCertificateInstallationAsync = operation as OPSendMailSslCertificateInstallationAsync;
                    if (opSendMailSslCertificateInstallationAsync != null)
                    {
                        if (Parameter.HostingType == SslCertificateInstallServiceHostingType.Epages)
                        {
                            opMakeSslCertificateProvision = GetStepOperation<OPMakeSslCertificateProvision>();

                            opSendMailSslCertificateInstallationAsync.Parameter.ProvisionedItems =
                                opMakeSslCertificateProvision.EpagesWrapper.ProvisionedItems;
                        }
                        return;
                    }

                    break;
            }
        }

        public override SslCertificateInstallationResult GetResult()
        {
            return new SslCertificateInstallationResult
            {
            };
        }

        public override void Validate()
        {
            try
            {
                base.Validate();
            }
            catch (WorkflowOperationException e)
            {
                if (e.SystemException != null)
                {
                    var WorkflowOperationException = e.SystemException as SslWorkflowOperationException;
                    _canretry &= WorkflowOperationException.CanRetry;
                }
                throw;
            }
        }
    }
}
