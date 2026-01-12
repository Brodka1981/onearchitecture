using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{

    public class OPOrderFiberXboxGamePassVoucher : OperationBase<DTO.OrderFiberXboxGamePassVoucherRequest, ReadModel.OrderFiberXboxGamePassVoucherResult, NullWorkflowOperationValidator<DTO.OrderFiberXboxGamePassVoucherRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPOrderFiberXboxGamePassVoucher(DTO.OrderFiberXboxGamePassVoucherRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private int serviceId;
        private ReadModel.FiberService service;

        private int? savedOrderId;
        private bool isCreateVoucherRequestSaved;

        public override void Run()
        {
            Result = new ReadModel.OrderFiberXboxGamePassVoucherResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            serviceId = Parameter.ServiceId;

            try
            {
                service = deliveryReadModelInterface.GetFiberService(serviceId);

                EnsureRequestAllowed();

                ProcessRequest();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_REQUESTSAVEFAILURE, ex);
            }
        }

        private void EnsureRequestAllowed()
        {
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_FIBERNOTACTIVE);
            }

            ReadModel.FiberXboxGamePassVoucher currentVoucher = deliveryReadModelInterface.GetFiberXboxGamePassVouchers(serviceId, sortBy: "RequestedOnUtc", sortMode: "DESC", currentPage: 1, pageSize: 1).Vouchers.SingleOrDefault();
            if (currentVoucher != null && !currentVoucher.IsProcessed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ALREADYREQUESTED);
            }

            if (currentVoucher?.VoucherStatus == ReadModel.Enums.FiberXboxGamePassVoucherStatus.Generated)
            {
                ReadModel.FiberOrderInfo order = technoServReadModelInterface.GetFiberOrderInfo(currentVoucher.OrderId);
                if (!order.IsPaid)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ALREADYREQUESTED);
                }
            }
        }

        private void ProcessRequest()
        {
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                SaveOrder();
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ORDERSAVEFAILURE.AddPar(ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ORDERSAVEFAILURE.AddPar("see SystemException"), ex);
            }

            deliveryModelInterface.CreateFiberXboxGamePassVoucher(serviceId, savedOrderId.Value, requestedOnUtc: DateTime.UtcNow, voucherStatus: DTO.Enums.FiberXboxGamePassVoucherStatus.WaitingForPayment);
            isCreateVoucherRequestSaved = true;

            try
            {
                EnqueueAutoPayment();
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ORDERPAYFAILURE.AddPar(savedOrderId.Value, ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ORDERPAYFAILURE.AddPar(savedOrderId.Value, "see SystemException"), ex);
            }
        }

        private void SaveOrder()
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            var catalogResolver = new CatalogResolver(commReadModelInterface);

            ReadModel.Catalog catalog = catalogResolver.GetCatalog();
            var catalogOrderHelper = new CatalogOrderHelper(catalog);

            string voucherProductCode = deliveryReadModelInterface.GetFiberServiceExtraCostTypes()
                .Single(typeInfo => typeInfo.Type == ReadModel.Enums.FiberServiceExtraCostType.XboxGamePassUltimate3M).ProductCode;

            decimal price = catalogOrderHelper.GetProductPrice(voucherProductCode, service.FiberServiceTypeCode, ReadModel.Enums.PricingType.Activation);

            try
            {
                var orderFactory = FiberOrderFactory.ForService(serviceId, commReadModelInterface)
                    .SetSalesArea(service.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                    .SetCustomer(service.CustomerID, technoCustReadModelInterface);

                technoCommModelInterface.BeginTransaction();

                DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: DateTime.Now, ipAddress: ClientIP, vatRateCode: service.OrderVatRateCode);

                DTO.TransationResult orderSaveResult = technoCommModelInterface.InsertOrder(order);
                if (orderSaveResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
                }
                savedOrderId = orderSaveResult.ReturnValue;

                DTO.ArubaOrderItem orderItem = orderFactory.CreateOrderItemDto(savedOrderId.Value, voucherProductCode, price, duration: 0, quantity: 1, isRenew: false);
                DTO.TransationResult orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
                if (orderItemSaveResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
                }

                technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(savedOrderId.Value);

                technoCommModelInterface.CommitTransaction();
            }
            catch
            {
                technoCommModelInterface.RollbackTransaction();
                throw;
            }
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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ORDERCANCELFAILURE.AddPar(orderId, "see SystemException"), ex);
            }

            if (dbResult != null && dbResult.ReturnValue != 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_ORDERCANCELFAILURE.AddPar(orderId, $"{dbResult.ReturnValue} - {dbResult.DescErrore}"));
            }
        }

        private void EnqueueAutoPayment()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            DTO.TECHNORAIL.ServizioAddebitoAutomatico autoPayDevice = technoServReadModelInterface.GetServizioAddebitoAutomatico((int)DTO.Enums.ServiceType.Fiber, serviceId);
            if (autoPayDevice == null || !autoPayDevice.Enabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_ORDERVOUCHER_AUTOPAYNOTACTIVE.AddPar(savedOrderId.Value));
            }

            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(savedOrderId.Value.ToString());
            ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(service.Login, service.CustomerID.ToString());
            int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(service.Login);

            var item = new ReadModel.ServiceAutoRenewItem
            {
                CompanyId = autoPayDevice.Company,
                DeviceID = autoPayDevice.DeviceID,
                DeviceType = autoPayDevice.DeviceType,
                IDAnagrafica = service.CustomerID,
                Duration = 0,
                IDCollegamento = serviceId,
                IDOrdine = savedOrderId.Value,
                IDService = serviceId,
                TotalGrossAmount = orderTotal.TotalWithVat,
                Login = service.Login,
                ProductType = autoPayDevice.ProductType,
                RetryUntilDate = DateTime.Now.AddHours(3),
                CustomerInfo = customerInfo,
                DaysOfSeniority = daysOfSeniority
            };

            var cbaService = new CbaServiceHelper();

            try
            {
                cbaService.Validate(item);
            }
            catch (CBAException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(item.IDOrdine, ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(item.IDOrdine, "see SystemException"), ex);
            }

            try
            {
                cbaService.EnqueueAutopay(item);
            }
            catch (CBAException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAENQUEUEFAILURE.AddPar(item.IDOrdine, ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAENQUEUEFAILURE.AddPar(item.IDOrdine, "see SystemException"), ex);
            }
        }

        public override void Reverse()
        {
            if (savedOrderId.HasValue && !isCreateVoucherRequestSaved)
            {
                CancelOrder(savedOrderId.Value);
            }
        }
    }
}