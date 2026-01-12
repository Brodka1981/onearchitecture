using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterBoxStorageStartExpiredServiceDeletion : WorkflowBase<DTO.MyDatacenterBoxStorageStartExpiredServiceDeletionParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageStartExpiredServiceDeletionParameter>>
    {
        public WFMyDatacenterBoxStorageStartExpiredServiceDeletion(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterBoxStorageStartExpiredServiceDeletion(operationPar));
            return steps;
        }

        public override bool GetResult()
        {
            var result = GetStepOperation<OPMyDatacenterBoxStorageStartExpiredServiceDeletion>().Result;
            return result.Success;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
