using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Order;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFMakeVoiceRecharge : WorkflowBase<DTO.FiberServiceVoiceRechargeRequest, ReadModel.FiberServiceVoiceRechargeResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceRechargeRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFMakeVoiceRecharge(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPSaveOrderVoiceRecharge(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}