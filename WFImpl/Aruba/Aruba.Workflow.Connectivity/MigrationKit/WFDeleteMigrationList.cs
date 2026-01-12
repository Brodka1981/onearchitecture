using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.MigrationKit.Operations;
using Aruba.Workflow.Connectivity.MigrationKit.Validators;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit
{
    public class WFDeleteMigrationList : WorkflowBase<DTO.MigrationKitDeleteListRequest, ReadModel.MigrationKitDeleteListResponse, WFDeleteMigrationListValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFDeleteMigrationList(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPDeleteMigrationList(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
