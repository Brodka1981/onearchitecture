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
    public class OPFiberServiceVoiceStartActivate : OperationBase<DTO.OnlyServiceId, ReadModel.FiberServiceVoiceActivationResponse, NullWorkflowOperationValidator<DTO.OnlyServiceId>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPFiberServiceVoiceStartActivate(DTO.OnlyServiceId parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Voice.Activation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private ReadModel.FiberService service;

        private int? savedOrderId;
        private int? savedOrderItemId;
        private int? storedOperationId;

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceActivationResponse();

            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            //Questo valida i parametri in ingresso
            ValidateData();

            try
            {
                //CreateLogEventi();
                CreateOrder();
                SaveRequest();
                TryPayOrder();

                Result.IsSuccess = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATEFAILURE.AddPar("Fibra Voice"), ex);
            }
        }

        private void ValidateData()
        {
            if (Parameter == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (Parameter.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (service == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            
            if (!service.VoiceAdditionalServiceId.HasValue)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTPRESENT.AddPar(Parameter.ServiceId));

            var voice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
            if (voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeActivated)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_STATUS_MISMATCH.AddPar(ReadModel.Enums.ServiceStatuses.ToBeActivated.ToString(), voice.VoiceServiceStatus.ToString()));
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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPREPAREFAILURE.AddPar("Fibra Voice", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPREPAREFAILURE.AddPar("Fibra Voice", "see SystemException"), ex);
            }

            try
            {
                SaveOrder(orderParams);
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERSAVEFAILURE.AddPar("Fibra Voice", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERSAVEFAILURE.AddPar("Fibra Voice", "see SystemException"), ex);
            }
        }

        private OrderParams CalculateOrderParams()
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            ReadModel.Catalog catalog = CatalogOrderHelper.CreateConnectivityCatalog(commReadModelInterface);
            var catalogOrderHelper = new CatalogOrderHelper(catalog, commReadModelInterface);

            string voiceProductCode = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes()
                .Single(typeInfo => typeInfo.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice).ProductCode;

            decimal monthlyPrice = catalogOrderHelper.GetProductPrice(voiceProductCode, service.FiberServiceTypeCode, ReadModel.Enums.PricingType.FirstPurchase);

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
                ProductCode = voiceProductCode,
                Price = adjustmentPrice + nextBillingCyclePrice,
                Duration = monthsToAdjust + billingCycleDuration
            };
        }

        private void SaveOrder(OrderParams orderParams)
        {
            try
            {
                var orderFactory = new FiberOrderFactory(UserContext, Parameter.ServiceId, service.CustomerID);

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
            DateTime initialVoiceRenewDate = service.GetNextBillingCycleDate(1).Date; // static IP activation order is valid also for the next billing cycle

            try
            {
                deliveryModelInterface.BeginTransaction();
                                
                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.StaticIpv4Activation,
                    FiberServiceId = Parameter.ServiceId,
                    OrderCodeOLO = $"Voice_{service.VoiceAdditionalServiceId.Value}A",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationNotStarted
                });

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(service.VoiceAdditionalServiceId.Value, DTO.Enums.ServiceStatus.ToBeActivated, null, workOrderId);
                deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(service.VoiceAdditionalServiceId.Value, initialVoiceRenewDate, savedOrderItemId.Value);

                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId, service.OFServiceId);

                storedOperationId = deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.VoiceActivationRequested, GetCurrentOperation(true));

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
                RequestReasonMessage = string.Format(OperationReasonMessage, UserContext.UserName),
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
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPAYFAILURE.AddPar("Fibra Voice", savedOrderId.Value, ex.Message);
                processingError = ex;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_ORDERPAYFAILURE.AddPar("Fibra Voice", savedOrderId.Value, "see SystemException");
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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_ACTIVATION_AUTOPAYNOTACTIVE.AddPar("Fibra Voice", savedOrderId.Value));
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
                IDCollegamento = Parameter.ServiceId,
                IDOrdine = savedOrderId.Value,
                IDService = Parameter.ServiceId,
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

        }

        class OrderParams
        {
            public string ProductCode { get; set; }
            public decimal Price { get; set; }
            public int Duration { get; set; }
        }
    }
}
