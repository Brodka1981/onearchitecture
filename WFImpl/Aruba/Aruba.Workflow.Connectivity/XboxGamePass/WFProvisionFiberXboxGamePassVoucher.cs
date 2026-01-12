using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProvisionFiberXboxGamePassVoucher : WorkflowBase<DTO.ProvisionFiberXboxGamePassVoucherRequest, ReadModel.ProvisionFiberXboxGamePassVoucherResult, NullWorkflowOperationValidator<DTO.ProvisionFiberXboxGamePassVoucherRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProvisionFiberXboxGamePassVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProvisionFiberXboxGamePassVoucher(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}