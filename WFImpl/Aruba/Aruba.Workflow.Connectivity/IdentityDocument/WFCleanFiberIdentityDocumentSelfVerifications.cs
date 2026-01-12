using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCleanFiberIdentityDocumentSelfVerifications : WorkflowBase<DTO.CleanFiberIdentityDocumentSelfVerificationsParameter, ReadModel.CleanFiberIdentityDocumentSelfVerificationsResult, NullWorkflowOperationValidator<DTO.CleanFiberIdentityDocumentSelfVerificationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCleanFiberIdentityDocumentSelfVerifications(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.CleanFiberIdentityDocumentSelfVerificationsParameter operationParameter = Parameter;

            steps.Add(new OPCleanFiberIdentityDocumentSelfVerifications(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
