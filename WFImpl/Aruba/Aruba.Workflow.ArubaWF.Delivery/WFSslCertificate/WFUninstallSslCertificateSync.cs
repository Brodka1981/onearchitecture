using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery
{
    public class WFUninstallSslCertificateSync : WorkflowBase<SslCertificateUninstallationAsync, SslCertificateUninstallationResult, WFUninstallSslCertificateAsyncValidator>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return _canretry; } }
        
        public SslCertificateServicesResult SslCertificateServicesResult;
        private DELIVERY_ReadModelInterface delivery_ReadModelInterface;

        public WFUninstallSslCertificateSync(MessageBrokerRequest message) : base(message) 
        {
            this.delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.SslCertificateServicesResult = this.delivery_ReadModelInterface
                .GetSslCertificateService(this.Parameter.ServiceID);
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPMakeSslCertificateUnprovision(new SslCertificateUnprovisioning
            {
                ServiceID_Uninstalling = this.Parameter.ServiceID_Uninstalling,
                DomainName = this.Parameter.DomainName,
                DomainName_Uninstalling = this.Parameter.DomainName_Uninstalling,
                HostingType = this.Parameter.HostingType,
            }));

            steps.Add(new OPVerifySslCertificateUnprovision(new SslCertificateProvisionVerification
            {
                ServiceID_Install = this.Parameter.ServiceID_Uninstalling,
                DomainName = this.Parameter.DomainName,
                DomainName_Install = this.Parameter.DomainName_Uninstalling,
                HostingType = this.Parameter.HostingType
                
            }));

            steps.Add(new OPChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
            {
                ServiceID_Install = this.Parameter.ServiceID_Uninstalling,
                Status = Business.DTO.Enums.SslCertificateInstallServiceStatus.Unprovisioned,
                Operator = this.Parameter.UserIns,
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    ((OPVerifySslCertificateUnprovision)operation).Parameter.Certificate_SerialNumber = this.SslCertificateServicesResult.Certificate_SerialNumber;
                    break;
            }
        }

        public override SslCertificateUninstallationResult GetResult()
        {
            return new SslCertificateUninstallationResult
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
