using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.Fastweb
{
    public class PostManualActivationStatusUpdateValidator : ApiControllerValidatorBase<FWManualActivationStatusUpdateNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new FWManualNoticeValidationResultFormatter());

        public PostManualActivationStatusUpdateValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(FWManualActivationStatusUpdateNotice notice)
        {
            if (notice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (notice.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            helper.ValidateDate("Data Attesa Consegna", nameof(notice.ActivationAppointmentDate), notice.ActivationAppointmentDate, notice.EventType == Business.DTO.Enums.FiberServiceEventType.DacConfirmed);
        }
    }
}