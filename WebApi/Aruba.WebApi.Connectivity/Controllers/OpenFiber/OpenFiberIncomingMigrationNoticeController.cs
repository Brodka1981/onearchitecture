using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class OpenFiberIncomingMigrationNoticeController : ApiControllerBase
    {
        private readonly NoticeProcessingHelper processingHelper = new NoticeProcessingHelper();

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostCompletionOrder(DTO.OFIncomingMigrationCompletionOrderNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostIncomingMigrationCompletionOrderValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostReschedule(DTO.OFIncomingMigrationRescheduleNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostIncomingMigrationRescheduleValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostStatusUpdate(DTO.OFIncomingMigrationStatusUpdateNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostIncomingMigrationStatusUpdateValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostWhsEvent(DTO.OFIncomingMigrationWhsEventNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostIncomingMigrationWhsEventValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFOlo2oloNoticeProcessingResult> PostOlo2oloEvent(DTO.OFIncomingMigrationOlo2oloEventNotice notice)
            => processingHelper.ProcessNotice(this, null, notice, new PostIncomingMigrationOlo2oloEventValidator(this), new Olo2oloNoticeValidationResultFormatter());
    }
}