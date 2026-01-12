using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.Connectivity
{
    public class WFProcessVoiceRechargeOrders : WorkflowBase<DTO.ProcessVoiceRechargeOrdersParameters, ReadModel.ProcessVoiceRechargeOrdersResult, NullWorkflowOperationValidator<DTO.ProcessVoiceRechargeOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessVoiceRechargeOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPProcessVoiceRechargeOrders(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
