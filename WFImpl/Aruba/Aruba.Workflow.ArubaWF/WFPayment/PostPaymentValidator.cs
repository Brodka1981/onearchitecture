using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class PostPaymentValidator : WorkflowOperationValidatorBase<DTO.Payment>
    {
        public override void Validate(DTO.Payment body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_DATA_REQUIRED);

            if (body.Amount < 0)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_AMOUNT_REQUIRED);
            }

            if (body.CreditDate > DateTime.Now || body.PaymentDate > DateTime.Now)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_DATE_OUT_OF_RANGE);
            }

            switch(body.PaymentTypeCode.ToUpperInvariantSmart())
            {
                case Consts.PaymentTypeCodes.CreditCard:
                    if (String.IsNullOrEmpty(body.AuthorizationCode)) 
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_AUTHORIZATION_CODE_REQUIRED);
                    }
                    break;
                case Consts.PaymentTypeCodes.PayPal:
                    if (String.IsNullOrEmpty(body.TransactionID))
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_TRANSACTION_ID_REQUIRED);
                    }
                    break;
                case Consts.PaymentTypeCodes.WireTransfer:
                    if (String.IsNullOrEmpty(body.BankTransactionCode))
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_BANK_TRANSACTIONCODE_REQUIRED);
                    }
                    break;
                case Consts.PaymentTypeCodes.NonPrecompiledPaymentSlip:
                case Consts.PaymentTypeCodes.PrecompiledPaymentSlip:
                    if (String.IsNullOrEmpty(body.PostalSlipRef))
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_POST_OFFICE_REQUIRED);
                    }
                    if (String.IsNullOrEmpty(body.PostOffice))
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_POST_OFFICE_REQUIRED);
                    }
                    if (String.IsNullOrEmpty(body.VCC))
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_VCC_REQUIRED);
                    }
                    break;
            }
         
            if (body.PaymentOrders == null)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_ORDERS_REQUIRED);
            }
            else
            {
                //looping through the PaymentOrders to check if actualAmount <= remainingPayment
                //if not then error
                decimal newPaymentActualamount = 0;

                foreach (DTO.PaymentOrder po in body.PaymentOrders)
                {
                    decimal ActualAmount = po.Amount + po.ActiveRebate - po.PassiveRebate;

                    COMM_ReadModelInterface objComm = new COMM_ReadModelInterface(UserContext);

                    if (ActualAmount > objComm.GetRemainingPaymentForOrder(po.OrderCode))
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_EXCEED_ORDER_AMOUNT);
                    }

                    newPaymentActualamount += ActualAmount;
                }

                //Checking if sum of new payments Actual amt = payment amount
                if (newPaymentActualamount != body.Amount)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_NOT_ENTIRELY_UTILIZED);

                }
            }
        }
    }
}
