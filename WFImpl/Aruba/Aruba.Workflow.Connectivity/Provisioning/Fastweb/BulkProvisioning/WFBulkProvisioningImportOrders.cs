using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class WFBulkProvisioningImportOrders : WorkflowBase<DTO.FWBulkProvisioningImportOrdersParameters, ReadModel.FWBulkProvisioningImportOrdersResult, NullWorkflowOperationValidator<DTO.FWBulkProvisioningImportOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFBulkProvisioningImportOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            DTO.FWBulkProvisioningImportOrdersParameters operationParameter = Parameter;

            steps.Add(new OPBulkProvisioningImportOrders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}