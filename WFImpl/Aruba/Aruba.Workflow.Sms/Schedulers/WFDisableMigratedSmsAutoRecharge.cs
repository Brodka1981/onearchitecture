using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Sms
{
    public class WFDisableMigratedSmsAutoRecharge : WorkflowBase<DTO.DisableMigratedSmsAutoRecharge, ReadModel.DisableMigratedSmsAutoRechargeResult, NullWorkflowOperationValidator<DTO.DisableMigratedSmsAutoRecharge>>
    {
        public override bool CanReverse
        { get { return false; } }
        public override bool CanRetry
        { get { return true; } }

        public WFDisableMigratedSmsAutoRecharge(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDisableMigratedSmsAutoRecharge(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}