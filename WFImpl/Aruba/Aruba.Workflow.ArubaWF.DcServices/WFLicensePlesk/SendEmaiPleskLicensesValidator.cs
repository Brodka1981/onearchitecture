using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
namespace Aruba.Workflow.ArubaWF.DcServices
{
    
    public class SendEmaiPleskLicensesValidator : WorkflowOperationValidatorBase<DTO.PleskLicensesServerDedicatiSendEmailRequest>
    {
        public override void Validate(DTO.PleskLicensesServerDedicatiSendEmailRequest data)
        {
            if (data == null)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_GENERIC_INVALIDREQUEST);
            }
        }
    }
 
}