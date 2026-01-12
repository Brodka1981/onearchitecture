using System.Linq;
using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.Workflow.ArubaWF.WFOrder;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFSignalledPostPayment : WorkflowBase<DTO.SignalledPayment, int, PostSignalledPaymentValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFSignalledPostPayment(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPostSignalledPayment(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }

        public override void ExecuteNextWorkflowAsync()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFOrder.WFProcessOrder",
                new DTO.ProcessableOrder
                {
                    OrderCode = Parameter.OrderCode,
                    AmountToCharge = Parameter.Amount,
                });
        }
    }
}


