using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class WFModifyOrder : WorkflowBase<DTO.ModifiedOrderStatus, bool, NullWorkflowOperationValidator<DTO.ModifiedOrderStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFModifyOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPModifyOrder(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (Parameter.OrderStatusID == DTO.Enums.OrderStatus.ToBeProcessed)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFOrder.WFProcessOrder",
                    new DTO.ProcessableOrder
                    {
                        OrderCode = Parameter.OrderCode,
                    });
            }
        }
    }
}
