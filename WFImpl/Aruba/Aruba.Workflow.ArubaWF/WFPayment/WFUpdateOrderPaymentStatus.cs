using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
   public class WFUpdateOrderPaymentStatus : WorkflowBase<UpdateOrderPaymentStatus, bool, NullWorkflowOperationValidator<UpdateOrderPaymentStatus>>
    {
       public override bool CanReverse { get { return true; } }
       public override bool CanRetry { get { return true; } }

       public WFUpdateOrderPaymentStatus(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdateOrderPaymentStatus(Parameter));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
