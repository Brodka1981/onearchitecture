using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFEnqueueSslCertificatesRenovation : WorkflowBase<EnqueueSslCertificatesRenovation, EnqueueSslCertificatesRenovationResult, NullWorkflowOperationValidator<EnqueueSslCertificatesRenovation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }


        public WFEnqueueSslCertificatesRenovation(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPEnqueueSslCertificatesRenovation(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}