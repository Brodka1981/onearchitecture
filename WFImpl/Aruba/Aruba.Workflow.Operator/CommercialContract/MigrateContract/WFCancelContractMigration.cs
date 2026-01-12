using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFCancelContractMigration : WorkflowBase<DTO.CancelCommercialContractMigrationRequest, ReadModel.CommercialContractNullWorkflowResult, NullWorkflowOperationValidator<DTO.CancelCommercialContractMigrationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCancelContractMigration(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPCancelContractMigration(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}