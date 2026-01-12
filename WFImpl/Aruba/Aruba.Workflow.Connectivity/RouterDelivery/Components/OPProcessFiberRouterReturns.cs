using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberRouterReturns : OperationBase<DTO.ProcessFiberRouterReturnsParameter, ReadModel.ProcessFiberRouterReturnsResult, NullWorkflowOperationValidator<DTO.ProcessFiberRouterReturnsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const string RouterReturnNeededReminderCode = "RouterReturnPending";

        public OPProcessFiberRouterReturns(DTO.ProcessFiberRouterReturnsParameter parameter) : base(parameter) { }

        private static readonly int PendingRouterReturnsThresholdDays = ConfigurationManager.AppSettings.Get("Fiber.RouterReturn.PendingRouterReturnsThresholdDays").ToInt(30);
        private static readonly int OrderCreationNoPickupScheduledThresholdDays = ConfigurationManager.AppSettings.Get("Fiber.RouterReturn.OrderCreationNoPickupScheduledThresholdDays").ToInt(45);
        private static readonly int OrderCreationAfterPickupScheduledThresholdDays = ConfigurationManager.AppSettings.Get("Fiber.RouterReturn.OrderCreationAfterPickupScheduledThresholdDays").ToInt(7);
        private static readonly TimeSpan? SmsNotificationMinTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.SmsNotificationWindow.MinTimeOfDay"));
        private static readonly TimeSpan? SmsNotificationMaxTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.SmsNotificationWindow.MaxTimeOfDay"));

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private NotificationHelper notificationHelper;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            Result = new ReadModel.ProcessFiberRouterReturnsResult
            {
                Details = new List<ReadModel.ProcessFiberRouterReturnsProcessingResult>()
            };

            var processingResults = new List<ProcessingResult>();
            try
            {
                List<ProcessingResult> results = ProcessReturns();
                processingResults.AddRange(results);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_PROCESSINGUNFINISHED, ex);
            }
            finally
            {
                Result.Details = processingResults.OrderBy(result => result.IsSuccess).Select(result => result.ToWorkflowResult()).ToList();
                Result.NotificationsSent = processingResults.Count(result => result.ProcessingState == ProcessingResult.State.NotificationSent);
                Result.OrderCreationsEnqueued = processingResults.Count(result => result.ProcessingState == ProcessingResult.State.OrderCreationEnqueued);
                Result.OrdersPaid = processingResults.Count(result => result.ProcessingState == ProcessingResult.State.OrderPaid);
                Result.OrdersUnpaid = processingResults.Count(result => result.ProcessingState == ProcessingResult.State.OrderUnpaid);
                Result.Errors = processingResults.Count(result => !result.IsSuccess);
            }

            if (processingResults.Any(result => !result.IsSuccess))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private List<ProcessingResult> ProcessReturns()
        {
            bool isInsideSmsNotificationWindow = (!SmsNotificationMinTimeOfDay.HasValue || SmsNotificationMinTimeOfDay.Value <= DateTime.Now.TimeOfDay) && (!SmsNotificationMaxTimeOfDay.HasValue || SmsNotificationMaxTimeOfDay.Value >= DateTime.Now.TimeOfDay);

            DateTime deactivationRequestedBeforeUtc = DateTime.Today.AddDays(-PendingRouterReturnsThresholdDays + 1);
            List<ReadModel.FiberServicePendingRouterReturn> pendingRouterReturns = deliveryReadModelInterface.GetFiberServicePendingRouterReturns(deactivationRequestedBeforeUtc, RouterReturnNeededReminderCode);

            var results = new List<ProcessingResult>();
            foreach (ReadModel.FiberServicePendingRouterReturn routerReturn in pendingRouterReturns)
            {
                try
                {
                    ProcessingResult result = null;
                    switch (routerReturn.RouterReturnStatus)
                    {
                        case ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending:
                        case ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed:
                            if (routerReturn.DeactivationRequestedOnUtc.Date <= DateTime.Today.AddDays(-OrderCreationNoPickupScheduledThresholdDays))
                            {
                                bool isNotStarted = routerReturn.RouterReturnStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnPending;
                                bool isDeadlinePassed = routerReturn.RouterReturnStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnAppointed && routerReturn.PickupScheduledOnUtc.Value.Date <= DateTime.Today.AddDays(-OrderCreationAfterPickupScheduledThresholdDays);

                                if (isNotStarted || isDeadlinePassed)
                                {
                                    result = EnqueueOrderCreation(routerReturn.RouterReturnId, routerReturn.ChangeNumber);
                                }
                            }
                            else if (isInsideSmsNotificationWindow && !routerReturn.IsReminderSend)
                            {
                                result = ProcessNotification(routerReturn);
                            }
                            break;

                        case ReadModel.Enums.FiberServiceWorkOrderStatus.RouterReturnNotCompleted:
                            result = ProcessPayment(routerReturn);
                            break;

                        default:
                            result = ProcessingResult.For(routerReturn.RouterReturnId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_PROCESSINGTYPEUNKNOWN);
                            break;
                    }

                    if (result != null)
                    {
                        results.Add(result);
                    }
                }
                catch (WorkflowOperationException ex)
                {
                    results.Add(ProcessingResult.For(routerReturn.RouterReturnId).SetFailure(ex));
                }
                catch (Exception ex)
                {
                    results.Add(ProcessingResult.For(routerReturn.RouterReturnId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_PROCESSINGUNFINISHED, ex));
                }
            }

            return results;
        }

        private ProcessingResult ProcessNotification(ReadModel.FiberServicePendingRouterReturn routerReturn)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(routerReturn.ServiceId);
            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Sollecito_Restituzione_Router,
                SendEmailToCustomer = false,
                SendSmsToCustomer = true,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"ReturnId_{routerReturn.RouterReturnId}"
            };

            notificationHelper.SendCustomerNotification(service, orderId: null, notification: notificationData);

            deliveryModelInterface.SetFiberServiceReminderProcessed(service.ServiceID, RouterReturnNeededReminderCode, DateTime.UtcNow);

            return ProcessingResult.For(routerReturn.RouterReturnId).SetState(ProcessingResult.State.NotificationSent);
        }

        private ProcessingResult EnqueueOrderCreation(int routerReturnId, int changeNumber)
        {
            MessageBrokerResponse enqueueResult;
            try
            {
                enqueueResult = ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFUpdateFiberRouterReturn", new DTO.UpdateFiberRouterReturnRequest
                {
                    RouterReturnId = routerReturnId,
                    RouterReturnEventType = DTO.Enums.FiberServiceEventType.RouterReturnCreateOrder,
                    ChangeNumber = changeNumber
                });
            }
            catch (WorkflowOperationException ex)
            {
                return ProcessingResult.For(routerReturnId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_ORDERCREATIONNOTENQUEUED.AddPar(ex.GetJson()));
            }
            catch (Exception ex)
            {
                return ProcessingResult.For(routerReturnId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_ORDERCREATIONNOTENQUEUED.AddPar(ex.ToString()));
            }

            if (enqueueResult == null)
            {
                return ProcessingResult.For(routerReturnId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_ORDERCREATIONNOTENQUEUED.AddPar("Enqueue result not available"));
            }
            else if (!enqueueResult.Success)
            {
                return ProcessingResult.For(routerReturnId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_ORDERCREATIONNOTENQUEUED.AddPar(enqueueResult.Error?.GetJson() ?? "Unknown enqueue error"));
            }

            return ProcessingResult.For(routerReturnId).SetState(ProcessingResult.State.OrderCreationEnqueued);
        }

        private ProcessingResult ProcessPayment(ReadModel.FiberServicePendingRouterReturn routerReturn)
        {
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(routerReturn.OrderId.Value);

            if (!orderInfo.IsDelivered)
            {
                var currentDate = DateTime.Today;

                // mark as delivered
                technoCommModelInterface.SetOrderEvaded(routerReturn.OrderId.Value, evasionDate: currentDate, validityBeginDate: currentDate, validityEndDate: currentDate);
            }

            if (!orderInfo.IsPaid)
            {
                return ProcessingResult.For(routerReturn.RouterReturnId).SetState(ProcessingResult.State.OrderUnpaid);
            }

            return SetRouterPurchased(routerReturn);
        }

        private ProcessingResult SetRouterPurchased(ReadModel.FiberServicePendingRouterReturn routerReturn)
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                bool isSetAllowed = deliveryModelInterface.SetFiberServiceRouterReturnChanged(routerReturn.RouterReturnId, routerReturn.ChangeNumber).HasValue;
                if (!isSetAllowed)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_RETURNSPROCESSING_INCONSISTENTDATA);
                }

                deliveryModelInterface.UpdateFiberServiceWorkOrder(routerReturn.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnPurchased, updateDateUtc: DateTime.UtcNow);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return ProcessingResult.For(routerReturn.RouterReturnId).SetState(ProcessingResult.State.OrderPaid);
        }

        public override void Reverse()
        {
        }

        private class ProcessingResult
        {
            public State ProcessingState { get; private set; }
            public List<string> Errors { get; } = new List<string>();
            public int RouterReturnId { get; private set; }
            public bool IsSuccess => Errors.Count == 0;

            private ProcessingResult() { }

            public static ProcessingResult For(int routerReturnId) => new ProcessingResult { RouterReturnId = routerReturnId };

            public ProcessingResult SetState(State state)
            {
                ProcessingState = state;
                return this;
            }

            public ProcessingResult SetFailure(MessageCode code, Exception exception = null) => SetState(State.Failed).AddError(code, exception);
            public ProcessingResult SetFailure(WorkflowOperationException exception) => SetFailure(exception.MessageCode, exception.SystemException);

            public ProcessingResult AddError(MessageCode code, Exception exception = null)
            {
                Errors.Add(ProcessingErrorUtility.GetDescription(code, exception));
                return this;
            }

            public ReadModel.ProcessFiberRouterReturnsProcessingResult ToWorkflowResult()
            {
                string details = ProcessingState.ToString().ToUpper();

                if (Errors.Count > 0)
                {
                    details = $"{details} with ERROR: {string.Join(" ", Errors)}";
                }

                return new ReadModel.ProcessFiberRouterReturnsProcessingResult
                {
                    RouterReturnId = RouterReturnId,
                    Details = details
                };
            }

            public enum State
            {
                Unknown,
                NotificationSent,
                OrderCreationEnqueued,
                OrderPaid,
                OrderUnpaid,
                Failed
            }
        }
    }
}