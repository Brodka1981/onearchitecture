using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberIdentityDocumentSelfVerification : WorkflowBase<DTO.FiberIdentityDocumentSelfVerificationRequest, ReadModel.FiberIdentityDocumentSelfVerificationRequestResult, NullWorkflowOperationValidator<DTO.FiberIdentityDocumentSelfVerificationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberIdentityDocumentSelfVerification(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberIdentityDocumentSelfVerificationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberIdentityDocumentSelfVerification(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
