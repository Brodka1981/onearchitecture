using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.LicensePlesk
{
    public class PostServerDedicatiCreateLicensePleskValidator : ApiControllerValidatorBase<DTO.ServerDedicatiCreateLicenzePlesk>
    {
        public PostServerDedicatiCreateLicensePleskValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ServerDedicatiCreateLicenzePlesk entity)
        {
            if (entity == null)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_DATA_REQUIRED);
            }
            

            if (entity.IDServizio < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTSPECIFIED);
            }
            if (string.IsNullOrWhiteSpace(entity.TabServizio))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_NAMETABSERVICE_REQUIRED);
            }

            
            if (entity.IDOrdine < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_LOGINNOTSPECIFIED);
            }

            if (entity.InvioEMail && string.IsNullOrWhiteSpace(entity.EmailCliente))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_RECIPIENTNOTSPECIFIED);
            }

        }
    }
}