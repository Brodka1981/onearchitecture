using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberServiceDismissions : WorkflowBase<DTO.ProcessFiberServiceDismissionsParameter, ReadModel.ProcessFiberServiceDismissionsResult, NullWorkflowOperationValidator<DTO.ProcessFiberServiceDismissionsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberServiceDismissions(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberServiceDismissionsParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberServiceDismissions(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}