using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.PacPal;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OFProcessOrdersProvisioning : OperationBase<DTO.ProcessConnectivityOrdersProvisioningParameter, ReadModel.ProcessConnectivityOrdersProvisioningResult, NullWorkflowOperationValidator<DTO.ProcessConnectivityOrdersProvisioningParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OFProcessOrdersProvisioning(DTO.ProcessConnectivityOrdersProvisioningParameter parameter) : base(parameter) { }

        private static readonly TimeSpan? MigrationStartMinTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.IncomingMigration.Start.MinTimeOfDay"));
        private static readonly TimeSpan? MigrationStartMaxTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.IncomingMigration.Start.MaxTimeOfDay"));
        private static readonly bool MigrationStartOnlyWorkDays = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.IncomingMigration.Start.OnlyWorkDays").ToBool(false);

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new ReadModel.ProcessConnectivityOrdersProvisioningResult
            {
                Picked = 0,
                Processed = 0,
                ProcessedWithErrors = 0,
                Skipped = 0,
                Failed = 0,
                Details = new List<ReadModel.ConnectivityOrderProvisioningProcessingResult>()
            };

            try
            {
                DateTime? processUpToDateTime = null;
                while (true)
                {
                    ReadModel.ServiceOrderToProcess orderToProcess = deliveryReadModelInterface.GetAndLockServiceOrderToProcess(processUpToDateTime, new[] { DTO.Enums.ClassOfService.Fiber });
                    if (orderToProcess == null) break;

                    Result.Picked++;
                    processUpToDateTime = orderToProcess.NextDateTimeToProcessFrom;

                    ProcessOrder(orderToProcess);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROCESSINGFAILURE, ex);
            }

            if (Result.Details.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROCESSINGINCOMPLETE);
            }

            if (Result.Details.Any(result => result.ProcessingError != null || result.ProvisioningError != null))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROCESSEDWITHERRORS);
            }
        }

        private void ProcessOrder(ReadModel.ServiceOrderToProcess orderToProcess)
        {
            OrderProcessingResult processingResult = null;
            OrderProvisioningType? provisioningType = null;

            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(orderToProcess.ServiceId);
                ReadModel.FiberOrderInfo order = GetOrder(orderToProcess.OrderId, service);
                provisioningType = GetProvisioningType(order, service);

                if (PayFreeOrder(order, service, provisioningType))
                {
                    order = GetOrder(orderToProcess.OrderId, service); // reload order data if we inserted payment on the free order
                }

                switch (provisioningType)
                {
                    case OrderProvisioningType.Activation:
                        processingResult = ProcessActivation(order, service);
                        break;

                    case OrderProvisioningType.Renew:
                        processingResult = ProcessRenew(order, service);
                        break;

                    case OrderProvisioningType.PacPal:
                        processingResult = ProcessPacPal(order, service);
                        break;

                    case OrderProvisioningType.Unknown:
                        processingResult = HandleUnknown(order, service);
                        break;
                }
            }
            catch (WorkflowOperationException ex)
            {
                if (processingResult == null) processingResult = new OrderProcessingResult();

                processingResult.ProcessingError = new OrderProcessingError(ex.MessageCode, ex.SystemException);
            }
            catch (Exception ex)
            {
                if (processingResult == null) processingResult = new OrderProcessingResult();

                processingResult.ProcessingError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_ORDERPROCESSINGFAILURE, ex);
            }

            try
            {
                SetOrderProcessingState(orderToProcess, processingResult);
            }
            catch (Exception ex)
            {
                processingResult.ProcessingError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_ORDERSTATESETFAILURE, ex);
            }

            if (processingResult != null)
            {
                if (processingResult.IsProcessed)
                {
                    Result.Processed++;

                    if (processingResult.ProcessingError != null || processingResult.ProvisioningError != null)
                    {
                        Result.ProcessedWithErrors++;
                    }
                }
                else
                {
                    Result.Failed++;
                }

                Result.Details.Add(new ReadModel.ConnectivityOrderProvisioningProcessingResult
                {
                    OrderId = orderToProcess.OrderId,
                    ServiceId = orderToProcess.ServiceId,
                    ProvisioningType = provisioningType?.ToString(),
                    IsProcessed = processingResult.IsProcessed,
                    ProcessingError = processingResult.ProcessingError?.FullDescription,
                    IsProvisioned = processingResult.IsProvisioned,
                    ProvisioningError = processingResult.ProvisioningError?.FullDescription
                });
            }
            else
            {
                Result.Skipped++;
            }
        }

        private bool PayFreeOrder(ReadModel.FiberOrderInfo order, ReadModel.FiberService service, OrderProvisioningType? provisioningType)
        {
            if (order == null || order.IsPaid || order.IsPaymentSet || order.IsCanceled) return false;

            if (service.FiberServiceOrderCustomerTypeId != ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra && provisioningType != OrderProvisioningType.Renew) return false;

            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(order.OrderId.ToString());

            DTO.Enums.ArubaPaymentTypes? paymentType = null;
            if (service.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
            {
                paymentType = DTO.Enums.ArubaPaymentTypes.Credito;
            }
            else if (provisioningType == OrderProvisioningType.Renew && orderTotal.TotalWithVat == 0)
            {
                paymentType = DTO.Enums.ArubaPaymentTypes.Omaggio;
            }

            if (!paymentType.HasValue) return false;

            ReadModel.DeliveryServiceOrder orderContents = technoCommReadModelInterface.GetDeliveryServiceOrder(order.OrderId);
            if (orderContents == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_ORDERNOTEXIST.AddPar(order.OrderId));
            }

            var gestionePagamenti = new ServiceManager().GetGestionePagamentiService();

            ServiceReferences.GestionePagamenti_ServiceReference.returnValues insertPaymentResult = null;
            try
            {
                switch (paymentType.Value)
                {
                    case DTO.Enums.ArubaPaymentTypes.Omaggio:
                        insertPaymentResult = gestionePagamenti.InserisciOmaggio();
                        break;

                    case DTO.Enums.ArubaPaymentTypes.Credito:
                        string inputPrice = orderTotal.TotalWithVat.ToString("F4", new CultureInfo("it-IT"));
                        insertPaymentResult = gestionePagamenti.InserisciCredito(inputPrice);
                        break;
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FREEORDERPAY_REQUESTFAILURE.AddPar("Inserisci"), ex);
            }

            if (insertPaymentResult == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FREEORDERPAY_OPERATIONFAILURE.AddPar("Inserisci", "Returned result is null"));
            }

            int paymentId = -1;
            int.TryParse(insertPaymentResult.returnValue, out paymentId);

            if (paymentId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FREEORDERPAY_OPERATIONFAILURE.AddPar("Inserisci", $"{insertPaymentResult.ErrorNumber} {insertPaymentResult.ErrorDescription}"));
            }

            ServiceReferences.GestionePagamenti_ServiceReference.returnValues setPaymentResult;
            try
            {
                setPaymentResult = gestionePagamenti.ImpostaPagato(paymentId.ToString(), order.OrderId.ToString(), string.Join(";", orderContents.Lines.Select(item => item.UniqueItemId)), (int)paymentType.Value, false);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FREEORDERPAY_REQUESTFAILURE.AddPar("ImpostaPagato"), ex);
            }

            if (setPaymentResult == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FREEORDERPAY_OPERATIONFAILURE.AddPar("ImpostaPagato", "Returned result is null"));
            }

            if (setPaymentResult.ErrorNumber != "0")
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FREEORDERPAY_OPERATIONFAILURE.AddPar("ImpostaPagato", $"{setPaymentResult.ErrorNumber} {setPaymentResult.ErrorDescription}"));
            }

            return true;
        }

        private OrderProcessingResult ProcessPacPal(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            if (order == null)
            {
                var orderFactory = FiberOrderFactory.ForService(service.ServiceID, new COMM_ReadModelInterface(UserContext))
                    .SetSalesArea(service.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                    .SetCustomer(service.CustomerID, new TECHNO_CUST_ReadModelInterface(UserContext));

                DTO.ArubaOrderItem orderItem = orderFactory.CreatePacPalOrderItemDto(service);
                orderFactory.InsertOrderItem(orderItem, technoCommModelInterface);

                return new OrderProcessingResult
                {
                    ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_ORDERPROCESSING_ORDERINCOMPLETE),
                    IsProcessed = false
                };
            }

            if (!order.IsPaid)
            {
                return new OrderProcessingResult
                {
                    ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_ORDERPROCESSING_ORDERNOTPAID),
                    IsProcessed = false
                };
            }

            return new OrderProcessingResult { IsProcessed = true };
        }

        private OrderProcessingResult ProcessActivation(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            if (order.IsCanceled)
            {
                return ProcessActivationCancel(order, service);
            }

            bool isOrderConfirmed = service.ActivationOrderConfirmedOnUtc.HasValue || order.IsPaid || order.IsSddPaymentInProgress;

            if (!isOrderConfirmed)
            {
                if (FiberOrderUnpaidExpirationUtility.GetExpirationDate(service.CreatedOnUtc).ToLocalTime().Date <= DateTime.Today)
                {
                    return ProcessActivationCancel(order, service);
                }

                return null;
            }

            bool canStartProvisioning = service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Activating;

            if (!canStartProvisioning)
            {
                bool isDocumentCheckRequired = service.FiberServiceOrderCustomerTypeId != ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra;

                ReadModel.CustomerDocumentValidityInfo identityDocumentValidityInfo = null;
                if (isDocumentCheckRequired && service.ServiceCustomerDocumentId.HasValue)
                {
                    identityDocumentValidityInfo = deliveryReadModelInterface.GetCustomerDocumentValidityInfo(service.ServiceCustomerDocumentId.Value);
                }

                DTO.Enums.ConnectivityServiceStatus newServiceStatus = GetActivationPreProvisioningServiceStatus(identityDocumentValidityInfo, isOrderConfirmed, isDocumentCheckRequired);
                canStartProvisioning = newServiceStatus == DTO.Enums.ConnectivityServiceStatus.Activating;

                OrderProcessingResult preProvisioningResult = ProcessActivationPreProvisioningStatusChange(order, service, newServiceStatus, isOrderConfirmed);
                if (!preProvisioningResult.IsProvisioned)
                {
                    return preProvisioningResult;
                }
            }

            if (canStartProvisioning && service.ActivationType.IsMigration())
            {
                canStartProvisioning = (!MigrationStartOnlyWorkDays || DateTime.Today.IsWorkDay())
                    && (!MigrationStartMinTimeOfDay.HasValue || DateTime.Now.TimeOfDay >= MigrationStartMinTimeOfDay.Value)
                    && (!MigrationStartMaxTimeOfDay.HasValue || DateTime.Now.TimeOfDay <= MigrationStartMaxTimeOfDay.Value);

                if (canStartProvisioning)
                {
                    var voiceService = deliveryReadModelInterface.GetFiberServiceVoice(service.ServiceID);
                    if (voiceService != null && voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        // NP Documents validated by MN, or Manual+Activating
                        canStartProvisioning = voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.Activating
                                || voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.ActivationSuccess
                                || voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.ActivationCanceled
                                || voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.Deactivating
                                || voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.DeactivationError
                                || voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.DeactivationSuccess
                                || (voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation
                                    && voiceService.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Activating);
                    }
                }
            }

            if (!canStartProvisioning)
            {
                return null;
            }

            return service.ActivationType.IsMigration()
                ? ProcessMigrationStart(order, service)
                : ProcessNewDeliveryStart(order, service);
        }

        private OrderProcessingResult ProcessNewDeliveryStart(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            var result = new OrderProcessingResult();

            var request = new DTO.StartFiberActivationRequest
            {
                ServiceId = service.ServiceID,
                IsAutomaticRequest = true
            };
            MessageBrokerResponse response = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFStartFiberActivation", request, false);
            ReadModel.FiberProvisioningOperationResult operationResult = response.GetResultValue<ReadModel.FiberProvisioningOperationResult>();

            result.IsProvisioned = operationResult != null && operationResult.IsProvisioningSuccess;
            result.IsProcessed = operationResult != null;

            if (response.Error != null)
            {
                result.ProvisioningError = new OrderProcessingError(response.Error.MessageCode, response.Error.SystemException);
            }

            return result;
        }

        private OrderProcessingResult ProcessMigrationStart(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            var result = new OrderProcessingResult();

            var request = new DTO.StartIncomingFiberMigrationRequest
            {
                ActivationOrderId = order.OrderId,
                IsAutomaticRequest = true
            };
            MessageBrokerResponse response = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFStartIncomingFiberMigration", request, false);
            ReadModel.FiberProvisioningOperationResult operationResult = response.GetResultValue<ReadModel.FiberProvisioningOperationResult>();

            result.IsProvisioned = operationResult != null && operationResult.IsProvisioningSuccess;
            result.IsProcessed = operationResult != null;

            if (response.Error != null)
            {
                result.ProvisioningError = new OrderProcessingError(response.Error.MessageCode, response.Error.SystemException);
            }

            return result;
        }

        private OrderProcessingResult ProcessActivationPreProvisioningStatusChange(ReadModel.FiberOrderInfo order, ReadModel.FiberService service, DTO.Enums.ConnectivityServiceStatus newServiceStatus, bool isOrderConfirmed)
        {
            bool setActivationOrderConfirmed = !service.ActivationOrderConfirmedOnUtc.HasValue && isOrderConfirmed;

            if ((int)newServiceStatus == (int)service.ConnectivityStatus && !setActivationOrderConfirmed)
            {
                return new OrderProcessingResult { IsProvisioned = true };
            }

            var result = new OrderProcessingResult();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceConnectivityStatus(service.ServiceID, newServiceStatus);

                if (setActivationOrderConfirmed)
                {
                    deliveryModelInterface.SetFiberServiceActivationOrderConfirmed(service.ServiceID, DateTime.UtcNow);

                    bool? isPaid = !order.IsPaid && order.IsSddPaymentInProgress
                        ? null // fake SDD payment
                        : (bool?)true;

                    deliveryModelInterface.SetFiberServiceOrderPaymentInfo(service.FirstOrderAdditionalInfoId.Value, isPaid, DateTime.UtcNow); // left for compatibility reasons, we should remove this later after ensuring that no place relies on this
                }

                deliveryModelInterface.CommitTransaction();

                result.IsProvisioned = true;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROVISIONINGSAVEFAILURE.AddPar("service", nameof(ProcessActivationPreProvisioningStatusChange)), ex);
            }

            if (setActivationOrderConfirmed && result.IsProvisioned)
            {
                try
                {
                    NotifyCustomer(service.ServiceID, order.OrderId, DTO.Enums.FiberServiceEventType.ActivationRequestSent);
                }
                catch (Exception ex)
                {
                    result.IsProvisioned = false;
                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_NOTIFICATIONFAILURE.AddPar("customer", nameof(ProcessActivationPreProvisioningStatusChange)), ex);
                }
            }

            return result;
        }

        private OrderProcessingResult ProcessActivationCancel(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            var result = new OrderProcessingResult();

            if (!order.IsCanceled)
            {
                DTO.TransationResult dbResult = null;
                try
                {
                    dbResult = technoCommModelInterface.CancelOrder(order.OrderId);
                }
                catch (Exception ex)
                {
                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_ORDERCANCELFAILURE.AddPar("see details"), ex);
                }

                if (dbResult != null && dbResult.ReturnValue != 1)
                {
                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_ORDERCANCELFAILURE.AddPar($"{dbResult.ReturnValue} - {dbResult.DescErrore}"));
                }
            }

            if (result.ProvisioningError == null)
            {
                try
                {
                    deliveryModelInterface.BeginTransaction();

                    deliveryModelInterface.SetFiberServiceConnectivityStatus(service.ServiceID, DTO.Enums.ConnectivityServiceStatus.ActivationCancelled);
                    deliveryModelInterface.SetFiberServiceInternalStatus(service.ServiceID, DTO.Enums.ServiceStatus.ActivationCanceled, DateTime.UtcNow);

                    deliveryModelInterface.MarkServiceOrderAsProcessed(service.ServiceID, order.OrderId);

                    deliveryModelInterface.CommitTransaction();

                    result.IsProcessed = true;
                    result.IsStateSaved = true;
                }
                catch (Exception ex)
                {
                    deliveryModelInterface.RollbackTransaction();

                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROVISIONINGSAVEFAILURE.AddPar("service", nameof(ProcessActivationCancel)), ex);
                }
            }

            if (result.IsProcessed)
            {
                try
                {
                    NotifyCustomer(service.ServiceID, order.OrderId, DTO.Enums.FiberServiceEventType.ActivationCancelled);
                }
                catch (Exception ex)
                {
                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_NOTIFICATIONFAILURE.AddPar("customer", nameof(ProcessActivationCancel)), ex);
                }
            }

            return result;
        }

        private static DTO.Enums.ConnectivityServiceStatus GetActivationPreProvisioningServiceStatus(ReadModel.CustomerDocumentValidityInfo identityDocumentValidityInfo, bool isOrderConfirmed, bool isDocumentCheckRequired = true)
        {
            if (!isOrderConfirmed)
            {
                return DTO.Enums.ConnectivityServiceStatus.WaitingForPayment;
            }

            if (isDocumentCheckRequired && (identityDocumentValidityInfo == null || identityDocumentValidityInfo.ValidationStatus != ReadModel.Enums.CustomerDocumentValidationStatus.Valid || !identityDocumentValidityInfo.IsValid))
            {
                switch (identityDocumentValidityInfo?.ValidationStatus)
                {
                    case ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete:
                        return DTO.Enums.ConnectivityServiceStatus.WaitingForIdentityDocument;

                    case ReadModel.Enums.CustomerDocumentValidationStatus.Waiting:
                        return DTO.Enums.ConnectivityServiceStatus.WaitingForIdentityDocumentValidation;

                    case ReadModel.Enums.CustomerDocumentValidationStatus.Invalid:
                        return DTO.Enums.ConnectivityServiceStatus.IdentityDocumentValidationFailed;

                    default:
                        return DTO.Enums.ConnectivityServiceStatus.WaitingForIdentityDocument;
                }
            }

            return DTO.Enums.ConnectivityServiceStatus.Activating;
        }

        private OrderProcessingResult ProcessRenew(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            var result = new OrderProcessingResult();

            if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated || service.AutoDeactivationRequested && service.IsAutoDeactivationEnabled)
            {
                result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_SERVICEDEACTIVATED);
                result.IsProcessed = service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated;
                return result;
            }

            if (order.IsCanceled)
            {
                return ProcessRenewCancel(order, service);
            }

            if (!order.IsPaid)
            {
                return null;
            }

            if (!service.ExpiresOnUtc.HasValue)
            {
                result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_SERVICEEXPIRATIONNOTSET);
                return result;
            }

            var provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            provisioningLock.Set(service.ServiceID);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(service.ServiceID); // get current data after acquiring lock

                if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated || service.AutoDeactivationRequested && service.IsAutoDeactivationEnabled)
                {
                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_SERVICEDEACTIVATED);
                    result.IsProcessed = service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated;
                }
                else
                {
                    result = ProcessRenewProvisioning(order, service);
                }
            }
            finally
            {
                provisioningLock.Release();
            }

            return result;
        }

        private OrderProcessingResult ProcessRenewProvisioning(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Suspended && service.IsAutoSuspensionEnabled && service.SuspensionReason != ReadModel.Enums.FiberServiceSuspensionReason.RevertedSddPayment || service.AutoSuspensionRequested)
            {
                OrderProcessingResult serviceResumeResult = ProcessServiceResume(order, service);

                if (!serviceResumeResult.IsProvisioned)
                {
                    return serviceResumeResult;
                }
            }

            var result = new OrderProcessingResult();

            DateTime currentExpirationDate = service.ExpiresOnUtc.Value.Date;
            DateTime newExpirationDate = currentExpirationDate.AddMonths(service.Duration).Date;

            if (!order.IsDelivered)
            {
                try
                {
                    technoCommModelInterface.SetOrderEvaded(order.OrderId, DateTime.Now, currentExpirationDate, newExpirationDate);
                }
                catch (Exception ex)
                {
                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROVISIONINGSAVEFAILURE.AddPar("order", nameof(ProcessRenewProvisioning)), ex);
                }
            }

            if (result.ProvisioningError == null)
            {
                try
                {
                    deliveryModelInterface.BeginTransaction();

                    deliveryModelInterface.SetServiceExpirationDate(service.ServiceID, newExpirationDate);
                    deliveryModelInterface.SetFiberServicePendingRenewOrderId(service.ServiceID, null);

                    deliveryModelInterface.MarkServiceOrderAsProcessed(service.ServiceID, order.OrderId);
                    deliveryModelInterface.CommitTransaction();

                    result.IsProvisioned = true;
                    result.IsProcessed = true;
                    result.IsStateSaved = true;
                }
                catch (Exception ex)
                {
                    deliveryModelInterface.RollbackTransaction();

                    result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROVISIONINGSAVEFAILURE.AddPar("service", nameof(ProcessRenewProvisioning)), ex);
                }
            }

            return result;
        }

        private OrderProcessingResult ProcessServiceResume(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            var request = new DTO.ResumeFiberServiceRequest
            {
                ServiceId = service.ServiceID,
                OrderId = order.OrderId,
                IsAutomaticOperation = true
            };
            MessageBrokerResponse response = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFResumeFiberService", request, false);

            return new OrderProcessingResult
            {
                IsProvisioned = response.Success,
                ProvisioningError = response.Error != null ? new OrderProcessingError(response.Error.MessageCode, response.Error.SystemException) : null
            };
        }

        private OrderProcessingResult HandleUnknown(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            return new OrderProcessingResult
            {
                ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROVISIONINGTYPEUNKNOWN),
                IsProcessed = true
            };
        }

        private OrderProcessingResult ProcessRenewCancel(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            var result = new OrderProcessingResult();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServicePendingRenewOrderId(service.ServiceID, null);

                deliveryModelInterface.MarkServiceOrderAsProcessed(service.ServiceID, order.OrderId);

                deliveryModelInterface.CommitTransaction();

                result.IsProcessed = true;
                result.IsStateSaved = true;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                result.ProvisioningError = new OrderProcessingError(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_PROVISIONINGSAVEFAILURE.AddPar("service", nameof(ProcessRenewCancel)), ex);
            }

            return result;
        }

        private void SetOrderProcessingState(ReadModel.ServiceOrderToProcess orderToProcess, OrderProcessingResult processingResult)
        {
            if (processingResult != null && processingResult.IsStateSaved) return; // order was already marked as processed in the specific provisioning method

            if (processingResult != null && processingResult.IsSuccess)
            {
                deliveryModelInterface.MarkServiceOrderAsProcessed(orderToProcess.ServiceId, orderToProcess.OrderId);
            }
            else
            {
                string errorMessage = null;
                if (processingResult != null)
                {
                    errorMessage = string.Format("Unable to process Fiber Service {0}, Order {1}: {2}", orderToProcess.ServiceId, orderToProcess.OrderId, processingResult.AggregatedErrorMessage);
                }

                try
                {
                    // try to reset order processing lock
                    deliveryModelInterface.ResetServiceOrderToProcess(orderToProcess.ServiceId, orderToProcess.OrderId, errorMessage);
                }
                catch
                {
                    // fail silently - lock will be released automatically after timeout and order will be processed again
                }
            }
        }

        private static OrderProvisioningType GetProvisioningType(ReadModel.FiberOrderInfo order, ReadModel.FiberService service)
        {
            if (service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberPacPal)
            {
                return OrderProvisioningType.PacPal;
            }

            if ((service.InternalStatus == ReadModel.Enums.ServiceStatuses.NotActive || service.InternalStatus == ReadModel.Enums.ServiceStatuses.ActivatingError) && !order.IsRenew)
            {
                return OrderProvisioningType.Activation;
            }

            if (order.IsRenew)
            {
                return OrderProvisioningType.Renew;
            }

            return OrderProvisioningType.Unknown;
        }

        private ReadModel.FiberOrderInfo GetOrder(int orderId, ReadModel.FiberService service)
        {
            bool? isEmptyOrder;
            ReadModel.FiberOrderInfo order = technoServReadModelInterface.GetFiberOrderInfo(orderId, out isEmptyOrder);

            bool orderExists = order != null || service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberPacPal && isEmptyOrder == true;
            if (!orderExists)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_ORDERPROCESSING_ORDERNOTEXIST.AddPar(orderId));
            }

            return order;
        }

        private void NotifyCustomer(int serviceId, int orderId, DTO.Enums.FiberServiceEventType eventType)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberOrderProcessingEventToCustomer", new DTO.FiberOrderProcessingEventCustomerNotification
            {
                EventType = eventType,
                ServiceId = serviceId,
                OrderId = orderId
            });
        }

        public override void Reverse()
        {
        }

        class OrderProcessingResult
        {
            public bool IsProvisioned { get; set; }
            public OrderProcessingError ProvisioningError { get; set; }
            public bool IsProcessed { get; set; }
            public OrderProcessingError ProcessingError { get; set; }

            public bool IsSuccess => IsProcessed && ProcessingError == null;
            public string AggregatedErrorMessage => $"{ProvisioningError?.ShortDescription};{ProcessingError?.ShortDescription}".Trim(';');

            public bool IsStateSaved { get; set; }
        }

        class OrderProcessingError
        {
            public string ShortDescription { get; }
            public string FullDescription { get; }

            public OrderProcessingError(MessageCode errorCode, Exception exception = null)
            {
                ShortDescription = ProcessingErrorUtility.GetDescription(errorCode);
                FullDescription = ProcessingErrorUtility.GetDescription(errorCode, exception);
            }
        }

        enum OrderProvisioningType
        {
            Unknown = 0,
            Activation = 1,
            Upgrade = 2,
            Renew = 3,
            PacPal = 4
        }
    }
}