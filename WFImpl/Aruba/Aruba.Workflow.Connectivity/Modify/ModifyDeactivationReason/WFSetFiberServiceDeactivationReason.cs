using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSetFiberServiceDeactivationReason : WorkflowBase<DTO.SetFiberDeactivationReasonRequest, ReadModel.SetFiberDeactivationReasonRequestResult, WFSetFiberServiceDeactivationReasonValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSetFiberServiceDeactivationReason(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.SetFiberDeactivationReasonRequest operationParameter = Parameter;

            steps.Add(new OPSetFiberServiceDeactivationReason(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}