using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers
{
    class Olo2oloNoticeProcessingHelper : NoticeProcessingHelper<ReadModel.OFOlo2oloNoticeProcessingResult>
    {
        public Olo2oloNoticeProcessingHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
            : base(deliveryReadModelInterface, deliveryModelInterface)
        {
        }

        protected override NoticeProcessingResult CreateFailedProcessingResult(MessageCode messageCode, Exception processingException)
        {
            return new NoticeProcessingResult(
                messageCode: messageCode,
                resultReasonMessage: MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_GENERALPROCESSINGERROR.Message,
                resultReasonCode: ReadModel.OFOlo2oloNoticeProcessingResultReasonCode.GeneralServiceError,
                processingException: processingException
            );
        }

        protected override ReadModel.OFOlo2oloNoticeProcessingResult CreateOperationResult(NoticeProcessingResult processingResult, string notificationId) => new ReadModel.OFOlo2oloNoticeProcessingResult
        {
            Result = processingResult.IsSuccess,
            ResultReasonCode = processingResult.ResultReasonCode,
            ResultReasonMessage = processingResult.ResultReasonMessage
        };

        public NoticeProcessingLock SetProcessingLock(NoticeProcessingLock processingLock)
        {
            bool? isLockAcquired = processingLock.Set(deliveryModelInterface);

            if (isLockAcquired == false)
            {
                throw new Olo2oloNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PROCESSINGINPROGRESS.AddPar(processingLock.LockTargetIdentity));
            }

            return isLockAcquired == true ? processingLock : null;
        }
    }

    class Olo2oloNoticeProcessingException : NoticeProcessingException
    {
        public Olo2oloNoticeProcessingException(MessageCode messageCode, string o2oReasonMessage = null, string o2oReasonCode = null)
            : base(messageCode, o2oReasonMessage ?? messageCode.Message, o2oReasonCode ?? ReadModel.OFOlo2oloNoticeProcessingResultReasonCode.ProcessingValidationError)
        {
        }
    }
}