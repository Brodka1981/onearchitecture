using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Fastweb
{
    public class FastwebDeliveryNoticeController : ApiControllerBase
    {
        private readonly NoticeProcessingHelper processingHelper = new NoticeProcessingHelper();

        public ApiResponse<ReadModel.FWManualDeliveryNoticeProcessingResult> PostManualActivationStart(DTO.FWManualActivationStartNotice notice)
            => processingHelper.ProcessNotice(this, null, notice, new PostManualActivationStartValidator(this), new FWManualNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.FWManualDeliveryNoticeProcessingResult> PostManualActivationStatusUpdate(DTO.FWManualActivationStatusUpdateNotice notice)
            => processingHelper.ProcessNotice(this, null, notice, new PostManualActivationStatusUpdateValidator(this), new FWManualNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.FWManualDeliveryNoticeProcessingResult> PostManualActivationSuccess(DTO.FWManualActivationSuccessNotice notice)
            => processingHelper.ProcessNotice(this, null, notice, new PostManualActivationSuccessValidator(this), new FWManualNoticeValidationResultFormatter());
    }
}