using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPRetrieveUnpaidOrders : OperationBase<CustAreaUnpaidOdersTypeRequest, CustAreaUnpaidOrdersResponse, NullWorkflowOperationValidator<CustAreaUnpaidOdersTypeRequest>>
    {
        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }

        public OPRetrieveUnpaidOrders(CustAreaUnpaidOdersTypeRequest parameter) : base(parameter)
        {
            _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
        }

        public override void Reverse() { }
        public override void Run()
        {
            Result = new CustAreaUnpaidOrdersResponse
            {
                Succeeded = true,
                ErrorCode = null,
                ErrorMessage = string.Empty,
                ServiceId = null,
                UnpaidOrders = null,                
            };

            if (Parameter == null)
            {
                Result.ErrorMessage = "order type null";
                Result.Succeeded = false;
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(Parameter.OrderType))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_RETRIEVEUNPAID, "Invalid order type: null or empty");

                if (Parameter.Days <= default(int))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_RETRIEVEUNPAID, string.Concat("Invalid duration days: ", Parameter.Days));

                Result.UnpaidOrders = new System.Collections.Generic.List<int>(_technoCommModelInterface.RetrieveUnpaidOrders(
                    orderType: Parameter.OrderType,
                    days: Parameter.Days
                    ));
            }
            catch (WorkflowOperationException wex)
            {
                Result.ErrorMessage = wex.GetDescription();
                Result.Succeeded = false;
            }
            catch (Exception e)
            {
                Result.ErrorMessage = e.Message;
                Result.Succeeded = false;
            }

        }
    }
}
