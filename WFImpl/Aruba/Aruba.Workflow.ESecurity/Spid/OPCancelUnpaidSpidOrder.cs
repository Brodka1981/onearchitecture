using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPCancelUnpaidSpidOrder : OperationBase<OPCancelUnpaidSpidOrderRequest,
                                                         List<CustAreaOrderResponse>,
                                                         NullWorkflowOperationValidator<OPCancelUnpaidSpidOrderRequest>
                                                        >
    {

        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }
        public override void Reverse() { }

        public OPCancelUnpaidSpidOrder(ISpidBusinessLayer spidBl, OPCancelUnpaidSpidOrderRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(ISpidBusinessLayer)));
            _spidBl = spidBl;
        }

        public override void Run()
        {
            bool success;
            string descErr;
            Result = new List<CustAreaOrderResponse>();

            if (Parameter == null || Parameter.OrdersToDelete == null || !Parameter.OrdersToDelete.Any())
            {
                Result.Add(new CustAreaOrderResponse
                {
                    ErrorMessage = "List of IDOrders is null or empty",
                    OrderId = null,
                    Succeeded = false
                });
                return;
            }

            Parameter.OrdersToDelete.ForEach(order =>
            {
                descErr = null;
                success = false;

                try
                {
                    // for debug, skip this
                    if (!_spidBl.CheckOrderIsNotPayed(order.OrderID.ToString()))
                        throw new Exception(string.Concat(order.OrderID, " Order is Payed"));
                    // for debug, skip this

                    success = _spidBl.CancelOrder(order.OrderID, order.IsMultiOrder);

                    if (!success)
                        descErr = "Order has not been deleted";
                }
                catch (Exception ex)
                {
                    success = false;
                    descErr = string.Concat("Error : ", ex.ToString(), " StackTrace : " , ex.StackTrace);
                }

                Result.Add(new CustAreaOrderResponse
                {
                    ErrorMessage = descErr,
                    OrderId = order.OrderID,
                    Succeeded = success
                });
            });


        }

    }
}
