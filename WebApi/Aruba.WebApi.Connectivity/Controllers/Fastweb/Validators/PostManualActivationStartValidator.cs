using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.Fastweb
{
    public class PostManualActivationStartValidator : ApiControllerValidatorBase<FWManualActivationStartNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new FWManualNoticeValidationResultFormatter());

        public PostManualActivationStartValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(FWManualActivationStartNotice notice)
        {
            if (notice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (notice.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            helper.ValidateDate("Data Richiesta Attivazione", nameof(notice.ActivationRequestDate), notice.ActivationRequestDate, true);

            helper.ValidateString("Numero Ordine", nameof(notice.OrderCode), notice.OrderCode, true, 18);
        }
    }
}