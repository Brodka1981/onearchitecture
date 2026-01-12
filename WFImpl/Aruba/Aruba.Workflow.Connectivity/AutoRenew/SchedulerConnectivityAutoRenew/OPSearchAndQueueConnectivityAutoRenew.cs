using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Threading;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSearchAndQueueConnectivityAutoRenew : OperationBase<DTO.SchedulerConnectivityAutoRenewParameter, ReadModel.SchedulerConnectivityAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerConnectivityAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPSearchAndQueueConnectivityAutoRenew(DTO.SchedulerConnectivityAutoRenewParameter parameter) : base(parameter) { }

        private static readonly bool IsAsyncJobEnqueueEnabled = ConfigurationManager.AppSettings.Get("Fiber.AutoRenew.EnableAsyncJobEnqueue").ToBool(false);
        private static readonly int? AsyncJobEnqueueBatchSize = ConfigurationManager.AppSettings.Get("Fiber.AutoRenew.AsyncJobEnqueueBatchSize").ToIntNull();
        private static readonly int? AsyncJobEnqueueBatchDelayMs = ConfigurationManager.AppSettings.Get("Fiber.AutoRenew.AsyncJobEnqueueBatchDelayMs").ToIntNull();

        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        public override void Run()
        {
            Result = new ReadModel.SchedulerConnectivityAutoRenewResult()
            {
                Details = new List<ReadModel.SchedulerConnectivityAutoRenewResultDetail>()
            };

            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            InitializeCatalogData(); // make async renew jobs execute faster by intializing and pre-caching catalog data (if catalog cache is empty - for example right after deployment)

            DateTime batchExpirationDate = GetBatchExpirationDate();

            List<ReadModel.FiberServiceRenewJob> renewJobs = deliveryReadModelInterface.GetFiberServiceRenewJobs(ParentWorkflow.Message?.MessageId, batchExpirationDate.ToUniversalTime());
            Result.ToProcess = renewJobs.Count;

            var renewJobsToEnqueue = new List<DTO.MakeConnectivityAutoRenewParameter>();
            var eInvoicingToRetry = new List<DTO.MakeConnectivityAutoRenewParameter>();
            foreach (ReadModel.FiberServiceRenewJob renewJob in renewJobs)
            {
                if (renewJob.EInvoicingOrderQueueItemId.HasValue)
                {
                    eInvoicingToRetry.Add(new DTO.MakeConnectivityAutoRenewParameter
                    {
                        ServiceId = renewJob.ServiceId,
                        OrderIdRenew = renewJob.PendingRenewOrderId,
                        RenewJobId = renewJob.RenewJobId,
                        EInvoicingOrderQueueItemId = renewJob.EInvoicingOrderQueueItemId
                    });

                    continue;
                }

                bool isProlongationOnly = renewJob.OrderCustomerType == FiberServiceOrderCustomerType.PianetaFibra;

                try
                {
                    ReadModel.FiberOrderInfo orderInfo = null;
                    if (renewJob.PendingRenewOrderId.HasValue)
                    {
                        orderInfo = technoServReadModelInterface.GetFiberOrderInfo(renewJob.PendingRenewOrderId.Value);
                    }

                    if (orderInfo != null && (orderInfo.IsCanceled || orderInfo.IsPaid || orderInfo.IsSddPaymentInProgress))
                    {
                        // order is waiting for provisioning or for SDD payment to complete
                        SetProcessingIdle(renewJob, orderInfo.IsSddPaymentInProgress ? "IDLE_WAITING_FOR_PAYMENT" : "IDLE_WAITING_FOR_PROVISIONING");
                        continue;
                    }

                    ReadModel.FiberAutoRenewInfo fiberAutorenewInfo = null;
                    if (!isProlongationOnly)
                    {
                        fiberAutorenewInfo = technoServReadModelInterface.GetFiberInfoAutoRenew(renewJob.ServiceId);
                    }

                    bool isAutoPaymentEnabled = fiberAutorenewInfo != null && fiberAutorenewInfo.Enabled && !fiberAutorenewInfo.Blocked;
                    bool canAutoPay = isAutoPaymentEnabled && orderInfo?.IsPaymentSet != true && (fiberAutorenewInfo.DeviceType != DeviceType.Sdd || orderInfo?.IsAnySddPaymentIssued != true); // for SDD payments we want to enqueue payment only once

                    if (!renewJob.PendingRenewOrderId.HasValue || canAutoPay || isProlongationOnly)
                    {
                        renewJobsToEnqueue.Add(new DTO.MakeConnectivityAutoRenewParameter
                        {
                            ServiceId = renewJob.ServiceId,
                            OrderIdRenew = renewJob.PendingRenewOrderId,
                            NextRenewDate = renewJob.ExpireDate.AddMonths(renewJob.FrequencyDuration),
                            AutoPayOrder = canAutoPay,
                            RenewJobId = renewJob.RenewJobId,
                            AutoPayRetryUntilDate = batchExpirationDate,
                            IsProlongationOnly = isProlongationOnly
                        });
                    }
                    else
                    {
                        SetProcessingIdle(renewJob, "IDLE_WAITING_FOR_PAYMENT");
                    }
                }
                catch (WorkflowOperationException ex)
                {
                    SetProcessingFailure(renewJob.RenewJobId, ex.GetJson());
                }
                catch (Exception ex)
                {
                    SetProcessingFailure(renewJob.RenewJobId, ex.ToString());
                }
            }

            renewJobsToEnqueue.AddRange(eInvoicingToRetry); // eInvoicing retries are lower priority than the renewals, so they should be enqueued last

            bool isEnqueueDelayEnabled = IsAsyncJobEnqueueEnabled && AsyncJobEnqueueBatchSize > 0 && AsyncJobEnqueueBatchDelayMs > 0;
            int? nextEnqueueDelayThreshold = AsyncJobEnqueueBatchSize;
            foreach (DTO.MakeConnectivityAutoRenewParameter renewJob in renewJobsToEnqueue)
            {
                if (isEnqueueDelayEnabled && Result.Enqueued == nextEnqueueDelayThreshold)
                {
                    nextEnqueueDelayThreshold = nextEnqueueDelayThreshold + AsyncJobEnqueueBatchSize;
                    Thread.Sleep(AsyncJobEnqueueBatchDelayMs.Value);
                }

                MessageBrokerResponse enqueueResult = null;
                try
                {
                    enqueueResult = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFMakeConnectivityAutoRenew", renewJob, IsAsyncJobEnqueueEnabled);
                }
                catch (WorkflowOperationException ex)
                {
                    SetProcessingFailure(renewJob.RenewJobId, ex.GetJson());
                    continue;
                }
                catch (Exception ex)
                {
                    SetProcessingFailure(renewJob.RenewJobId, ex.ToString());
                    continue;
                }

                if (enqueueResult == null)
                {
                    SetProcessingFailure(renewJob.RenewJobId, "Enqueue result not available");
                }
                else if (IsAsyncJobEnqueueEnabled && !enqueueResult.Success || !IsAsyncJobEnqueueEnabled && string.IsNullOrWhiteSpace(enqueueResult.ResultValue))
                {
                    SetProcessingFailure(renewJob.RenewJobId, enqueueResult);
                }
                else
                {
                    SetProcessingEnqueued(renewJob.RenewJobId, enqueueResult);
                }
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_RENEWPROCESSINGINCOMPLETE);
            }
        }

        private void SetProcessingEnqueued(int renewJobId, MessageBrokerResponse enqueueResult)
        {
            Result.Enqueued++;

            try
            {
                deliveryModelInterface.SetFiberServiceRenewJobBatchResult(
                    jobId: renewJobId,
                    jobEnqueuedMessageId: enqueueResult.MessageId
                );
            }
            catch
            {
                // this update is just for information purposes, so do nothing in this case
            }
        }

        private void SetProcessingFailure(int renewJobId, MessageBrokerResponse enqueueResult) => SetProcessingFailure(renewJobId, enqueueResult?.Error?.GetJson() ?? "Unknown enqueue error", enqueueResult?.MessageId);

        private void SetProcessingFailure(int renewJobId, string details, int? enqueuedMessageId = null)
        {
            Result.Failed++;

            Result.Details.Add(new ReadModel.SchedulerConnectivityAutoRenewResultDetail
            {
                JobId = renewJobId,
                State = "FAILED",
                Details = details
            });

            try
            {
                deliveryModelInterface.SetFiberServiceRenewJobBatchResult(
                    jobId: renewJobId,
                    processingDetails: details,
                    jobEnqueuedMessageId: enqueuedMessageId
                );
            }
            catch
            {
                // this update is just for information purposes, so do nothing in this case
            }
        }

        private void SetProcessingIdle(ReadModel.FiberServiceRenewJob renewJob, string reason)
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceRenewJobOrderId(renewJob.RenewJobId, renewJob.PendingRenewOrderId);
                deliveryModelInterface.SetFiberServiceRenewJobType(renewJob.RenewJobId, reason);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            Result.Idle++;
        }

        private static DateTime GetBatchExpirationDate()
        {
            TimeSpan period;

            if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.AutoRenew.MaxAllowedBatchExecutionTime.FromMidnight"), CultureInfo.InvariantCulture, out period))
            {
                return DateTime.Today.Add(period);
            }

            if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.AutoRenew.MaxAllowedBatchExecutionTime.FromExecutionStart"), CultureInfo.InvariantCulture, out period))
            {
                return DateTime.Now.Add(period);
            }

            return DateTime.Now.AddHours(12);
        }

        private void InitializeCatalogData()
        {
            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var catalogResolver = new CatalogResolver(commReadModelInterface);

                catalogResolver.GetCatalog();
            }
            catch
            {
                // it's just a pre-caching so it's not a big deal if it fails
            }
        }

        public override void Reverse()
        {
        }
    }
}
