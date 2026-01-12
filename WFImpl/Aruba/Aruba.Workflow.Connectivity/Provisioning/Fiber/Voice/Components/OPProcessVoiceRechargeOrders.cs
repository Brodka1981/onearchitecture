using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Enums = Aruba.Business.ReadModel.Enums;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessVoiceRechargeOrders : OperationBase<DTO.ProcessVoiceRechargeOrdersParameters, ReadModel.ProcessVoiceRechargeOrdersResult, NullWorkflowOperationValidator<DTO.ProcessVoiceRechargeOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private static readonly int MaxAttemptsCount = ConfigurationManager.AppSettings.Get("Fiber.Voice.RechargeMaxAttempts").ToInt(960);

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly ServiceProvisioningLock provisioningLock;
        private readonly ServiceOperationHelper serviceOperationHelper;
        private readonly CUST_ReadModelInterface custReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly TECHNO_COMM_ModelInterface technoCommModelInterface;
        private readonly NotificationHelper notificationHelper;
        private readonly FiberVoiceProfileResolver fiberVoiceProfileResolver;
        private readonly IMessageNetServiceProvider messageNetService;

        private ReadModel.ProcessVoiceRechargeOrdersResultDetail currentResultDetail;
        private DateTime processingDateUtc;

        // Context
        private ReadModel.FiberVoiceRechargeDetailsModel rechargeOrder;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceBillingRate serviceBillingRate;
        private ReadModel.FiberServiceVoice serviceVoice;
        private ReadModel.FiberServiceVoiceProfile serviceVoiceProfile;
        private int? workOrderId;
        private ReadModel.FiberServiceOperation previousOperation;

        public OPProcessVoiceRechargeOrders(DTO.ProcessVoiceRechargeOrdersParameters parameter) : base(parameter)
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);
            fiberVoiceProfileResolver = new FiberVoiceProfileResolver(deliveryReadModelInterface);
            messageNetService = MessageNetServiceProviderFactory.GetProvider();
        }

        public override void Run()
        {
            Result = new ReadModel.ProcessVoiceRechargeOrdersResult();
            Result.Details = new List<ReadModel.ProcessVoiceRechargeOrdersResultDetail>();

            var ordersToProcess = technoCommReadModelInterface.GetFiberVoiceRechargeDetails(null, null, null);
            foreach (var order in ordersToProcess)
            {
                processingDateUtc = DateTime.UtcNow;

                currentResultDetail = new ReadModel.ProcessVoiceRechargeOrdersResultDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                try
                {
                    rechargeOrder = order;
                    ProcessOrder();

                    if (string.IsNullOrEmpty(currentResultDetail.ProcessingError))
                    {
                        Result.Processed++;
                        currentResultDetail.IsProcessed = true;
                    }
                    else
                    {
                        Result.InError++;
                    }
                }
                catch (WorkflowOperationException ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
                catch (Exception ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
            }
        }

        private void ProcessOrder()
        {
            ApiResult apiResult = null;
            var errorDetails = string.Empty;

            try
            {
                SetProvisioningContext();
                provisioningLock.Set(service.ServiceID);

                GetOrCreateWorkOrder();

                apiResult = SetUserPriceList();
                if (apiResult == null || !apiResult.IsSucceeded(out errorDetails)) // Needs to be out of transaction
                    throw new Exception($"Set User Price list failed{Environment.NewLine}{errorDetails}");

                if (serviceVoice.VoiceServiceStatus != Enums.ServiceStatuses.Active)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTACTIVE);
                }

                apiResult = ElaborateUpdateCredit(); // Atomic
                if (apiResult == null || !apiResult.IsSucceeded(out errorDetails)) // Needs to be out of transaction
                    throw new Exception($"Add User Credit failed{Environment.NewLine}{errorDetails}");

                FinalizeWorkOrder(true, apiResult, details: errorDetails);
            }
            catch (Exception ex)
            {
                currentResultDetail.ProcessingError = $"{apiResult?.ResponseContentPretty ?? string.Empty}{Environment.NewLine}{ex}";
                FinalizeWorkOrder(false, apiResult, ex);

                return;
            }
            finally
            {
                provisioningLock.Release();
            }

            try
            {
                NotifiyCustomer();
            }
            catch (Exception ex)
            {
                currentResultDetail.ProcessingError = ex.ToString();
            }
        }

        private void SetProvisioningContext()
        {
            currentResultDetail.OrderId = rechargeOrder.OrderId;
            currentResultDetail.ServiceId = rechargeOrder.FiberServiceId;

            service = deliveryReadModelInterface.GetFiberService(rechargeOrder.FiberServiceId);
            serviceVoice = deliveryReadModelInterface.GetFiberServiceVoice(rechargeOrder.FiberServiceId);
            serviceVoiceProfile = fiberVoiceProfileResolver.GetProfileById(serviceVoice.VoiceProfileId)
                ?? fiberVoiceProfileResolver.GetDefault();

            if (string.IsNullOrEmpty(serviceVoice.MessageNetUserId))
                throw new Exception("Invalid Message Net User Id");

            if (serviceVoiceProfile == null)
                throw new Exception("Invalid voice profile");

            if (!rechargeOrder.Amount.HasValue)
                throw new Exception("Invalid amount");

            serviceBillingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(rechargeOrder.FiberServiceId).Single();
        }

        private void GetOrCreateWorkOrder()
        {
            if (rechargeOrder.WorkOrderId.HasValue)
            {
                workOrderId = rechargeOrder.WorkOrderId;
            }
            else
            {
                workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.VoiceRecharge,
                    FiberServiceId = rechargeOrder.FiberServiceId,
                    OrderId = rechargeOrder.OrderId,
                    OrderCodeOLO = $"ARU_{rechargeOrder.OrderId}",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceRechargeNotStarted
                });

                technoCommModelInterface.UpdateFiberVoiceRechargeDetailsWorkOrder(rechargeOrder.DetailsId, workOrderId.Value);
            }

            currentResultDetail.WorkOrderId = workOrderId.Value;
            previousOperation = GetPreviousOperation(workOrderId.Value);
        }

        private ReadModel.FiberServiceOperation GetPreviousOperation(int workOrderId)
        {
            var serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId, null, null, "RequestDateUtc", "DESC").Operations;
            return serviceOperations.FirstOrDefault(op => op.EventType == Enums.FiberServiceEventType.VoiceRechargeFailed);
        }

        private ApiResult<MNAddUserCreditResult> ElaborateUpdateCredit()
        {
            ApiResult<MNAddUserCreditResult> addCreditResult = null;

            technoCommModelInterface.BeginTransaction();

            try
            {
                var validityDate = processingDateUtc.ToLocalTime().Date;

                technoCommModelInterface.UpdateFiberVoiceRechargeDetailsStatus(rechargeOrder.DetailsId, Enums.FiberServiceVoiceRechargeStatus.Elaborated);
                technoCommModelInterface.SetItemEvaded(rechargeOrder.ItemsId, DateTime.Now, validityDate, validityDate);

                addCreditResult = AddUserCreditSafe();

                string errorDetails;
                if (addCreditResult == null || !addCreditResult.IsSucceeded(out errorDetails))
                    throw new Exception("Add User Credit failed");

                technoCommModelInterface.CommitTransaction();
            }
            catch
            {
                technoCommModelInterface.RollbackTransaction();
            }

            return addCreditResult;
        }

        private ApiResult<MNAddUserCreditResult> AddUserCreditSafe()
        {
            try
            {
                var addCreditResult = messageNetService.AddUserCredit(serviceVoice.MessageNetUserId, (float)rechargeOrder.Amount.Value);
                return addCreditResult;
            }
            catch //(Exception ex)
            {
                return null;
            }
        }

        private ApiResult<MNSetPriceListResult> SetUserPriceList()
        {
            try
            {
                var setPriceListResult = messageNetService.SetPriceList(serviceVoice.MessageNetUri, serviceVoiceProfile.MessageNetPriceListId.ToString());
                return setPriceListResult;
            }
            catch //(Exception ex)
            {
                return null;
            }
        }

        private void FinalizeWorkOrder(bool isSuccess, ApiResult result, Exception exception = null, string details = null)
        {
            if (!workOrderId.HasValue)
                return;

            var operation = AddOperationResult(isSuccess, result, exception, details);

            var workOrderStatus = isSuccess
                ? DTO.Enums.FiberServiceWorkOrderStatus.VoiceRechargeCompleted
                : DTO.Enums.FiberServiceWorkOrderStatus.VoiceRechargeNotStarted;

            var rechargeStatus = isSuccess
                ? Enums.FiberServiceVoiceRechargeStatus.Elaborated
                : Enums.FiberServiceVoiceRechargeStatus.ToBeElaborated;

            if (operation.ProcessingAttempt >= MaxAttemptsCount)
            {
                workOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.VoiceRechargeFailed;
                rechargeStatus = Enums.FiberServiceVoiceRechargeStatus.Error;
            }

            technoCommModelInterface.UpdateFiberVoiceRechargeDetailsStatus(rechargeOrder.DetailsId, rechargeStatus);

            if (isSuccess)
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, workOrderStatus, processingDateUtc, processingDateUtc, processingDateUtc);
            }
            else
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, workOrderStatus, processingDateUtc);
            }

            //if (operation.ProcessingAttempt >= 100)
            //    OpenJiraIssueToSdo();
        }

        private DTO.FiberServiceOperation AddOperationResult(bool isSuccess, ApiResult result, Exception exception = null, string details = null)
        {
            if (!workOrderId.HasValue)
                return null;

            try
            {
                var exceptionString = exception == null ? string.Empty : $"{Environment.NewLine}{exception?.ToString()}";

                var responseReason = string.Empty;
                //if (!isSuccess)
                //{
                //    try
                //    {
                //        var jsonParsed = JsonConvert.DeserializeObject<JObject>(result.ResponseRaw);
                //        responseReason = jsonParsed["description"].Value<string>();
                //    }
                //    catch
                //    {

                //    }
                //}

                var operation = new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestNotificationId = $"Order{rechargeOrder.OrderId}",
                    RequestNotificationDateUtc = processingDateUtc,

                    RequestSuccess = true,
                    RequestPayload = result?.RequestRawMasked,
                    RequestContent = result?.RequestContentMasked,

                    ResponseSuccess = isSuccess,
                    ResponseReasonCode = string.Empty,
                    ResponseReasonMessage = responseReason,
                    ResponsePayload = (result?.ResponseRaw ?? string.Empty) + exceptionString,
                    ResponseContent = result?.ResponseContentPretty,

                    ProcessingSessionId = ParentWorkflow.Message.SessionID,
                    ProcessingMessageId = ParentWorkflow.Message.MessageId,
                    ProcessingManualExecution = false,
                    ProcessingAttempt = 1,
                    ProcessingSuccess = isSuccess,
                    ProcessingDetails = details
                };

                var eventType = isSuccess
                    ? DTO.Enums.FiberServiceEventType.VoiceRechargeCompleted
                    : DTO.Enums.FiberServiceEventType.VoiceRechargeFailed;

                serviceOperationHelper.AddOrMergeOperation(workOrderId.Value, eventType, operation, previousOperation);

                return operation;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        //private void OpenJiraIssueToSdo()
        //{
        //}

        private void NotifiyCustomer()
        {
            var userInfo = messageNetService.GetUserInfo(serviceVoice.MessageNetUserId);
            var uriInfo = userInfo.ResponseContent.Uris.First();
            var orderTotal = technoCommReadModelInterface.GetOrderTotal(rechargeOrder.OrderId.ToString());
            var balance = deliveryReadModelInterface.GetFiberServiceVoiceMessageNetBalanceWithVat(userInfo.ResponseContent, serviceBillingRate.OrderVatRate);

            var notification = BuildSmsNotification(service, orderTotal.TotalWithVat, uriInfo.Cli, balance);
            notificationHelper.SendCustomerNotification(service, rechargeOrder.OrderId, notification);
        }

        private FiberCustomerNotification BuildSmsNotification(ReadModel.FiberService service, decimal importoRicarica, string numero, float saldoCredito)
        {
            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.VoiceRechargeSms,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("IMPORTO_RICARICA", $"{importoRicarica:0.00}"),
                    new NTF.Parameter("NUMERO", numero),
                    new NTF.Parameter("SALDO_CREDITO", $"{saldoCredito:0.00}")
                },
                SendEmailToCustomer = false,
                SendSmsToCustomer = true,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = GetEventContextCode()
            };
        }

        private string GetEventContextCode()
        {
            return $"EventId_{Guid.NewGuid()}";
        }

        public override void Reverse()
        {

        }
    }
}
