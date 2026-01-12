using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFCreateProcessPleskLicenseValidator : WorkflowOperationValidatorBase<DTO.RequestCreateProcessPleskLicense>
    {
        public override void Validate(DTO.RequestCreateProcessPleskLicense request)
        {
            if (request.PleskMethods == ReadModel.Enums.PleskMethods.TerminateKey)
            {
                if (!request.RequestTerminateKey.ServiceID.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_TERMINATE_SERVICEID_REQUIRED);
                }
            }
        }
    }
}