using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterBoxStorageProvisioningCallbackEnqueuer : WorkflowBase<DTO.MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter>>
    {
        public WFMyDatacenterBoxStorageProvisioningCallbackEnqueuer(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterBoxStorageProvisioningCallbackEnqueuer(operationPar));
            return steps;
        }

        public override bool GetResult()
        {
            var result = GetStepOperation<OPMyDatacenterBoxStorageProvisioningCallbackEnqueuer>().Result;
            return result.Success;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
