using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberServiceMiseVoucherInfo : WorkflowBase<Business.DTO.SetFiberServiceMiseVoucherInfoRequest, bool, NullWorkflowOperationValidator<Business.DTO.SetFiberServiceMiseVoucherInfoRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPModifyFiberServiceMiseVoucherInfo(Parameter));

            return steps;
        }

        public WFUpdateFiberServiceMiseVoucherInfo(MessageBrokerRequest message) : base(message) { }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) {}
    }
}
