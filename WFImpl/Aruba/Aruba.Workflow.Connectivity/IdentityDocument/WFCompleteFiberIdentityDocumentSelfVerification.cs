using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCompleteFiberIdentityDocumentSelfVerification : WorkflowBase<DTO.FiberIdentityDocumentSelfVerificationCompletionRequest, ReadModel.FiberIdentityDocumentSelfVerificationCompletionResult, NullWorkflowOperationValidator<DTO.FiberIdentityDocumentSelfVerificationCompletionRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCompleteFiberIdentityDocumentSelfVerification(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberIdentityDocumentSelfVerificationCompletionRequest operationParameter = Parameter;

            steps.Add(new OPCompleteFiberIdentityDocumentSelfVerification(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
