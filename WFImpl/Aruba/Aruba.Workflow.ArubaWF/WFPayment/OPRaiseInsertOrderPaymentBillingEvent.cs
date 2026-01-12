using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPRaiseInsertOrderPaymentBillingEvent : OperationBase<PaymentBillingEvent, bool, NullWorkflowOperationValidator<PaymentBillingEvent>>
    {     
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPRaiseInsertOrderPaymentBillingEvent(PaymentBillingEvent parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var comm_ReadModelInterface = new COMM_ReadModelInterface(UserContext);

                foreach (var orderCode in Parameter.OrderCodes)
                {
                    var paymentInfoList = comm_ReadModelInterface.GetPayments(null, orderCode, null,
                        null, null, null, null, null, null, null, null, null, null, null, null, null).PaymentInfoList;

                    foreach (var paymentInfo in paymentInfoList)
                    {
                        var paymentDetail = comm_ReadModelInterface.GetPaymentDetail(paymentInfo.PaymentID);

                        foreach (var paymentOrderDetail in paymentDetail.PaymentOrderDetails
                            .Where(po => po.OrderPaymentStatusID == (int)Aruba.Business.DTO.Enums.OrderPaymentStatus.Paid))
                        {
                            var billingOrderPayment = new Aruba.Business.Billing.DTO.OrderPayment
                            {
                                CompanyCode = paymentInfo.CompanyCode,
                                PaymentID = paymentInfo.PaymentID,
                                PaymentDate = paymentInfo.PaymentDate,
                                PaymentTypeSubCode = paymentInfo.PaymentTypeSubCode,
                                PaymentOrderDetails = new List<Business.Billing.DTO.PaymentOrderDetails>()
                            };

                            foreach (var paymentOrder in paymentInfo.PaymentOrders)
                            {
                                Business.Billing.DTO.PaymentOrderDetails orderDetail = new Business.Billing.DTO.PaymentOrderDetails() 
                                {
                                    OrderCode = paymentOrder.OrderCode,
                                    Amount = paymentOrder.Amount
                                };
                                billingOrderPayment.PaymentOrderDetails.Add(orderDetail);
                            }

                            // TODO: Valorizzare company e brand dall'ordine
                            var eventData = billingOrderPayment;
                            var evt = new EventBase() { EventName = "evt.PaymentOrderProcessable", CompanyCode = paymentInfo.CompanyCode, BrandCode = null, UserName = UserContext.UserName, EventData = eventData };
                            var eventInfo = SendEventAsync(evt);
                        }
                    }
                }              

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesBilling.ERR_BILLING_RAISE_INSERT_ORDER_PAYMENT)
                {
                    SystemException = e
                };
            }

        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
