using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common.CloudDcs;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsSetAutoRenewValidator : ApiControllerValidatorBase<DTO.CloudDcsSetAutoRenewParameter>
    {
        MyDatacenterModuleType ModuleType;
        public CloudDcsSetAutoRenewValidator(ApiControllerBase controller, MyDatacenterModuleType moduleType) : base(controller)
        {
            ModuleType = moduleType;
        }

        /// <summary>
        /// Validates input values
        /// </summary>
        public override void Validate(DTO.CloudDcsSetAutoRenewParameter par)
        {
            //Service Id is mandatory
            if (!par.Id.HasValue)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_INVALID_AUTORENEW_INPUT_DATA.AddPar("Parameter Id is missing or null"));
            }

            //EnableAutoRenew is mandatory
            if (!par.EnableAutoRenew.HasValue)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_INVALID_AUTORENEW_INPUT_DATA.AddPar("Parameter EnableAutoRenew is missing or null"));
            }


            //if I have to enable autoRenew, but i don't have a deviceID, deviceType or Frequency, i have to throw error:
            if (par.EnableAutoRenew.Value && (par.DeviceId == null || par.DeviceType == null || !par.FrequencyDuration.HasValue))
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_INVALID_AUTORENEW_INPUT_DATA.AddPar("EnableAutoRenew is true, but one or more of the following fields are null: DeviceId, DeviceType, and FrequencyDuration."));
            }

            //check if requested service for autorenew setting is valid for current authenticated user else raises a NOT_FOUND Exception
            var readModel = new TECHNO_SERV_ReadModelInterface(Controller.UserContext);
            readModel.EnsureServiceOwnership(par.Id.Value, ModuleType);

        }

    }

    
}