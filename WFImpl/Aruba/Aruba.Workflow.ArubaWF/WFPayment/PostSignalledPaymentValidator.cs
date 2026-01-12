using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class PostSignalledPaymentValidator : WorkflowOperationValidatorBase<DTO.SignalledPayment>
    {
        public override void Validate(DTO.SignalledPayment body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPayment.VLD_SIGNALLEDPAYMENT_DATA_REQUIRED);

            //if (body.Amount < 0)
            //{
            //    throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_AMOUNT_REQUIRED);
            //}

            //if (body.CreditDate > DateTime.Now || body.PaymentDate > DateTime.Now)
            //{
            //    throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_DATE_OUT_OF_RANGE);
            //}


            //if (string.IsNullOrEmpty(body.InvoiceReference))
            //{
            //    throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_REFERENCE_DATA_REQUIRED);
            //}


            ////Payment types

            //// 1 CreditCard
            //if (body.PaymentTypeID == 1)
            //{
            //    if (String.IsNullOrEmpty(body.AuthorizationCode))
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_AUTHORIZATION_CODE_REQUIRED);
            //    }
            //}

            //// 2-TokenizedCreditCard
            //if (body.PaymentTypeID == 2)
            //{
            //    if (String.IsNullOrEmpty(body.AuthorizationCode))
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_AUTHORIZATION_CODE_REQUIRED);
            //    }

            //}

            //// 3-PayPal
            //if (body.PaymentTypeID == 3)
            //{
            //    if (String.IsNullOrEmpty(body.TransactionID))
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_TRANSACTION_ID_REQUIRED);
            //    }

            //}

            //// 4-WireTransfer
            //if (body.PaymentTypeID == 4)
            //{
            //    if (String.IsNullOrEmpty(body.BankTransactionCode))
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_BANK_TRANSACTIONCODE_REQUIRED);
            //    }

            //}

            //// 5-NonPrecompiledPaymentSlip  6-PrecompiledPaymentSlip

            //if (body.PaymentTypeID == 5 || body.PaymentTypeID == 6)
            //{
            //    if (String.IsNullOrEmpty(body.PostOffice))
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_POST_OFFICE_REQUIRED);
            //    }

            //    if (String.IsNullOrEmpty(body.VCC))
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_VCC_REQUIRED);
            //    }

            //}

            ////no orders present
            //if (body.PaymentOrders == null)
            //{
            //    throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_ORDERS_REQUIRED);
            //}
            //else
            //{
            //    //looping through the PaymentOrders to check if actualAmount <= remainingPayment
            //    //if not then error
            //    decimal newPaymentActualamount = 0;

            //    foreach (DTO.PaymentOrder po in body.PaymentOrders)
            //    {
            //        decimal ActualAmount = po.Amount + po.ActiveRebate - po.PassiveRebate;

            //        COMM_ReadModelInterface objComm = new COMM_ReadModelInterface(CompanyID);

            //        if (ActualAmount > objComm.GetRemainingPaymentForOrder(po.OrderID))
            //        {
            //            //which error ???????
            //            throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_NOT_ENTIRELY_UTILIZED);
            //        }

            //        newPaymentActualamount += ActualAmount;

            //    }

            //    //Checking if sum of new payments Actual amt = payment amount
            //    if (newPaymentActualamount != body.Amount)
            //    {
            //        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_NOT_ENTIRELY_UTILIZED);

            //    }
            //}


        }
    }
}
