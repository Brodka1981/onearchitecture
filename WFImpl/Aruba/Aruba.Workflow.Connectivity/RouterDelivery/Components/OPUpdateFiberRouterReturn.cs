using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPUpdateFiberRouterReturn : OperationBase<DTO.UpdateFiberRouterReturnRequest, ReadModel.UpdateFiberRouterReturnResult, NullWorkflowOperationValidator<DTO.UpdateFiberRouterReturnRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPUpdateFiberRouterReturn(DTO.UpdateFiberRouterReturnRequest parameter) : base(parameter)
        {
        }

        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;

        private RouterReturnState routerReturnState;

        private DateTime processingDateUtc;
        private DTO.Enums.FiberServiceEventType routerReturnEventType;
        public DTO.Enums.FiberServiceWorkOrderStatus? WorkOrderStatus { get; set; }

        private ReadModel.FiberService service;
        private int? createdOrderId;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            routerReturnEventType = Parameter.RouterReturnEventType;
            processingDateUtc = DateTime.UtcNow;
            routerReturnState = new RouterReturnState(Parameter.RouterReturnId, Parameter.ChangeNumber);

            try
            {
                Initialize();

                EnsureActionAllowed();

                PrepareChanges();

                ProcessRouterReturn();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_OPERATIONFAILURE, ex);
            }
        }

        private void Initialize()
        {
            var routerReturnData = deliveryReadModelInterface.GetFiberServiceRouterReturn(routerReturnState.RouterReturnId);
            if (routerReturnData == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_RETURNNOTEXIST.AddPar(routerReturnState.RouterReturnId));
            }

            service = deliveryReadModelInterface.GetFiberService(routerReturnData.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
            }

            routerReturnState.Initialize(routerReturnData, service);
        }

        private void ProcessRouterReturn()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();
                technoCommModelInterface.BeginTransaction();

                if (routerReturnState.IsWorkOrderStatusUpdated)
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(routerReturnState.WorkOrderId, routerReturnState.NextStatus.Value, updateDateUtc: processingDateUtc);

                    deliveryModelInterface.AddFiberServiceOperation(routerReturnState.WorkOrderId, routerReturnEventType, new DTO.FiberServiceOperation
                    {
                        RequestDateUtc = processingDateUtc,
                        ProcessingSessionId = ParentWorkflow.Message.SessionID,
                        ProcessingMessageId = ParentWorkflow.Message.MessageId,
                        ProcessingAttempt = 1,
                        ProcessingManualExecution = true,
                        ProcessingSuccess = true
                    });
                }

                int? orderId = null;
                if (routerReturnState.CanCreateOrder)
                {
                    orderId = SaveOrder();
                }

                var routerReturn = new DTO.FiberServiceRouterReturn
                {
                    RouterReturnOrderId = orderId ?? routerReturnState.OrderId,
                    PickupCode = routerReturnState.PickupCode,
                    PickupScheduledOnUtc = routerReturnState.PickupScheduledOnUtc,
                    ReturnedOnUtc = routerReturnState.ReturnedOnUtc,
                    IsCustomerUnreachable = routerReturnState.IsCustomerUnreachable
                };
                deliveryModelInterface.UpdateFiberServiceRouterReturn(routerReturnState.RouterReturnId, routerReturn);

                int? changeNumber = deliveryModelInterface.SetFiberServiceRouterReturnChanged(routerReturnState.RouterReturnId, routerReturnState.ChangeNumber);
                if (!changeNumber.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDCHANGENUMBER);
                }

                technoCommModelInterface.CommitTransaction();
                createdOrderId = orderId;
                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                technoCommModelInterface.RollbackTransaction();
                deliveryModelInterface.RollbackTransaction();

                throw;
            }
        }

        private void EnsureActionAllowed()
        {
            if (routerReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnCreateOrder && !routerReturnState.IsCreateOrderAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDSTATUSCHANGE.AddPar(routerReturnState.CurrentStatus, routerReturnEventType));
            }

            if (routerReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnPurchased && !routerReturnState.IsPurchasedAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDSTATUSCHANGE.AddPar(routerReturnState.CurrentStatus, routerReturnEventType));
            }

            if (routerReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnCustomerUnreachable && !routerReturnState.IsCustomerUnreachableAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDSTATUSCHANGE.AddPar(routerReturnState.CurrentStatus, routerReturnEventType));
            }

            if (routerReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnDelivered && !routerReturnState.IsDeliveredAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDSTATUSCHANGE.AddPar(routerReturnState.CurrentStatus, routerReturnEventType));
            }

            if (routerReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnReservedPickup && !routerReturnState.IsReservedPickupAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDSTATUSCHANGE.AddPar(routerReturnState.CurrentStatus, routerReturnEventType));
            }

            if (routerReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnNeeded && !routerReturnState.IsRestartProcessAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDSTATUSCHANGE.AddPar(routerReturnState.CurrentStatus, routerReturnEventType));
            }
        }

        private void PrepareChanges()
        {
            switch (routerReturnEventType)
            {
                case DTO.Enums.FiberServiceEventType.RouterReturnNeeded:
                    routerReturnState.IsCustomerUnreachable = false;
                    routerReturnState.PickupScheduledOnUtc = null;
                    routerReturnState.ReturnedOnUtc = null;
                    routerReturnState.NextStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnPending;
                    break;

                case DTO.Enums.FiberServiceEventType.RouterReturnReservedPickup:
                    routerReturnState.IsCustomerUnreachable = false;
                    routerReturnState.PickupCode = Parameter.PickupCode;
                    routerReturnState.PickupScheduledOnUtc = processingDateUtc;
                    routerReturnState.NextStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed;
                    break;

                case DTO.Enums.FiberServiceEventType.RouterReturnCustomerUnreachable:
                    routerReturnState.IsCustomerUnreachable = true;
                    break;

                case DTO.Enums.FiberServiceEventType.RouterReturnCreateOrder:
                    routerReturnState.IsRequestOrder = true;
                    routerReturnState.PickupScheduledOnUtc = null;
                    routerReturnState.NextStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnNotCompleted;
                    break;

                case DTO.Enums.FiberServiceEventType.RouterReturnPurchased:
                    routerReturnState.NextStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnPurchased;
                    break;

                case DTO.Enums.FiberServiceEventType.RouterReturnDelivered:
                    routerReturnState.ReturnedOnUtc = processingDateUtc;
                    routerReturnState.NextStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnCompleted;
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        private int SaveOrder()
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            var catalogResolver = new CatalogResolver(commReadModelInterface);

            ReadModel.Catalog catalog = catalogResolver.GetCatalog(service.PriceListCode);
            var catalogOrderHelper = new CatalogOrderHelper(catalog);

            string routerBuyoutProductCode = deliveryReadModelInterface.GetFiberServiceExtraCostTypes()
                .Single(typeInfo => typeInfo.Type == ReadModel.Enums.FiberServiceExtraCostType.RouterBuyout).ProductCode;

            decimal price = catalogOrderHelper.GetProductPrice(routerBuyoutProductCode, service.FiberServiceTypeCode, ReadModel.Enums.PricingType.Activation);

            var orderFactory = FiberOrderFactory.ForService(routerReturnState.ServiceId, commReadModelInterface)
                .SetSalesArea(service.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                .SetCustomer(service.CustomerID, technoCustReadModelInterface);

            DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: DateTime.Now, ipAddress: ClientIP, vatRateCode: service.OrderVatRateCode);

            DTO.TransationResult orderSaveResult = technoCommModelInterface.InsertOrder(order);
            if (orderSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
            }

            int orderId = orderSaveResult.ReturnValue;

            DTO.ArubaOrderItem orderItem = orderFactory.CreateOrderItemDto(orderId, routerBuyoutProductCode, price, duration: 0, quantity: 1, isRenew: false);
            DTO.TransationResult orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
            if (orderItemSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
            }

            technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(orderId);

            return orderId;
        }

        private void CancelOrder(int orderId)
        {
            DTO.TransationResult dbResult;
            try
            {
                dbResult = technoCommModelInterface.CancelOrder(orderId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_ORDERCANCELFAILURE.AddPar(orderId, "see SystemException"), ex);
            }

            if (dbResult != null && dbResult.ReturnValue != 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_ORDERCANCELFAILURE.AddPar(orderId, $"{dbResult.ReturnValue} - {dbResult.DescErrore}"));
            }
        }

        public override void Reverse()
        {
            if (createdOrderId.HasValue)
            {
                CancelOrder(createdOrderId.Value);
            }
        }

        private class RouterReturnState
        {
            public int RouterReturnId { get; private set; }
            public int ChangeNumber { get; private set; }
            public int ServiceId { get; private set; }
            public int WorkOrderId { get; private set; }
            public bool IsCustomerUnreachable { get; set; }
            public DateTime? PickupScheduledOnUtc { get; set; }
            public string PickupCode { get; set; }
            public DateTime? ReturnedOnUtc { get; set; }
            public int? OrderId { get; set; }
            public ReadModel.Enums.FiberServiceOrderCustomerType OrderSource { get; private set; }
            public bool IsRequestOrder { get; set; }
            public ReadModel.Enums.FiberServiceWorkOrderStatus CurrentStatus { get; set; }
            public DTO.Enums.FiberServiceWorkOrderStatus? NextStatus { get; set; }

            public RouterReturnState(int routerReturnId, int changeNumber)
            {
                RouterReturnId = routerReturnId;
                ChangeNumber = changeNumber;
            }

            public void Initialize(ReadModel.FiberServiceRouterReturn routerReturn, ReadModel.FiberService service)
            {
                ServiceId = service.ServiceID;
                WorkOrderId = routerReturn.WorkOrderId;
                IsCustomerUnreachable = routerReturn.IsCustomerUnreachable;
                PickupCode = routerReturn.PickupCode;
                PickupScheduledOnUtc = routerReturn.PickupScheduledOnUtc;
                ReturnedOnUtc = routerReturn.ReturnedOnUtc;
                OrderId = routerReturn.OrderId;
                OrderSource = service.FiberServiceOrderCustomerTypeId;
                CurrentStatus = routerReturn.RouterReturnStatus;
            }

            public bool IsWorkOrderStatusUpdated => NextStatus.HasValue;
            public bool CanCreateOrder => IsRequestOrder && OrderId == null && OrderSource != ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra;

            public bool IsRestartProcessAllowed => CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed ||
                                                   CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnCompleted ||
                                                   CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPurchased;

            public bool IsReservedPickupAllowed => CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnNotCompleted ||
                                                   CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending;

            public bool IsCreateOrderAllowed => OrderSource != ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra
                                                && (
                                                    CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed ||
                                                    CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending
                                                );

            public bool IsPurchasedAllowed => OrderSource == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra
                                                && (
                                                    CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed ||
                                                    CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending
                                                );

            public bool IsDeliveredAllowed => CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed ||
                                              CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnNotCompleted ||
                                              CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending;

            public bool IsCustomerUnreachableAllowed => CurrentStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending;
        }
    }
}