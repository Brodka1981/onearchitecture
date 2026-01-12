using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{

    public class InsertServerDedicatiRichiesteValidator : WorkflowOperationValidatorBase<DTO.ServerDedicatiRichiesteLicenzePlesk>
    {
        public override void Validate(DTO.ServerDedicatiRichiesteLicenzePlesk data)
        {

            var readModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
       
       
            if (!data.IDServizio.HasValue || (data.IDServizio.HasValue && data.IDServizio< 1))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_SERVICEID_REQUIRED);
            }
            if (string.IsNullOrWhiteSpace(data.TabServizio))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_NAMETABSERVICE_REQUIRED);
            }

            if (!data.IDPleskLicense.HasValue || (data.IDPleskLicense.HasValue && data.IDPleskLicense< 1))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_IDPLESKREQUEST_REQUIRED);
            }

            if (!data.IDOrdine.HasValue || (data.IDOrdine.HasValue && data.IDOrdine< 1))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_ORDERID_REQUIRED);
            }

            if (data.InvioEMail.HasValue && data.InvioEMail.Value && string.IsNullOrWhiteSpace(data.EmailCliente))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_EMAILADDRESS_REQUIRED);
            }

           
        }
    }
}
