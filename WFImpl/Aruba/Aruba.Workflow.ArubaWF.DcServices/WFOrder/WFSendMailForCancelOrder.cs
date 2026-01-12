using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOrder
{
    public class WFSendMailForCancelOrder : WorkflowBase<DTO.SendMailForCancelOrderInfo, DTO.SendMailForCancelOrderResult, NullWorkflowOperationValidator<DTO.SendMailForCancelOrderInfo>>
    {

        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFSendMailForCancelOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;

            steps.Add(new OPSendMailForCancelOrder(operationPar));

            return steps;
        }
        
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
