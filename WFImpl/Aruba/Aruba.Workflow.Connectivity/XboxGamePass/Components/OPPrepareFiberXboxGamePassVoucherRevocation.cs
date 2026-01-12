using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPrepareFiberXboxGamePassVoucherRevocation : OperationBase<DTO.RevokeFiberXboxGamePassVoucherRequest, ReadModel.PrepareFiberXboxGamePassVoucherRevocationResult, NullWorkflowOperationValidator<DTO.RevokeFiberXboxGamePassVoucherRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPrepareFiberXboxGamePassVoucherRevocation(DTO.RevokeFiberXboxGamePassVoucherRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                ReadModel.FiberXboxGamePassVoucherProcessingState processingState = deliveryReadModelInterface.GetFiberXboxGamePassVoucherProcessingState(Parameter.VoucherId);
                if (processingState == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_VOUCHERNOTEXIST);
                }

                if (processingState.IsProcessed)
                {
                    if (processingState.VoucherStatus == ReadModel.Enums.FiberXboxGamePassVoucherStatus.Revoked)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_REVOKE_ALREADYREVOKED);
                    }

                    if (processingState.VoucherStatus != ReadModel.Enums.FiberXboxGamePassVoucherStatus.Generated)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_REVOKE_NOTALLOWED);
                    }

                    Result = new ReadModel.PrepareFiberXboxGamePassVoucherRevocationResult
                    {
                        ProcessingJobId = deliveryModelInterface.AddFiberXboxGamePassVoucherProcessingJob(Parameter.VoucherId, DateTime.UtcNow),
                        ProvisioningMode = (int)DTO.ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode.Revoke,
                        VoucherOrderId = processingState.OrderId,
                        FiberServiceId = processingState.ServiceId
                    };
                }
                else if (!processingState.ProcessingStatus.HasValue)
                {
                    Result = new ReadModel.PrepareFiberXboxGamePassVoucherRevocationResult
                    {
                        ProcessingJobId = deliveryModelInterface.AddFiberXboxGamePassVoucherProcessingJob(Parameter.VoucherId, DateTime.UtcNow),
                        ProvisioningMode = (int)DTO.ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode.Initial,
                        VoucherOrderId = processingState.OrderId,
                        FiberServiceId = processingState.ServiceId
                    };
                }
                else
                {
                    deliveryModelInterface.SetFiberXboxGamePassVoucherProcessingAbortRequested(Parameter.VoucherId, isAborted: true);

                    if (!processingState.IsProcessing)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_REVOKE_PROVISIONINGINCOMPLETE);
                    }

                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_REVOKE_PROVISIONINGINPROGRESS);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_REVOKE_ABNORMALTERMINATION, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}