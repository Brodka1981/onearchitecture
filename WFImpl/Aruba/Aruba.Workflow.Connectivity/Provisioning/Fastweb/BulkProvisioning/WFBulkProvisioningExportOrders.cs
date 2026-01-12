using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class WFBulkProvisioningExportOrders : WorkflowBase<DTO.FWBulkProvisioningExportOrdersParameters, ReadModel.FWBulkProvisioningExportOrdersResult, NullWorkflowOperationValidator<DTO.FWBulkProvisioningExportOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFBulkProvisioningExportOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            DTO.FWBulkProvisioningExportOrdersParameters operationParameter = Parameter;

            steps.Add(new OPBulkProvisioningExportOrders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}