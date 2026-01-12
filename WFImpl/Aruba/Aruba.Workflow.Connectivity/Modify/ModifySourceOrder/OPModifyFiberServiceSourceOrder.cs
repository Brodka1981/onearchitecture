using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.Connectivity
{
    public class OPModifyFiberServiceSourceOrder : OperationBase<Business.DTO.FiberServiceSourceOrderRequest, bool, NullWorkflowOperationValidator<Business.DTO.FiberServiceSourceOrderRequest>>

    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Reverse()
        {
        }
        public OPModifyFiberServiceSourceOrder(Business.DTO.FiberServiceSourceOrderRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            
            var service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEACTIVATIONPROBLEM_SERVICE_NOT_FOUND.AddPar(Parameter.ServiceId));
                throw new Exception(string.Format("Service not found for id {0}", Parameter.ServiceId));
            }

            deliveryModelInterface.SetFiberServiceOrderCustomerType(Parameter.ServiceId, (int)Parameter.FiberServiceOrderCustomerTypeId);
        }
    }
}
