using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberDocumentExpiredToOperator : WorkflowBase<DTO.FiberDocumentExpiredParameter, ReadModel.ProcessFiberDocumentExpiredToOperatorResult, NullWorkflowOperationValidator<DTO.FiberDocumentExpiredParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFNotifyFiberDocumentExpiredToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberDocumentExpiredParameter operationParameter = Parameter;

            steps.Add(new OPNotifyFiberDocumentExpiredToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}