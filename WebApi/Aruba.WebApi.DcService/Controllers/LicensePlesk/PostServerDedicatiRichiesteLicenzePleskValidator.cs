using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.LicensePlesk
{
    public class PostServerDedicatiRichiesteLicenzePleskValidator : ApiControllerValidatorBase<DTO.ServerDedicatiRichiesteLicenzePlesk>
    {
        public PostServerDedicatiRichiesteLicenzePleskValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ServerDedicatiRichiesteLicenzePlesk entity)
        {
            if (entity == null)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_GENERIC_INVALIDREQUEST);
            }
        }
    }
}