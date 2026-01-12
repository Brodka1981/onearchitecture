using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFSendMailForOrder : WorkflowBase<DTO.SendMailForOrderInfo, ReadModel.PostNotificationEventResult, NullWorkflowOperationValidator<DTO.SendMailForOrderInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSendMailForOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSendMailForOrder(operationPar));
            return steps;
        }
        
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
