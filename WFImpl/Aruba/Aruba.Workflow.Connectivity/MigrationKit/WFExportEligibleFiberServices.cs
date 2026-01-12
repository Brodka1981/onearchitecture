using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.MigrationKit.Operations;
using Aruba.Workflow.Connectivity.MigrationKit.Validators;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit
{
    public class WFExportEligibleFiberServices : WorkflowBase<DTO.MigrationKitEligibleFiberServicesParameters, ReadModel.MigrationKitExportCsvResponse, WFExportEligibleFiberServicesValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFExportEligibleFiberServices(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPExportEligibleFiberServices(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}