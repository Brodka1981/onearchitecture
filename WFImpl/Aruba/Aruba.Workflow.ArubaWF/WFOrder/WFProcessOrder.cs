using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;


namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class WFProcessOrder : WorkflowBase<DTO.ProcessableOrder, bool, NullWorkflowOperationValidator<DTO.ProcessableOrder>>
    {
        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFProcessOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPModifyOrder(new ModifiedOrderStatus
            {
                 OrderCode  = Parameter.OrderCode,
                 OrderStatusID = DTO.Enums.OrderStatus.Processing,
            }));
            steps.Add(new OPChargeCbaCreditAccount(operationPar));
            //steps.Add(new OPRaiseInsertOrderBillingEvent(new OrderBillingEvent 
            //{
            //     OrderCode = Parameter.OrderCode,
            //}));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFActivateContract",
                new DTO.ContractToActivation { OrderCode = Parameter.OrderCode });
        }
    }
}
