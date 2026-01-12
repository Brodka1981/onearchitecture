using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.Fastweb
{
    public class PostManualActivationSuccessValidator : ApiControllerValidatorBase<FWManualActivationSuccessNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new FWManualNoticeValidationResultFormatter());

        public PostManualActivationSuccessValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(FWManualActivationSuccessNotice notice)
        {
            if (notice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (notice.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            helper.ValidateDate("Data Attivazione Linea", nameof(notice.ActivationDate), notice.ActivationDate, true);

            helper.ValidateString("ID Risorsa", nameof(notice.ResourceId), notice.ResourceId, true, 12, 8);

            helper.ValidateString("Codice COS", nameof(notice.CosCode), notice.CosCode, true, 3);

            helper.ValidateString("ID Router", nameof(notice.RouterId), notice.RouterId, false, 50);

            helper.ValidateString("ID E2E", nameof(notice.E2eId), notice.E2eId, true, 50);
        }
    }
}