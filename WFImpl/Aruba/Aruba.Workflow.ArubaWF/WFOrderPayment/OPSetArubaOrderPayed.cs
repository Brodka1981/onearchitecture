using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFOrderPayment
{
    public class OPSetArubaOrderPayed : OperationBase<DTO.ArubaOrderPayed, RM.ArubaOrderPayedResult, NullWorkflowOperationValidator<DTO.ArubaOrderPayed>>
    {        
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetArubaOrderPayed(DTO.ArubaOrderPayed parameter) : base(parameter) { }

        public override void Run()
        {
            var paymentModelInterface = new Payment_ModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            List<string> orders = new List<string>();

            //Get total of order
            var orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId);
            if (orderTotal == null)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_PAYMENT_ORDER_NOT_FOUND.AddPar(Parameter.OrderId));
            }
            //else if(orderTotal.CustomerId != UserContext.IDAnagraficaTechnorail)
            //{
            //    throw new WorkflowOperationException(MessageCodesOrder.ERR_PAYMENT_CUSTOMER_LOGGED_CANT_PAY_ORDER.AddPar(Parameter.OrderId,UserContext.IDAnagraficaTechnorail));
            //}
            else if (orderTotal.PaymentId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_PAYMENT_ORDER_JUST_PAYED.AddPar(Parameter.OrderId));
            }

            //determine if is a multiorder
            int testResult;
            bool isMultiorder = !int.TryParse(Parameter.OrderId,out testResult);
            if (isMultiorder)
            {
                var multiOrderDetail = technoCommReadModelInterface.GetMultiorderdetail(Parameter.OrderId);
                if (multiOrderDetail.Orders.Any())
                {
                    orders = multiOrderDetail.Orders.Select(o => o.OrderId.ToString()).ToList();
                }                
            }
            else
            {
                orders.Add(Parameter.OrderId);
            }                                    

            var arubaPayment = new DTO.ArubaPayment()
            {
                OrderIds = orders,
                Price = orderTotal.TotalWithVat,
                SendMail = Parameter.SendMail,
                PaymentType = Parameter.PaymentType,
                PaymentSubType = Parameter.PaymentSubType,
                CommissionsPrice = Parameter.CommissionsPrice,
                TransactionId = Parameter.TransactionId
            };


            
        }

        public override void Reverse()
        {
            
        }
    }
}
