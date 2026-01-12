using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFInvoice;
using Aruba.Workflow.Connectivity.Order;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCreateCustomOrder : WorkflowBase<DTO.FiberServiceCreateCustomOrderRequest, ReadModel.FiberServiceCreateCustomOrderResponse, WFCreateCustomOrderValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFCreateCustomOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPCreateCustomOrder(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}