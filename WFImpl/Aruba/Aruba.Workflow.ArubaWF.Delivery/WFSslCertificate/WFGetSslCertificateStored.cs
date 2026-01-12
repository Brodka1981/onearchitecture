using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFGetSslCertificateStored : WorkflowBase<SslCertificateStoredQuery, SslCertificateStoredQueryResult, NullWorkflowOperationValidator<SslCertificateStoredQuery>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFGetSslCertificateStored(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPGetSslCertificateStored(Parameter),
            };
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
            }
        }
    }
}
