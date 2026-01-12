using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity.Order
{
    public class OPSaveOrderVoiceRecharge : OperationBase<DTO.FiberServiceVoiceRechargeRequest,
                                                        ReadModel.MakeVoiceOrderRechargeResult,
                                                        NullWorkflowOperationValidator<DTO.FiberServiceVoiceRechargeRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderVoiceRecharge(DTO.FiberServiceVoiceRechargeRequest parameter) : base(parameter) { }

        private readonly string VoiceRechargeCode = ConfigurationManager.AppSettings["Fiber.Voice.RechargeCode"];

        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private COMM_ReadModelInterface commReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;

        private DateTime processingDateUtc;

        public override void Run()
        {
            Result = new ReadModel.MakeVoiceOrderRechargeResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            processingDateUtc = DateTime.UtcNow;

            try
            {
                deliveryModelInterface.BeginTransaction();
                technoCommModelInterface.BeginTransaction();

                var existingOrders = technoCommReadModelInterface.GetFiberVoiceRechargeDetails(null, Parameter.ServiceId, null);
                if (existingOrders.Any(order => order.RequestId == Parameter.RequestId))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_VOICE_RECHARGE_PENDINGORDER);
                }

                var creationResult = CreateRechargeOrder();
                Result.LoginId = creationResult.LoginId;
                Result.OrderId = creationResult.OrderId;
                Result.OrderJustPaid = false;

                technoCommModelInterface.CommitTransaction();
                deliveryModelInterface.CommitTransaction();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Reverse();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SAVE_ORDER_VOICE_RECHARGE, ex);
            }
        }

        private OrderCreationResult CreateRechargeOrder()
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            ReadModel.FiberServiceBillingRate billingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(service.ServiceID).Single();

            var orderFactory = FiberOrderFactory.ForService(service.ServiceID, commReadModelInterface)
                .SetSalesArea(service.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                .SetCustomer(service.CustomerID, new TECHNO_CUST_ReadModelInterface(UserContext));

            DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: processingDateUtc.ToLocalTime(), ipAddress: ClientIP, vatRateCode: service.OrderVatRateCode);
            int orderId = InsertOrder(order);

            decimal amountNet = Parameter.Amount / (billingRate.OrderVatRate + 1);

            DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, Parameter.ServiceId, VoiceRechargeCode, amountNet, 0, 1, false);
            var itemId = InsertOrderItem(orderItemToInsert);

            technoCommModelInterface.InsertFiberVoiceRechargeDetails(service.ServiceID, itemId, Enums.FiberServiceVoiceRechargeStatus.NotPaid, Parameter.RequestId);
            technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(orderId);

            return new OrderCreationResult
            {
                LoginId = service.LoginID,
                OrderId = orderId,
                ServiceId = Parameter.ServiceId
            };
        }

        private int InsertOrder(DTO.ArubaOrder order)
        {
            DTO.TransationResult orderSaveResult = technoCommModelInterface.InsertOrder(order);
            if (orderSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
            }

            return orderSaveResult.ReturnValue;
        }

        private int InsertOrderItem(DTO.ArubaOrderItem orderItem)
        {
            DTO.TransationResult orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
            if (orderItemSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
            }

            return orderItemSaveResult.ReturnValue; // ItemId
        }

        public override void Reverse()
        {
            technoCommModelInterface?.RollbackTransaction();
            //deliveryModelInterface?.RollbackTransaction();
        }


        private class OrderCreationResult
        {
            public int LoginId { get; set; }
            public int ServiceId { get; set; }
            public int OrderId { get; set; }

        }
    }
}
