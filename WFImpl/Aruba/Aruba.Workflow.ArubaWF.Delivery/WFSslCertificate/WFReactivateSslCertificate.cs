using System.Collections.ObjectModel;
using System.Linq;

using Aruba.MessageBrokerSystem.Entities;

using Aruba.Interfaces.ReadModel;

using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;


namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFReactivateSslCertificate : WorkflowBase<SslCertificateReactivation, SslCertificateReactivationResult, WFReactivateSslCertificateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public SslCertificateServicesResult SslCertificateServicesResult;

        private DELIVERY_ReadModelInterface delivery_ReadModelInterface;

        public WFReactivateSslCertificate(MessageBrokerRequest message)
            : base(message)
        {
            this.delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            this.SslCertificateServicesResult = this.delivery_ReadModelInterface
                    .GetSslCertificateServices(this.Parameter.DomainName, null);
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {               
                Status = Business.DTO.Enums.SslCertificateServiceStatus.Reactivating,
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:

                    ((OPChangeSslCertificateServiceStatus)operation).Parameter.ServiceID =
                        this.SslCertificateServicesResult.ServiceID;

                    break;
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFReactivateSslCertificateAsync",
                 new SslCertificateReactivationAsync
                 {
                     CompanyCode = this.Parameter.CompanyCode,
                     CustomerCode = this.Parameter.CustomerCode,
                     DomainName = this.Parameter.DomainName,
                     ServiceID = this.SslCertificateServicesResult.ServiceID,
                     CA_Certificate_ID = this.SslCertificateServicesResult.CA_Certificate_ID,
                 });
        }

        public override SslCertificateReactivationResult GetResult()
        {
            return new SslCertificateReactivationResult { };
        }
    }
}
