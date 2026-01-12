using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class WFDocFlyImportRenewRemainder : WorkflowBase<DTO.RemainderSetup, bool?, NullWorkflowOperationValidator<DTO.RemainderSetup>>
    {
        public WFDocFlyImportRenewRemainder(MessageBrokerRequest message) : base(message)
        { }

        public override bool CanRetry => true;

        public override bool CanReverse => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var operationParameter = Parameter;

            var steps = new ObservableCollection<IOperationBase>
            {
                new OPDocFlyImportRenewRemainder(operationParameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
