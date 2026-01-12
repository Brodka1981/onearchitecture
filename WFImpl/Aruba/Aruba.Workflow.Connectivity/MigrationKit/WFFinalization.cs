using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.MigrationKit.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit
{
    public class WFFinalization : WorkflowBase<DTO.MigrationKitFinalizationParameters,
        ReadModel.MigrationKitFinalizationResult, 
        NullWorkflowOperationValidator<DTO.MigrationKitFinalizationParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFFinalization(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPFinalization(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
