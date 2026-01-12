using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System.Linq;
using System;
using System.Text;

namespace Aruba.Workflow.ESecurity
{
    public class OPFinalizeOrder : OperationBase<ESecurityMultiOrder, string, NullWorkflowOperationValidator<ESecurityMultiOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly DELIVERY_ModelInterface _deliveryModelInterface;

        public OPFinalizeOrder(ESecurityMultiOrder parameter, DELIVERY_ModelInterface deliveryModelInterface, TECHNO_COMM_ModelInterface technoCommModelInterface) : base(parameter)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _deliveryModelInterface = deliveryModelInterface;
        }

        public override void Run()
        {
            Result = null;

            if (Parameter == null)
                return;

            if (Parameter.OrdersInserted != null && Parameter.OrdersInserted.Any())
            {
                //Create multiorder
                var distinctOrders = Parameter.OrdersInserted.Distinct().ToList();
                if (distinctOrders.Count > 1)
                {
                    var multiOrderId = new TECHNO_COMM_ReadModelInterface(UserContext).GetNewIdMultiOrdine();
                    _technoCommModelInterface.InsertMultiorder(distinctOrders, multiOrderId);
                    Result = multiOrderId;
                }
                else
                    Result = distinctOrders.First().ToString();
            }

            _technoCommModelInterface.CommitTransaction();

            if (Parameter.VouchersUsed != null && Parameter.VouchersUsed.Any())
            {
                var voucherModelInterface = new VOUCHER_ModelInterface(UserContext);
                foreach (var voucherUsed in Parameter.VouchersUsed)
                {
                    //Result contains MultiOrder or Order
                    voucherUsed.Order.Code = Result;
                    voucherModelInterface.CreateVoucherDiscountUsed(voucherUsed);
                }
            }

            //Add orders in delivery order queue
            if (Parameter.ServiceOrdersToProcess != null)
            {
                foreach (var order in Parameter.ServiceOrdersToProcess)
                {
                    _deliveryModelInterface.AddServiceOrdersToProcess(order);

                    if (Parameter.SetOrderProccesed)
                        _deliveryModelInterface.MarkServiceOrderAsProcessed(order.ServiceId, order.OrderId);
                }
            }

            _deliveryModelInterface.CommitTransaction();

        }

        public override void Reverse()
        {
            var msg = new StringBuilder();

            try
            {
                _deliveryModelInterface.RollbackTransaction();
            }
            catch (Exception d)
            {
                msg.AppendLine($"Failed _deliveryModelInterface.RollbackTransaction : {d.Message}");
            }

            try
            {
                _technoCommModelInterface.RollbackTransaction();
            }
            catch (Exception t)
            {
                msg.AppendLine($"Failed _technoCommModelInterface.RollbackTransaction : {t.Message}");
            }

            if (Parameter.OrdersInserted != null)
            {
                foreach (var orderId in Parameter.OrdersInserted.Distinct().ToList())
                    try
                    {
                        _technoCommModelInterface.CancelOrder(orderId);
                    }
                    catch (Exception o)
                    {
                        msg.AppendLine($"Failed CancelOrder for OrderId: {orderId} - {o.Message}");
                    }
            }

            // blank result
            Result = null;

            if (msg.Length > 0)
                throw new Exception(msg.ToString());
        }
    }
}