using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFOrder
{

    public class WFProcessOrderStatus : WorkflowBase<DTO.ProcessOrderStatus, ReadModel.ProcessOrderStatusResult, ProcessOrderStatusValidator>
    {

        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFProcessOrderStatus(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSetOrderPaymentStatus(operationPar));
            steps.Add(new OPUpdateOrderStatus(operationPar));
            steps.Add(new OPChargeCbaCreditAccount(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }


        public override void ExecuteNextWorkflowAsync()
        {
            // prepare parameter and call ExecuteNextWorkflowAsync
            ExecuteNextWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFActivateContract",
                new DTO.ContractToActivation { OrderCode = Parameter.OrderCode });
        }

    }
}
