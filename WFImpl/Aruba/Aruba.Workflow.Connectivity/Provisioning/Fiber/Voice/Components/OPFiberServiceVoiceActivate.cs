using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceActivate : OperationBase<DTO.FiberServiceVoiceActivateRequest, ReadModel.FiberServiceVoiceActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceActivateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPFiberServiceVoiceActivate(DTO.FiberServiceVoiceActivateRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Voice.Activation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private ServiceProvisioningLock provisioningLock;
        private FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        private DateTime processingDateUtc;
        private ReadModel.FiberService fiberService;
        private ReadModel.FiberServiceVoice fiberServiceVoice;
        private int workOrderId;

        private int? savedOrderId;
        private int? savedOrderItemId;
        private int? storedOperationId;

        private bool shouldCreateOrder;

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceActivationResponse();

            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(UserContext);

            processingDateUtc = DateTime.UtcNow;

            fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);

            fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
            if (fiberServiceVoice == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTPRESENT.AddPar(Parameter.ServiceId));

            shouldCreateOrder = fiberServiceVoice.RequestedFrom == ReadModel.Enums.TypologyRequestedFrom.CustomerArea;

            workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.VoiceActivation,
                FiberServiceId = fiberService.ServiceID,
                OrderId = null,
                OrderCodeOLO = $"Voice_{fiberService.VoiceAdditionalServiceId}A",
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationStarted
            });

            try
            {
                if (shouldCreateOrder)
                {
                    CreateOrder();
                }

                SaveRequest();

                if (shouldCreateOrder)
                {
                    TryPayOrder();
                }

                Result.IsSuccess = true;
                FinalizeWorkOrder(Result.IsSuccess, string.Empty);
            }
            catch (WorkflowOperationException ex)
            {
                FinalizeWorkOrder(false, "Error while processing the request", ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                FinalizeWorkOrder(false, "Generic error while processing the request", ex, ex.Message);

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATEFAILURE.AddPar("Fonia"), ex);
            }
        }

        private void CreateOrder()
        {
            OrderParams orderParams;
            try
            {
                orderParams = CalculateOrderParams();
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPREPAREFAILURE.AddPar("Fonia", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPREPAREFAILURE.AddPar("Fonia", "see SystemException"), ex);
            }

            try
            {
                SaveOrder(orderParams);
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERSAVEFAILURE.AddPar("Fonia", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERSAVEFAILURE.AddPar("Fonia", "see SystemException"), ex);
            }
        }

        private OrderParams CalculateOrderParams()
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            var catalogResolver = new CatalogResolver(commReadModelInterface);
            var catalogOrderHelper = new CatalogOrderHelper(catalogResolver.GetCatalog());

            string voiceProductCode = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes()
                .Single(typeInfo => typeInfo.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice).ProductCode;

            decimal monthlyPrice = catalogOrderHelper.GetProductPrice(voiceProductCode, fiberService.FiberServiceTypeCode, ReadModel.Enums.PricingType.FirstPurchase);

            DateTime adjustmentStartDate = DateTime.Today.AddDays(1); // first partial day is free
            DateTime adjustmentEndDate = fiberService.GetNextBillingCycleDate().Date;
            DateTime endCompetenceDate = adjustmentEndDate;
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

            int billingCycleDuration = fiberService.Duration;
            decimal nextBillingCyclePrice = monthlyPrice * billingCycleDuration;
            endCompetenceDate = endCompetenceDate.AddMonths(monthsToAdjust);

            return new OrderParams
            {
                ProductCode = voiceProductCode,
                Price = adjustmentPrice + nextBillingCyclePrice,
                Duration = monthsToAdjust + billingCycleDuration,
                StartDate = adjustmentStartDate,
                AdjustementEndDate = adjustmentEndDate,
                EndDate = endCompetenceDate
            };
        }

        private void SaveOrder(OrderParams orderParams)
        {
            try
            {
                var orderFactory = new FiberOrderFactory(UserContext, Parameter.ServiceId, fiberService.CustomerID);

                technoCommModelInterface.BeginTransaction();

                DTO.ArubaOrder order = orderFactory.CreateOrderDto(DateTime.Now, ClientIP);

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

                technoCommModelInterface.SetOrderEvaded(savedOrderId.Value, processingDateUtc, orderParams.StartDate, orderParams.EndDate);

                technoCommModelInterface.CommitTransaction();
            }
            catch
            {
                technoCommModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void SaveRequest()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.VoiceActivation,
                    FiberServiceId = Parameter.ServiceId,
                    OrderCodeOLO = $"Voice_{fiberService.VoiceAdditionalServiceId.Value}A",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationNotStarted
                });

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(fiberService.VoiceAdditionalServiceId.Value, DTO.Enums.ServiceStatus.Active, processingDateUtc, workOrderId);

                if (shouldCreateOrder)
                {
                    var initialVoiceRenewDate = fiberService.GetNextBillingCycleDate(1).Date; // voice activation order is valid also for the next billing cycle
                    deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(fiberService.VoiceAdditionalServiceId.Value, initialVoiceRenewDate, savedOrderItemId.Value);
                }
                else
                {
                    var nextRenewDate = fiberService.FirstOrderDate.Value.Date.AddMonths(fiberService.Duration);
                    deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(fiberService.VoiceAdditionalServiceId.Value, nextRenewDate);
                }

                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId, fiberService.OFServiceId);

                storedOperationId = deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.VoiceActivated, GetCurrentOperation(true));

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null)
        {
            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.OperatorName),
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = true,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };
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
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPAYFAILURE.AddPar("Fonia", savedOrderId.Value, ex.Message);
                processingError = ex;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPAYFAILURE.AddPar("Fonia", savedOrderId.Value, "see SystemException");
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

        private void EnqueueAutoPayment()
        {
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            DTO.TECHNORAIL.ServizioAddebitoAutomatico autoPayDevice = technoServReadModelInterface.GetServizioAddebitoAutomatico((int)DTO.Enums.ServiceType.Fiber, Parameter.ServiceId);
            if (autoPayDevice == null || !autoPayDevice.Enabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_AUTOPAYNOTACTIVE.AddPar("Fonia", savedOrderId.Value));
            }

            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(savedOrderId.Value.ToString());
            ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(fiberService.Login, fiberService.CustomerID.ToString());
            int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(fiberService.Login);

            var item = new ReadModel.ServiceAutoRenewItem
            {
                CompanyId = autoPayDevice.Company,
                DeviceID = autoPayDevice.DeviceID,
                DeviceType = autoPayDevice.DeviceType,
                IDAnagrafica = fiberService.CustomerID,
                Duration = 0,
                IDCollegamento = Parameter.ServiceId,
                IDOrdine = savedOrderId.Value,
                IDService = Parameter.ServiceId,
                TotalGrossAmount = orderTotal.TotalWithVat,
                Login = fiberService.Login,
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

        private void FinalizeWorkOrder(bool isSuccess, string reason, Exception exception = null, string details = null)
        {
            if (workOrderId < 1)
                return;

            if (!storedOperationId.HasValue)
                AddOperation(isSuccess, reason, exception, details);

            var workOrderStatus = isSuccess
                ? DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationCompleted
                : DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationNotStarted;

            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, workOrderStatus, processingDateUtc, processingDateUtc, processingDateUtc);
        }

        private DTO.FiberServiceOperation AddOperation(bool isSuccess, string reason, Exception exception = null, string details = null)
        {
            var exceptionString = exception == null ? string.Empty : (exception?.ToString() ?? string.Empty);

            var operation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationDateUtc = processingDateUtc,
                RequestNotificationId = $"VoiceActivation{Result.VoiceId}",

                RequestSuccess = true,
                RequestPayload = string.Empty,
                RequestContent = string.Empty,

                ResponseSuccess = isSuccess,
                ResponsePayload = exceptionString,
                ResponseContent = string.Empty,

                ResponseReasonCode = string.Empty,
                ResponseReasonMessage = reason,

                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingManualExecution = false,
                ProcessingAttempt = 1,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };

            var eventType = isSuccess
                ? DTO.Enums.FiberServiceEventType.VoiceActivated
                : DTO.Enums.FiberServiceEventType.VoiceActivationFailed;

            var result = fiberVoiceProvisioningHelper.AppendWorkOrderOperation(workOrderId, new[] { ReadModel.Enums.FiberServiceEventType.VoiceActivationFailed },
                                                                                eventType, operation);

            if (isSuccess)
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationCompleted,
                                                                    processingDateUtc, processingDateUtc, processingDateUtc);
            }

            return result;
        }

        public override void Reverse()
        {

        }

        class OrderParams
        {
            public string ProductCode { get; set; }
            public decimal Price { get; set; }
            public int Duration { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime AdjustementEndDate { get; set; }
            public DateTime EndDate { get; set; }
        }
    }
}
