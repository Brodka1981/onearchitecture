using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPRequestFiberStaticIpv4Activation : OperationBase<DTO.FiberStaticIpv4ActivationRequest, ReadModel.FiberStaticIpRequestResult, NullWorkflowOperationValidator<DTO.FiberStaticIpv4ActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberStaticIpv4Activation(DTO.FiberStaticIpv4ActivationRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.StaticIP.Activation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private COMM_ReadModelInterface commReadModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberService service;

        private bool isFreeActivation;
        private int? savedOrderId;
        private int? savedOrderItemId;
        private int? storedOperationId;

        public override void Run()
        {
            Result = new ReadModel.FiberStaticIpRequestResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);
                service = deliveryReadModelInterface.GetFiberService(serviceId);
                isFreeActivation = service.IsStaticIpv4Included || service.FiberServiceOrderCustomerTypeId != ReadModel.Enums.FiberServiceOrderCustomerType.Customer;

                EnsureRequestAllowed();

                OrderParams orderParams = CreateOrder();
                SaveRequest(orderParams);

                if (savedOrderId.HasValue)
                {
                    TryPayOrder();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_REQUESTSAVEFAILURE.AddPar("IPv4"), ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }

        private void EnsureRequestAllowed()
        {
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_ACTIVATION_FIBERNOTACTIVE.AddPar("IPv4"));
            }

            if (service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated || service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.Activating)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_ACTIVATION_ALREADYREQUESTED.AddPar("IPv4"));
            }
            else if (service.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.NotActive && service.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_ACTIVATION_ALREADYACTIVE.AddPar("IPv4"));
            }
        }

        private void SaveRequest(OrderParams orderParams)
        {
            int billingCyclesToSkipBeforeRenew = isFreeActivation ? 0 : 1;
            DateTime initialStaticIpRenewDate = service.GetNextBillingCycleDate(billingCyclesToSkipBeforeRenew).Date; // static IP activation order is valid also for the next billing cycle

            try
            {
                deliveryModelInterface.BeginTransaction();

                int additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, DTO.Enums.FiberServiceAdditionalServiceType.StaticIpv4Address, DTO.Enums.ServiceStatus.ToBeActivated);
                deliveryModelInterface.SetFiberServiceStaticIpv4AdditionalService(serviceId, additionalServiceId);

                if (service.PriceListCode != orderParams.PriceListCode)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(additionalServiceId, orderParams.PriceListCode);
                }

                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.StaticIpv4Activation,
                    FiberServiceId = serviceId,
                    OrderCodeOLO = $"IPv4_{additionalServiceId}A",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv4ActivationNotStarted
                });

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeActivated, null, workOrderId);
                deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(additionalServiceId, initialStaticIpRenewDate, savedOrderItemId);

                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId, service.OFServiceId);
                deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, false);

                storedOperationId = deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.StaticIpv4ActivationRequested, GetCurrentOperation(true));

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private OrderParams CreateOrder()
        {
            OrderParams orderParams;
            try
            {
                orderParams = CalculateOrderParams();
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPREPAREFAILURE.AddPar("IPv4", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPREPAREFAILURE.AddPar("IPv4", "see SystemException"), ex);
            }

            if (orderParams.Price > 0)
            {
                try
                {
                    SaveOrder(orderParams);
                }
                catch (WorkflowOperationException ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERSAVEFAILURE.AddPar("IPv4", ex.Message), ex);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERSAVEFAILURE.AddPar("IPv4", "see SystemException"), ex);
                }
            }

            return orderParams;
        }

        private void TryPayOrder()
        {
            MessageCode processingErrorCode = null;
            Exception processingError = null;

            try
            {
                EnqueueAutoPayment();
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPAYFAILURE.AddPar("IPv4", savedOrderId.Value, ex.Message);
                processingError = ex;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPAYFAILURE.AddPar("IPv4", savedOrderId.Value, "see SystemException");
                processingError = ex;
            }

            if (processingErrorCode != null)
            {
                try
                {
                    deliveryModelInterface.UpdateFiberServiceOperation(storedOperationId.Value, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(processingErrorCode, processingError)));
                }
                catch
                {
                    // we can't do much in this case
                }
            }
        }

        private OrderParams CalculateOrderParams()
        {
            var catalogResolver = new CatalogResolver(commReadModelInterface);

            ReadModel.Catalog catalog = catalogResolver.GetCatalog();
            var catalogOrderHelper = new CatalogOrderHelper(catalog);

            string staticIpv4ProductCode = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes()
                .Single(typeInfo => typeInfo.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.StaticIpv4Address).ProductCode;

            if (isFreeActivation)
            {
                return new OrderParams
                {
                    ProductCode = staticIpv4ProductCode,
                    PriceListCode = catalog.PriceList.PriceListCode,
                    Price = 0,
                    Duration = 0
                };
            }

            decimal monthlyPrice = catalogOrderHelper.GetProductPrice(staticIpv4ProductCode, service.FiberServiceTypeCode, ReadModel.Enums.PricingType.FirstPurchase);

            DateTime adjustmentStartDate = DateTime.Today.AddDays(1); // first partial day is free
            DateTime adjustmentEndDate = service.GetNextBillingCycleDate().Date;
            decimal adjustmentPrice = 0;

            int monthsToAdjust = FiberServiceBillingCycleUtility.GetFullBillingMonths(adjustmentStartDate, adjustmentEndDate);
            if (monthsToAdjust > 0)
            {
                adjustmentPrice += monthlyPrice * monthsToAdjust;
                adjustmentEndDate = adjustmentEndDate.AddMonths(-monthsToAdjust);
            }

            int daysToAdjust = (int)(adjustmentEndDate - adjustmentStartDate).TotalDays;
            if (daysToAdjust > 0)
            {
                decimal dailyPrice = monthlyPrice / 30m;

                adjustmentPrice += Math.Round(dailyPrice * daysToAdjust, 2);
                monthsToAdjust++; // include the partial month
            }

            int billingCycleDuration = service.Duration;
            decimal nextBillingCyclePrice = monthlyPrice * billingCycleDuration;

            return new OrderParams
            {
                ProductCode = staticIpv4ProductCode,
                PriceListCode = catalog.PriceList.PriceListCode,
                Price = adjustmentPrice + nextBillingCyclePrice,
                Duration = monthsToAdjust + billingCycleDuration
            };
        }

        private void SaveOrder(OrderParams orderParams)
        {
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

                DTO.ArubaOrderItem orderItem = orderFactory.CreateOrderItemDto(savedOrderId.Value, orderParams.ProductCode, orderParams.Price, orderParams.Duration, 1, false);
                DTO.TransationResult orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
                if (orderItemSaveResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
                }
                savedOrderItemId = orderItemSaveResult.ReturnValue;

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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERCANCELFAILURE.AddPar("IPv4", orderId, "see SystemException"), ex);
            }

            if (dbResult != null && dbResult.ReturnValue != 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERCANCELFAILURE.AddPar("IPv4", orderId, $"{dbResult.ReturnValue} - {dbResult.DescErrore}"));
            }
        }

        private void EnqueueAutoPayment()
        {
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            DTO.TECHNORAIL.ServizioAddebitoAutomatico autoPayDevice = technoServReadModelInterface.GetServizioAddebitoAutomatico((int)DTO.Enums.ServiceType.Fiber, serviceId);
            if (autoPayDevice == null || !autoPayDevice.Enabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_AUTOPAYNOTACTIVE.AddPar("IPv4", savedOrderId.Value));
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

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null)
        {
            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.IsCustomerRequest ? UserContext.UserName : Parameter.Operator),
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = true,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };
        }

        public override void Reverse()
        {
            provisioningLock?.Release();

            if (savedOrderId.HasValue)
            {
                CancelOrder(savedOrderId.Value);
            }
        }

        class OrderParams
        {
            public string ProductCode { get; set; }
            public string PriceListCode { get; set; }
            public decimal Price { get; set; }
            public int Duration { get; set; }
        }
    }
}