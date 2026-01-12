using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.ObjectModel;
namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class WFOrderPaymentRemind : WorkflowBase<DTO.OrderPaymentRemind, List<ReadModel.OrderPaymentRemindResult>, NullWorkflowOperationValidator<DTO.OrderPaymentRemind>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFOrderPaymentRemind(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPOrderPaymentRemind(Parameter));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
