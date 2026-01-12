using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers.AutoRenew
{
    public class SetMyDatacenterAutoRenewValidator : ApiControllerValidatorBase<DTO.SetMyDatacenterAutoRenewParameter>
    {
        public SetMyDatacenterAutoRenewValidator(ApiControllerBase controller) : base(controller)
        {
        }

        /// <summary>
        /// Validates input values
        /// </summary>
        public override void Validate(DTO.SetMyDatacenterAutoRenewParameter par)
        {
            if(par.Modules == null)
            {
                par.Modules = new List<DTO.MyDatacenterAutoRenewModule>();
            }

            //Check if there's more than one project:
            var prjModulesNum = par.Modules.Where(x => x.ModuleType == DTO.Enums.MyDatacenterAutoRenewModuleType.Project).Count();
            var modulesNum = par.Modules.Count - prjModulesNum;

            if (prjModulesNum > 1)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA);
            }

            //if I have to enable autoRenew, but i don't have a project and I don't have a deviceID, deviceType or Frequency, i have to throw error:
            if(prjModulesNum == 0 && par.EnableAutoRenew.HasValue && par.EnableAutoRenew.Value
                    && (par.DeviceId == null || par.DeviceType == null || par.Modules.Any(x => !x.FrequencyDuration.HasValue)))
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA);
            }


            if ((string.IsNullOrEmpty(par.MultiOrderID) && (par.Modules.Count() == 0))         //both orderID and modules are null or empty
                    || (!string.IsNullOrEmpty(par.MultiOrderID) && modulesNum > 0)   //both orderID and modules have values (except for project type)
               )
            {
                //cannot accept an orderId with specified modules.
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA);
            }

        }


        /// <summary>
        /// Validates values of parameters after evaluation of multiorder/project
        /// </summary>
        public void PostEvaluationValidation(DTO.SetMyDatacenterAutoRenewParameter par)
        {
            if ((!par.DeviceId.HasValue || !par.DeviceType.HasValue || par.Modules.Any(x => !x.FrequencyDuration.HasValue)) && par.EnableAutoRenew == true)
            {
                //cannot set an AutoRenew without the DeviceID, DeviceType and FrequencyDuration values
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA);
            }

            foreach(var module in par.Modules)
            {
                if (module.FrequencyDuration <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA.AddPar(module.ModuleID, module.ModuleType));
                }
            }
        }
    }

    
}