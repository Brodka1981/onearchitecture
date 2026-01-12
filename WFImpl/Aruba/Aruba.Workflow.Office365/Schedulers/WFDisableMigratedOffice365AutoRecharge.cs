using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFDisableMigratedOffice365AutoRecharge : WorkflowBase<DTO.DisableMigratedOffice365AutoRecharge, ReadModel.DisableMigratedOffice365AutoRechargeResult, NullWorkflowOperationValidator<DTO.DisableMigratedOffice365AutoRecharge>>
    {
        public override bool CanReverse
        { get { return false; } }
        public override bool CanRetry
        { get { return true; } }

        public WFDisableMigratedOffice365AutoRecharge(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDisableMigratedOffice365AutoRecharge(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}