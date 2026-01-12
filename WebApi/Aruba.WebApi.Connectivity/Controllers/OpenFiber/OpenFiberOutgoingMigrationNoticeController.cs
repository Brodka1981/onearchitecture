using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class OpenFiberOutgoingMigrationNoticeController : ApiControllerBase
    {
        private readonly NoticeProcessingHelper processingHelper = new NoticeProcessingHelper();

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostCheckSession(DTO.OFOutgoingMigrationCheckSessionNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostOutgoingMigrationCheckSessionValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostWhsEvent(DTO.OFOutgoingMigrationWhsEventNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostOutgoingMigrationWhsEventValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFOlo2oloNoticeProcessingResult> PostOlo2oloEvent(DTO.OFOutgoingMigrationOlo2oloEventNotice notice)
            => processingHelper.ProcessNotice(this, null, notice, new PostOutgoingMigrationOlo2oloEventValidator(this), new Olo2oloNoticeValidationResultFormatter());
    }
}