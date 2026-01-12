using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Epay = Aruba.Interfaces.Connectivity.Epay;
using ProvisioningMode = Aruba.Business.DTO.ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode;

namespace Aruba.Workflow.Connectivity
{
    public class OPProvisionFiberXboxGamePassVoucher : OperationBase<DTO.ProvisionFiberXboxGamePassVoucherRequest, ReadModel.ProvisionFiberXboxGamePassVoucherResult, NullWorkflowOperationValidator<DTO.ProvisionFiberXboxGamePassVoucherRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProvisionFiberXboxGamePassVoucher(DTO.ProvisionFiberXboxGamePassVoucherRequest parameter) : base(parameter) { }

        private static readonly string EpayEanCode = ConfigurationManager.AppSettings.Get("Fiber.XboxGamePass.Epay.EanCode");
        private static readonly int? EpayCurrencyCode = ConfigurationManager.AppSettings.Get("Fiber.XboxGamePass.Epay.CurrencyCode").ToIntNull();
        private static readonly int? EpayAmount = ConfigurationManager.AppSettings.Get("Fiber.XboxGamePass.Epay.Amount").ToIntNull();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private readonly Epay.ApiClient epayClient = new Epay.ApiClient();
        private readonly ProcessingLog errorLog = new ProcessingLog();
        private readonly ProcessingLog apiCommunicationLog = new ProcessingLog();

        private DateTime processingStartedOnUtc = DateTime.UtcNow;
        private bool isJobProcessable;
        private bool isProcessingAllowed = true;
        private ProcessingState processingState;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            Result = new ReadModel.ProvisionFiberXboxGamePassVoucherResult();

            try
            {
                SetInitialProcessingState();

                if (processingState.IsProcessing)
                {
                    switch (processingState.ProcessingStatus)
                    {
                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ToGenerate:
                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Generating:
                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.GenerationFailed:
                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversed:
                            Generate();
                            break;

                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ToReverse:
                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversing:
                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ReversalFailed:
                            ReverseGeneration();
                            break;

                        case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Generated:
                            FinalizeGeneration();
                            break;
                    }
                }
                else if (Parameter.Mode == ProvisioningMode.Revoke)
                {
                    Revoke();
                }

                processingState.IsJobCompleted = true;
            }
            catch (WorkflowOperationException ex)
            {
                errorLog.AddError(ex);
                throw;
            }
            catch (Exception ex)
            {
                errorLog.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBINCOMPLETE, ex);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBINCOMPLETE, ex);
            }
            finally
            {
                TryUpdateJobState(isFinished: true);

                processingState?.ToWorkflowResult(Result);

                if (errorLog.IsChanged)
                {
                    Result.ErrorLog = errorLog.Entries;
                }

                if (apiCommunicationLog.IsChanged)
                {
                    Result.ApiCommLog = apiCommunicationLog.Entries;
                }
            }

            if (processingState.IsProvisioningProblem)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_EPAYPROVISIONINGINCOMPLETE);
            }

            if (errorLog.Entries.Count > 0 && !Parameter.IsAborted)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBCOMPLETIONNOTCLEAN);
            }
        }

        private void SetInitialProcessingState()
        {
            isJobProcessable = deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingJobStarted(Parameter.ProcessingJobId, Parameter.VoucherId, ParentWorkflow.Message?.MessageId, processingStartedOnUtc);
            if (!isJobProcessable)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBSTALE);
            }

            if (Parameter.Mode == ProvisioningMode.Initial && Parameter.IsAborted)
            {
                isProcessingAllowed = deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingAborted(Parameter.VoucherId, processingStartedOnUtc, Parameter.ProcessingJobId, DTO.Enums.FiberXboxGamePassVoucherProcessingStatus.Aborted, DTO.Enums.FiberXboxGamePassVoucherStatus.Revoked);
                if (!isProcessingAllowed)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBSTALE);
                }

                processingState = ProcessingState.InitiallyAborted();
                return;
            }

            switch (Parameter.Mode)
            {
                case ProvisioningMode.Initial:
                    isProcessingAllowed = deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingStarted(Parameter.VoucherId, processingStartedOnUtc, Parameter.ProcessingJobId, DTO.Enums.FiberXboxGamePassVoucherProcessingStatus.ToGenerate, DTO.Enums.FiberXboxGamePassVoucherStatus.Generating, processingLockedUntilUtc: ProcessingState.ProcessingWindowEndsOnUtc);
                    break;

                case ProvisioningMode.Revoke:
                    deliveryModelInterface.SetFiberXboxGamePassVoucherManualProcessing(Parameter.VoucherId, Parameter.ProcessingJobId);
                    break;
            }

            if (!isProcessingAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBSTALE);
            }

            ReadModel.FiberXboxGamePassVoucherProcessingState processingData = deliveryReadModelInterface.GetFiberXboxGamePassVoucherProcessingState(Parameter.VoucherId);

            isProcessingAllowed = processingData?.ProcessingJobId == Parameter.ProcessingJobId;

            if (isProcessingAllowed)
            {
                switch (Parameter.Mode)
                {
                    case ProvisioningMode.Revoke:
                        isProcessingAllowed = processingData.IsProcessed && !processingData.IsProcessing;
                        break;

                    default:
                        isProcessingAllowed = !processingData.IsProcessed && processingData.IsProcessing;
                        break;
                }
            }

            if (!isProcessingAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBSTALE);
            }

            processingState = new ProcessingState
            {
                VoucherStatus = processingData.VoucherStatus,
                ProcessingStatus = processingData.ProcessingStatus,
                InitialProcessingStatus = processingData.ProcessingStatus,
                GenerationTransactionId = processingData.GenerationTransactionId,
                ReversalTransactionId = processingData.ReversalTransactionId,
                IsProcessed = processingData.IsProcessed,
                IsProcessing = processingData.IsProcessing,
                ServiceId = processingData.ServiceId,
                OrderId = processingData.OrderId,
                SerialNumber = processingData.SerialNumber,
                PinCode = processingData.PinCode,
                GeneratedOnUtc = processingData.GeneratedOnUtc,
                RevokedOnUtc = processingData.RevokedOnUtc,
                IsAborted = processingData.IsAborted,
                ProcessingAttempt = processingData.ProcessingAttempt,
                GenerationAttempt = processingData.GenerationAttempt,
                ReversalAttempt = processingData.ReversalAttempt,
                ProcessingLockedUntilUtc = processingData.ProcessingLockedUntilUtc,
                ContextualGenerationTransactionId = processingData.GenerationTransactionId,
                ContextualReversalTransactionId = processingData.ReversalTransactionId,
                ContextualReversalAttempt = processingData.ReversalAttempt
            };

            if (Parameter.Mode != ProvisioningMode.Revoke)
            {
                processingState.ProcessingAttempt++;
            }
        }

        private void Generate()
        {
            string newTransactionId = null;
            if (string.IsNullOrWhiteSpace(processingState.GenerationTransactionId))
            {
                if (processingState.IsAborted)
                {
                    processingState.SetAborted();
                    UpdateProcessingState();
                    return;
                }

                newTransactionId = GenerateNewTransactionId();
            }

            processingState.SetGenerating(newTransactionId);
            UpdateProcessingState();

            Epay.ApiResult<Epay.SaleResponse> generationResult = null;
            Exception generationError = null;
            try
            {
                generationResult = epayClient.Sale(new Epay.SaleRequest
                {
                    TxId = processingState.GenerationTransactionId,
                    Card = new Epay.ApiRequest.CardIdentity
                    {
                        Ean = EpayEanCode
                    },
                    Currency = EpayCurrencyCode,
                    Amount = EpayAmount
                });

                generationResult.EnsureSuccess();
            }
            catch (WorkflowOperationException ex)
            {
                generationError = ex;
                errorLog.AddError(ex);
            }
            catch (Exception ex)
            {
                generationError = ex;
                errorLog.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_EPAYPROVISIONINGFAILURE, ex);
            }

            if (generationResult != null)
            {
                apiCommunicationLog.AddEntry(generationResult.RequestPayload);
                apiCommunicationLog.AddEntry(generationResult.ResponsePayload);
            }

            processingState.UpdateFromGenerationResult(generationResult, generationError);
            UpdateProcessingState();

            switch (processingState.ProcessingStatus)
            {
                case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Generated:
                    FinalizeGeneration();
                    break;

                case ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ToReverse:
                    ReverseGeneration(generationResult);
                    break;
            }
        }

        private void FinalizeGeneration()
        {
            if (processingState.IsAborted)
            {
                ReverseGeneration();
                return;
            }

            MarkOrderAsDelivered();

            processingState.SetCompleted();
            UpdateProcessingState();

            TrySendCustomerNotification();
        }

        private void ReverseGeneration(Epay.ApiResult<Epay.SaleResponse> generationResult = null)
        {
            string newTransactionId = null;
            if (string.IsNullOrWhiteSpace(processingState.ReversalTransactionId))
            {
                newTransactionId = GenerateNewTransactionId();
            }

            processingState.SetReversing(newTransactionId);
            UpdateProcessingState();

            Epay.ApiResult<Epay.ApiResponse> reversalResult = null;
            try
            {
                reversalResult = epayClient.Cancel(new Epay.CancelationRequest
                {
                    Mode = Epay.CancelationRequest.CancelMode.Automatic,
                    TxId = processingState.ReversalTransactionId,
                    TxRef = processingState.GenerationTransactionId,
                    Card = new Epay.ApiRequest.CardIdentity
                    {
                        Ean = EpayEanCode
                    }
                });
            }
            catch (WorkflowOperationException ex)
            {
                errorLog.AddError(ex);
            }
            catch (Exception ex)
            {
                errorLog.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_EPAYPROVISIONINGFAILURE, ex);
            }

            if (reversalResult != null)
            {
                apiCommunicationLog.AddEntry(reversalResult.RequestPayload);
                apiCommunicationLog.AddEntry(reversalResult.ResponsePayload);
            }

            processingState.UpdateFromReversalResult(reversalResult, generationResult);

            if (processingState.IsProvisioningProblem && reversalResult != null)
            {
                try
                {
                    reversalResult.EnsureSuccess();
                }
                catch (WorkflowOperationException ex)
                {
                    errorLog.AddError(ex);
                }
            }

            UpdateProcessingState();
        }

        private void Revoke()
        {
            processingState.SetRevoking(transactionId: GenerateNewTransactionId());
            TryUpdateJobState();

            Epay.ApiResult<Epay.ApiResponse> revocationResult;
            try
            {
                revocationResult = epayClient.Cancel(new Epay.CancelationRequest
                {
                    Mode = Epay.CancelationRequest.CancelMode.Manual,
                    TxId = processingState.ReversalTransactionId,
                    TxRef = processingState.GenerationTransactionId,
                    Card = new Epay.ApiRequest.CardIdentity
                    {
                        Ean = EpayEanCode
                    }
                });
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_EPAYPROVISIONINGFAILURE, ex);
            }

            apiCommunicationLog.AddEntry(revocationResult.RequestPayload);
            apiCommunicationLog.AddEntry(revocationResult.ResponsePayload);

            processingState.UpdateFromRevocationResult(revocationResult);

            if (processingState.IsProvisioningProblem)
            {
                if (revocationResult.ResultCode == Epay.ApiResultCode.CardUsed)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_REVOKE_ALREADYUSED);
                }

                revocationResult.EnsureSuccess();
            }

            UpdateProcessingState();
        }

        private void UpdateProcessingState()
        {
            try
            {
                isProcessingAllowed = deliveryModelInterface.UpdateFiberXboxGamePassVoucherProcessingState(Parameter.VoucherId, Parameter.ProcessingJobId, new DTO.FiberXboxGamePassVoucherProcessingState
                {
                    VoucherStatus = (DTO.Enums.FiberXboxGamePassVoucherStatus)processingState.VoucherStatus,
                    ProcessingStatus = (DTO.Enums.FiberXboxGamePassVoucherProcessingStatus?)processingState.ProcessingStatus,
                    IsProcessing = processingState.IsProcessing,
                    IsProcessed = processingState.IsProcessed,
                    IsAborted = processingState.IsAbortStateChanged ? (bool?)processingState.IsAborted : null,
                    ProcessingLockedUntilUtc = processingState.ProcessingLockedUntilUtc,
                    GenerationTransactionId = processingState.GenerationTransactionId,
                    ReversalTransactionId = processingState.ReversalTransactionId,
                    ProcessingAttempt = processingState.ProcessingAttempt,
                    GenerationAttempt = processingState.GenerationAttempt,
                    ReversalAttempt = processingState.ReversalAttempt,
                    GeneratedOnUtc = processingState.GeneratedOnUtc,
                    RevokedOnUtc = processingState.RevokedOnUtc,
                    PinCode = processingState.PinCode,
                    SerialNumber = processingState.SerialNumber
                });
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_PROCESSINGSTATENOTUPDATED, ex);
            }

            if (!isProcessingAllowed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBSTALE);
            }

            TryUpdateJobState();
        }

        private void TryUpdateJobState(bool isFinished = false)
        {
            if (!isJobProcessable) return;

            var updatedOnUtc = DateTime.UtcNow;

            try
            {
                deliveryModelInterface.UpdateFiberXboxGamePassVoucherProcessingJobState(Parameter.ProcessingJobId, new DTO.FiberXboxGamePassVoucherProcessingJobState
                {
                    ProcessingMessageId = ParentWorkflow.Message?.MessageId,
                    IsCompleted = processingState?.IsJobCompleted ?? false,
                    IsStale = !isProcessingAllowed,
                    StartedOnUtc = processingStartedOnUtc,
                    UpdatedOnUtc = updatedOnUtc,
                    FinishedOnUtc = isFinished ? (DateTime?)updatedOnUtc : null,
                    ProcessingAttempt = processingState?.ProcessingAttempt,
                    InitialProcessingStatus = (DTO.Enums.FiberXboxGamePassVoucherProcessingStatus?)processingState?.InitialProcessingStatus,
                    ResultProcessingStatus = (DTO.Enums.FiberXboxGamePassVoucherProcessingStatus?)processingState?.ProcessingStatus,
                    GenerationAttempt = processingState?.GenerationAttempt,
                    GenerationTransactionId = processingState?.ContextualGenerationTransactionId,
                    ReversalAttempt = processingState?.ContextualReversalAttempt,
                    ReversalTransactionId = processingState?.ContextualReversalTransactionId,
                    ApiCommLog = apiCommunicationLog.Summary,
                    ErrorLog = errorLog.Summary
                });

                apiCommunicationLog.IsChanged = false;
                errorLog.IsChanged = false;
            }
            catch (Exception ex)
            {
                errorLog.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_JOBSTATENOTUPDATED, ex);
            }
        }

        private string GenerateNewTransactionId()
        {
            int transactionIdMaxLength = 40;

            string baseId = $"F{Parameter.ProcessingJobId}X"; // F=Fiber and X=Xbox used to lower a chance of collision if some other business line would use the same EPAY Terminal ID for their provisioning (but they shouldn't do that!); ProcessingJobId is used as a primary measure of ensuring uniqueness of the transaction ID (in case if someone would drop unique index on the DB)
            string nonce = ""; // used as a secondary measure of ensuring uniqueness of the transaction ID

            int nonceMaxLength = Math.Max(transactionIdMaxLength - baseId.Length, 0);
            if (nonceMaxLength > 0)
            {
                string fullNonce = Guid.NewGuid().ToString("N").ToUpper();

                int nonceTrimLength = Math.Max(fullNonce.Length - nonceMaxLength, 0);
                nonce = nonceTrimLength > 0
                    ? fullNonce.Substring(nonceTrimLength) // trimming GUID from the beginning gives better results (in term of maintaining randomness) than trimming it from the end
                    : fullNonce;
            }

            string transactionId = baseId + nonce;
            if (transactionId.Length > transactionIdMaxLength)
            {
                transactionId = transactionId.Substring(0, transactionIdMaxLength);
            }

            try
            {
                deliveryModelInterface.AddFiberXboxGamePassVoucherUsedEpayTransactionId(transactionId);
            }
            catch (Exception ex) when ((ex.InnerException as System.Data.SqlClient.SqlException)?.Number == 2601)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_TRANSACTIONIDNOTUNIQUE.AddPar(transactionId), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_TRANSACTIONIDNOTGENERATED, ex);
            }

            return transactionId;
        }

        private void MarkOrderAsDelivered()
        {
            try
            {
                var servReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                ReadModel.FiberOrderInfo order = servReadModelInterface.GetFiberOrderInfo(processingState.OrderId);

                if (!order.IsDelivered) // to not mess with SAP in case of retry
                {
                    var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                    technoCommModelInterface.SetOrderEvaded(processingState.OrderId, evasionDate: DateTime.Today, validityBeginDate: DateTime.Today, validityEndDate: DateTime.Today);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_PROVISIONING_ORDERSTATENOTUPDATED, ex);
            }
        }

        private void TrySendCustomerNotification()
        {
            string enqueueErrorDetails = null;
            try
            {
                MessageBrokerResponse enqueueResult = ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberXboxGamePassVoucherEventToCustomer", new DTO.FiberXboxGamePassVoucherEventCustomerNotification
                {
                    VoucherId = Parameter.VoucherId,
                    OrderId = processingState.OrderId,
                    ServiceId = processingState.ServiceId,
                    VoucherStatus = DTO.Enums.FiberXboxGamePassVoucherStatus.Generated
                });

                if (enqueueResult == null)
                {
                    enqueueErrorDetails = "enqueue result not available";
                }
                else if (!enqueueResult.Success)
                {
                    enqueueErrorDetails = enqueueResult.Error?.GetJson() ?? "unknown enqueue error";
                }
            }
            catch (WorkflowOperationException ex)
            {
                enqueueErrorDetails = ex.GetJson();
            }
            catch (Exception ex)
            {
                enqueueErrorDetails = ex.ToString();
            }

            if (!string.IsNullOrWhiteSpace(enqueueErrorDetails))
            {
                errorLog.AddEntry($"Customer notification not enqueued: {enqueueErrorDetails}");
            }
        }

        public override void Reverse()
        {
        }
    }

    class ProcessingState
    {
        private static readonly int MaxGenerationAttempts = ConfigurationManager.AppSettings.Get("Fiber.XboxGamePass.MaxGenerationAttempts").ToInt(20);
        private static readonly int MaxReversalAttempts = ConfigurationManager.AppSettings.Get("Fiber.XboxGamePass.MaxReversalAttempts").ToInt(100);

        public ReadModel.Enums.FiberXboxGamePassVoucherStatus VoucherStatus { get; set; }
        public ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus? ProcessingStatus { get; set; }
        public ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus? InitialProcessingStatus { get; set; }
        public string GenerationTransactionId { get; set; }
        public string ReversalTransactionId { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsProcessing { get; set; }
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public string SerialNumber { get; set; }
        public string PinCode { get; set; }
        public DateTime? GeneratedOnUtc { get; set; }
        public DateTime? RevokedOnUtc { get; set; }
        public bool IsAborted { get; set; }
        public bool IsAbortStateChanged { get; private set; }
        public int ProcessingAttempt { get; set; }
        public int GenerationAttempt { get; set; }
        public int ReversalAttempt { get; set; }
        public DateTime? ProcessingLockedUntilUtc { get; set; }
        public bool IsProvisioningProblem { get; set; }
        public bool IsJobCompleted { get; set; }
        public string ContextualGenerationTransactionId { get; set; }
        public string ContextualReversalTransactionId { get; set; }
        public int ContextualReversalAttempt { get; set; }

        public static DateTime ProcessingWindowEndsOnUtc => DateTime.UtcNow.AddSeconds(ConfigurationManager.AppSettings.Get("Fiber.XboxGamePass.ProcessingWindowSlideSec").ToInt(30));

        public void UpdateFromGenerationResult(Epay.ApiResult<Epay.SaleResponse> result, Exception error)
        {
            MessageCode errorCode = (error as WorkflowOperationException)?.MessageCode;

            if (result?.IsSuccess == true && !IsAborted)
            {
                ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Generated;
                GeneratedOnUtc = DateTime.UtcNow;
                PinCode = result.ResultData.PinCredentials.Pin;
                SerialNumber = result.ResultData.PinCredentials.Serial;
                ProcessingLockedUntilUtc = ProcessingWindowEndsOnUtc; // give some time for finalization
            }
            else if (errorCode == MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_CONNECTIONFAILED || errorCode == MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_REQUESTREJECTED)
            {
                ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.GenerationFailed;
                IsProvisioningProblem = true;
                IsProcessing = GenerationAttempt < MaxGenerationAttempts;
                ProcessingLockedUntilUtc = null;
            }
            else
            {
                ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ToReverse;
                IsProvisioningProblem = result?.IsSuccess != true;
                ProcessingLockedUntilUtc = ProcessingWindowEndsOnUtc;
            }
        }

        public void UpdateFromReversalResult(Epay.ApiResult<Epay.ApiResponse> reversalResult, Epay.ApiResult<Epay.SaleResponse> generationResult)
        {
            if (reversalResult?.IsSuccess == true || reversalResult?.ResultCode == Epay.ApiResultCode.CardInRequestedState || reversalResult?.ResultCode == Epay.ApiResultCode.CardDeactivated)
            {
                ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversed;
                ReversalTransactionId = null;
                ReversalAttempt = 0;
                GenerationTransactionId = null;
                IsProvisioningProblem = false;
                IsProcessing = GenerationAttempt < MaxGenerationAttempts;

                if (IsAborted)
                {
                    SetAborted();
                }
            }
            else
            {
                switch (reversalResult?.ResultCode)
                {
                    case Epay.ApiResultCode.ReferencedTransactionNotFound:
                        ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversed;
                        ReversalTransactionId = null;
                        ReversalAttempt = 0;
                        IsProvisioningProblem = false;
                        IsProcessing = true;
                        if (generationResult?.ResultCode == Epay.ApiResultCode.TransactionDuplicated)
                        {
                            GenerationTransactionId = null;
                            IsProcessing = GenerationAttempt < MaxGenerationAttempts;

                            if (IsAborted)
                            {
                                SetAborted();
                            }
                        }
                        break;

                    case Epay.ApiResultCode.TransactionDuplicated:
                        ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ReversalFailed;
                        ReversalTransactionId = null;
                        IsProvisioningProblem = true;
                        IsProcessing = true; // even if max execution number is reached then try once again to be sure that reversal is for sure effective
                        break;

                    default:
                        ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.ReversalFailed;
                        IsProvisioningProblem = true;
                        IsProcessing = ReversalAttempt < MaxReversalAttempts;
                        break;
                }
            }

            ProcessingLockedUntilUtc = null;
        }

        public void UpdateFromRevocationResult(Epay.ApiResult<Epay.ApiResponse> revocationResult)
        {
            if (revocationResult?.IsSuccess == true || revocationResult?.ResultCode == Epay.ApiResultCode.CardInRequestedState || revocationResult?.ResultCode == Epay.ApiResultCode.CardDeactivated)
            {
                VoucherStatus = ReadModel.Enums.FiberXboxGamePassVoucherStatus.Revoked;
                RevokedOnUtc = DateTime.UtcNow;
                ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversed;
                SetAbortState(false);
                IsProvisioningProblem = false;
            }
            else
            {
                ReversalTransactionId = null;
                IsProvisioningProblem = true;
            }

            ProcessingLockedUntilUtc = null;
        }

        public void SetGenerating(string transactionId)
        {
            GenerationAttempt++;
            ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Generating;
            ProcessingLockedUntilUtc = ProcessingWindowEndsOnUtc;

            ReversalTransactionId = null;

            if (!string.IsNullOrWhiteSpace(transactionId))
            {
                GenerationTransactionId = transactionId;
                ContextualGenerationTransactionId = transactionId;
            }
        }

        public void SetReversing(string transactionId)
        {
            ReversalAttempt++;
            ContextualReversalAttempt++;
            ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversing;
            ProcessingLockedUntilUtc = ProcessingWindowEndsOnUtc;

            if (!string.IsNullOrWhiteSpace(transactionId))
            {
                ReversalTransactionId = transactionId;
                ContextualReversalTransactionId = transactionId;
            }
        }

        public void SetRevoking(string transactionId)
        {
            if (!string.IsNullOrWhiteSpace(transactionId))
            {
                ReversalTransactionId = transactionId;
                ContextualReversalTransactionId = transactionId;
            }
        }

        public void SetCompleted()
        {
            ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Completed;
            VoucherStatus = ReadModel.Enums.FiberXboxGamePassVoucherStatus.Generated;
            IsProcessed = true;
            IsProcessing = false;
            ProcessingLockedUntilUtc = null;
            SetAbortState(false);
        }

        public void SetAborted()
        {
            ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Reversed;
            VoucherStatus = ReadModel.Enums.FiberXboxGamePassVoucherStatus.Revoked;
            RevokedOnUtc = DateTime.UtcNow;
            IsProcessed = true;
            IsProcessing = false;
            ProcessingLockedUntilUtc = null;
            SetAbortState(true);
        }

        private void SetAbortState(bool value)
        {
            IsAborted = value;
            IsAbortStateChanged = true;
        }

        public void ToWorkflowResult(ReadModel.ProvisionFiberXboxGamePassVoucherResult result)
        {
            result.InitialProcessingStatus = InitialProcessingStatus?.ToString();
            result.ResultProcessingStatus = ProcessingStatus?.ToString();
            result.IsProcessingContinued = IsProcessing;
            result.IsJobCompleted = IsJobCompleted;
        }

        public static ProcessingState InitiallyAborted()
        {
            return new ProcessingState
            {
                VoucherStatus = ReadModel.Enums.FiberXboxGamePassVoucherStatus.Revoked,
                ProcessingStatus = ReadModel.Enums.FiberXboxGamePassVoucherProcessingStatus.Aborted,
                IsProcessed = true,
                IsProcessing = false,
                IsAborted = true
            };
        }
    }

    class ProcessingLog
    {
        public List<string> Entries { get; } = new List<string>();

        public bool IsChanged { get; set; }

        public void AddEntry(string entry)
        {
            Entries.Add(entry);
            IsChanged = true;
        }

        public void AddError(WorkflowOperationException ex) => AddEntry(ProcessingErrorUtility.GetDescription(ex.MessageCode, ex.SystemException));
        public void AddError(MessageCode code, Exception ex) => AddEntry(ProcessingErrorUtility.GetDescription(code, ex));

        public string Summary
        {
            get
            {
                if (Entries.Count == 0) return null;

                var sb = new StringBuilder();

                foreach (string entry in Entries)
                {
                    sb.AppendLine(entry)
                        .AppendLine()
                        .AppendLine("-----------------------------------")
                        .AppendLine();
                }

                return sb.ToString();
            }
        }
    }
}