using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberXboxGamePassVouchers : OperationBase<DTO.ProcessFiberXboxGamePassVouchersParameter, ReadModel.ProcessFiberXboxGamePassVouchersResult, NullWorkflowOperationValidator<DTO.ProcessFiberXboxGamePassVouchersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberXboxGamePassVouchers(DTO.ProcessFiberXboxGamePassVouchersParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new ReadModel.ProcessFiberXboxGamePassVouchersResult
            {
                Details = new List<ReadModel.ProcessFiberXboxGamePassVouchersProcessingResult>()
            };

            var processingResults = new List<ProcessingResult>();
            try
            {
                if (Parameter.ProcessRetries)
                {
                    List<ProcessingResult> results = ProcessRetries();
                    processingResults.AddRange(results);
                }

                if (Parameter.ProcessOrders)
                {
                    List<ProcessingResult> results = ProcessOrders();
                    processingResults.AddRange(results);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_PROCESSINGUNFINISHED, ex);
            }
            finally
            {
                Result.Details = processingResults.OrderBy(result => result.IsSuccess).Select(result => result.ToWorkflowResult()).ToList();
                Result.Enqueued = processingResults.Count(result => result.ProcessingState == ProcessingResult.State.Enqueued);
                Result.Unpaid = processingResults.Count(result => result.ProcessingState == ProcessingResult.State.Unpaid);
                Result.Errors = processingResults.Count(result => !result.IsSuccess);
            }

            if (processingResults.Any(result => !result.IsSuccess))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_PROCESSINGINCOMPLETE);
            }
        }

        private List<ProcessingResult> ProcessOrders()
        {
            List<ReadModel.FiberXboxGamePassVoucherToProcess> toProcess = deliveryReadModelInterface.GetFiberXboxGamePassVouchersToProcess().OrderByDescending(p => p.VoucherId).ToList();

            var results = new List<ProcessingResult>();
            foreach (ReadModel.FiberXboxGamePassVoucherToProcess voucher in toProcess)
            {
                try
                {
                    ProcessingResult result;
                    switch (voucher.VoucherStatus)
                    {
                        case ReadModel.Enums.FiberXboxGamePassVoucherStatus.WaitingForPayment:
                            result = ProcessPayment(voucher.VoucherId, voucher.OrderId);
                            break;

                        case ReadModel.Enums.FiberXboxGamePassVoucherStatus.WaitingForParentService:
                        case ReadModel.Enums.FiberXboxGamePassVoucherStatus.Generating:
                            result = StartProcessing(voucher.VoucherId);
                            break;

                        default:
                            result = ProcessingResult.For(voucher.VoucherId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_PROCESSINGTYPEUNKNOWN);
                            break;
                    }

                    results.Add(result);
                }
                catch (WorkflowOperationException ex)
                {
                    results.Add(ProcessingResult.For(voucher.VoucherId).SetFailure(ex));
                }
                catch (Exception ex)
                {
                    results.Add(ProcessingResult.For(voucher.VoucherId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_PROCESSINGUNFINISHED, ex));
                }
            }

            return results;
        }

        private List<ProcessingResult> ProcessRetries()
        {
            List<ReadModel.FiberXboxGamePassVoucherProcessingPendingJob> toRetry = deliveryReadModelInterface.GetFiberXboxGamePassVoucherProcessingPendingJobs().OrderByDescending(p => p.VoucherId).ToList();

            var results = new List<ProcessingResult>();
            foreach (ReadModel.FiberXboxGamePassVoucherProcessingPendingJob job in toRetry)
            {
                try
                {
                    ProcessingResult result = RetryProcessing(job.VoucherId, job.ProcessingJobId);
                    results.Add(result);
                }
                catch (WorkflowOperationException ex)
                {
                    results.Add(ProcessingResult.For(job.VoucherId).SetFailure(ex));
                }
                catch (Exception ex)
                {
                    results.Add(ProcessingResult.For(job.VoucherId).SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_PROCESSINGUNFINISHED, ex));
                }
            }

            return results;
        }

        private ProcessingResult ProcessPayment(int voucherId, int orderId)
        {
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(orderId);
            if (!orderInfo.IsPaid && !orderInfo.IsSddPaymentInProgress && !orderInfo.IsCanceled)
            {
                return ProcessingResult.For(voucherId).SetUnpaid();
            }

            return StartProcessing(voucherId, isAborted: orderInfo.IsCanceled);
        }

        private ProcessingResult StartProcessing(int voucherId, bool isAborted = false)
        {
            DateTime processingOnUtc = DateTime.UtcNow;

            deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingReady(voucherId, processingOnUtc, DTO.Enums.FiberXboxGamePassVoucherStatus.Generating);

            int processingJobId = deliveryModelInterface.AddFiberXboxGamePassVoucherProcessingJob(voucherId, processingOnUtc);

            JobEnqueueResult enqueueResult = EnqueueProcessingJob(voucherId, processingJobId, isRetry: false, isAborted: isAborted);

            try
            {
                deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingJobEnqueueResult(processingJobId, enqueueResult.MessageId, enqueueResult.ErrorDetails);
            }
            catch (Exception ex)
            {
                return ProcessingResult.For(voucherId).FromJobEnqueueResult(enqueueResult).AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_ENQUEUERESULTNOTSAVED, ex);
            }

            return ProcessingResult.For(voucherId).FromJobEnqueueResult(enqueueResult);
        }

        private ProcessingResult RetryProcessing(int voucherId, int processingJobId)
        {
            JobEnqueueResult enqueueResult = EnqueueProcessingJob(voucherId, processingJobId, isRetry: true);

            try
            {
                deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingJobEnqueueResult(processingJobId, enqueueResult.MessageId, enqueueResult.ErrorDetails);
            }
            catch (Exception ex)
            {
                return ProcessingResult.For(voucherId).FromJobEnqueueResult(enqueueResult).AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_ENQUEUERESULTNOTSAVED, ex);
            }

            return ProcessingResult.For(voucherId).FromJobEnqueueResult(enqueueResult);
        }

        private JobEnqueueResult EnqueueProcessingJob(int voucherId, int processingJobId, bool isRetry = false, bool isAborted = false)
        {
            MessageBrokerResponse enqueueResult;
            try
            {
                enqueueResult = ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFProvisionFiberXboxGamePassVoucher", new DTO.ProvisionFiberXboxGamePassVoucherRequest
                {
                    VoucherId = voucherId,
                    ProcessingJobId = processingJobId,
                    Mode = isRetry ? DTO.ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode.Retry : DTO.ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode.Initial,
                    IsAborted = isAborted
                });
            }
            catch (WorkflowOperationException ex)
            {
                return JobEnqueueResult.Failure(processingJobId, ex.GetJson());
            }
            catch (Exception ex)
            {
                return JobEnqueueResult.Failure(processingJobId, ex.ToString());
            }

            if (enqueueResult == null)
            {
                return JobEnqueueResult.Failure(processingJobId, "Enqueue result not available");
            }
            else if (!enqueueResult.Success)
            {
                return JobEnqueueResult.Failure(processingJobId, enqueueResult.Error?.GetJson() ?? "Unknown enqueue error");
            }

            return JobEnqueueResult.Success(processingJobId, enqueueResult.MessageId);
        }

        public override void Reverse()
        {
        }

        private class ProcessingResult
        {
            public State ProcessingState { get; private set; }
            public int? ProcessingJobId { get; private set; }
            public List<string> Errors { get; } = new List<string>();
            public int VoucherId { get; private set; }
            public bool IsSuccess => Errors.Count == 0;

            private ProcessingResult() { }

            public static ProcessingResult For(int voucherId) => new ProcessingResult { VoucherId = voucherId };

            public ProcessingResult SetFailure(MessageCode code, Exception exception = null) => SetState(State.Failed).AddError(code, exception);
            public ProcessingResult SetFailure(WorkflowOperationException exception) => SetFailure(exception.MessageCode, exception.SystemException);
            public ProcessingResult SetUnpaid() => SetState(State.Unpaid);

            public ProcessingResult FromJobEnqueueResult(JobEnqueueResult result)
            {
                if (result.IsSuccess)
                {
                    ProcessingState = State.Enqueued;
                    ProcessingJobId = result.ProcessingJobId;
                }
                else
                {
                    SetFailure(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBNOTENQUEUED.AddPar(result.ErrorDetails));
                }

                return this;
            }

            public ProcessingResult AddError(MessageCode code, Exception exception = null)
            {
                Errors.Add(ProcessingErrorUtility.GetDescription(code, exception));
                return this;
            }

            public ReadModel.ProcessFiberXboxGamePassVouchersProcessingResult ToWorkflowResult()
            {
                string details = ProcessingState.ToString().ToUpper();

                if (ProcessingJobId.HasValue)
                {
                    details = $"{details} JobId:{ProcessingJobId}";
                }

                if (Errors.Count > 0)
                {
                    details = $"{details} with ERROR: {string.Join(" ", Errors)}";
                }

                return new ReadModel.ProcessFiberXboxGamePassVouchersProcessingResult
                {
                    VoucherId = VoucherId,
                    Details = details
                };
            }

            private ProcessingResult SetState(State state)
            {
                ProcessingState = state;
                return this;
            }

            public enum State
            {
                Unknown,
                Failed,
                Unpaid,
                Enqueued
            }
        }

        private class JobEnqueueResult
        {
            public bool IsSuccess { get; private set; }
            public int? MessageId { get; private set; }
            public int ProcessingJobId { get; private set; }
            public string ErrorDetails { get; private set; }

            private JobEnqueueResult() { }

            public static JobEnqueueResult Success(int processingJobId, int? messageId) => new JobEnqueueResult { IsSuccess = true, ProcessingJobId = processingJobId, MessageId = messageId };
            public static JobEnqueueResult Failure(int processingJobId, string errorDetails) => new JobEnqueueResult { IsSuccess = false, ProcessingJobId = processingJobId, ErrorDetails = errorDetails };
        }
    }
}