using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.MigrationKit.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit
{
    public class WFProvisionOpenFiber : WorkflowBase<DTO.MigrationKitProvisionOpenFiberParameters, ReadModel.MigrationKitProvisionOpenFiberResult, NullWorkflowOperationValidator<DTO.MigrationKitProvisionOpenFiberParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFProvisionOpenFiber(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPProvisionOpenFiber(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
