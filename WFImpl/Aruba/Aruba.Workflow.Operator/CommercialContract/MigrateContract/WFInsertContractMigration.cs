using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFInsertContractMigration : WorkflowBase<DTO.InsertCommercialContractMigrationRequest, ReadModel.CommercialContractNullWorkflowResult, NullWorkflowOperationValidator<DTO.InsertCommercialContractMigrationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFInsertContractMigration(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertContractMigration(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}