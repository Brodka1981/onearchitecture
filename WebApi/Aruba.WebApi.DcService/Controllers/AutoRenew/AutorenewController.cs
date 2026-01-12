using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;
using System;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.DcService.Controllers.Order;
using System.Linq;
using Aruba.Common.Extensions.Helpers;
using Newtonsoft.Json;
using System.Web;
using System.Web.Http;

namespace Aruba.WebApi.DcService.Controllers.AutoRenew
{
    public class AutoRenewController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.SetDcServiceAutoRenewResult> SetDcServiceAutoRenew([FromBody]DTO.SetDcServiceAutoRenewParameter par)
        {
            var validator = new SetDcServiceAutoRenewValidator(this);
            validator.Validate(par);

            return ExecuteWorkflow<DTO.SetDcServiceAutoRenewParameter, ReadModel.SetDcServiceAutoRenewResult>(par);
        }

        [HttpPost]
        public ApiResponse<ReadModel.SetMyDatacenterAutoRenewResult> SetMyDatacenterAutoRenew([FromBody] DTO.SetMyDatacenterAutoRenewParameter par)
        {
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            
            var validator = new SetMyDatacenterAutoRenewValidator(this);
            validator.Validate(par);

            //If multiorder is specified, project will not be considered. Activating Autorenew only to new modules:
            if (!string.IsNullOrEmpty(par.MultiOrderID))
            {
                //getting modules associated with given MultiOrder ID
                var modulesData = technoServReadModelInterface.GetAutoRenewModulesFromMultiOrder(par.MultiOrderID);

                if(par.EnableAutoRenew.HasValue && par.EnableAutoRenew.Value)
                {
                    //removing modules that have AutoRenew already enabled:
                    modulesData = modulesData.Where(x => x.AutoRenew == false).ToList();
                }

                var modules = modulesData.Select(x => new DTO.MyDatacenterAutoRenewModule() {
                    ModuleID = x.ModuleID,
                    ModuleType = (DTO.Enums.MyDatacenterAutoRenewModuleType)((int)x.ModuleType),
                    FrequencyDuration = x.FrequencyDuration.HasValue ? (x.FrequencyDuration.Value > 12 ? 12 : x.FrequencyDuration.Value) : 0
                });

                //Adding modules to output (ignoring eventually pre-inserted modules);
                par.Modules = modules.ToList();
            }
            else
            {
                //No MultiOrder is passed, I have to extract modules from project if I have one:
                //if I found modules of type Project, I've to extract all the modules. If no projects, I just pass the modules sent in the request.
                var project = par.Modules.Where(x => x.ModuleType == DTO.Enums.MyDatacenterAutoRenewModuleType.Project).FirstOrDefault();

                if (project != null)
                {
                    var myDCProject = technoServReadModelInterface.GetMyDataCenterProjectDetails(project.ModuleID);

                    if (myDCProject != null)
                    {
                        //If I have to activate renew but I don't have deviceID, devicetype and Frequency, I can assume it from project:
                        if (par.EnableAutoRenew.HasValue)
                        {
                            par.DeviceId = par.DeviceId == null ? myDCProject.DeviceID : par.DeviceId;
                            par.DeviceType = par.DeviceType == null ? (DTO.Enums.DeviceType)((int)myDCProject.DeviceType) : par.DeviceType;
                            //par.FrequencyDuration = par.FrequencyDuration == null ? myDCProject.AutoRenewFrequency : par.FrequencyDuration;

                            //if values are still null, the Workflow will fail. So I skip further checks of deviceID/deviceType/FrequencyDuration
                        }

                        //Ignoring modules with autorenew already enabled
                        var modules = myDCProject.IncludedModules;

                        //I Need to exclude modules where enable is already a true when enabling autoRenew:
                        if (par.EnableAutoRenew.HasValue && par.EnableAutoRenew.Value)
                        {
                            modules = modules.Where(x => x.EnabledAutorenew == false).ToList();
                        }

                        foreach (var module in modules)
                        {
                            var moduleRenewType = (DTO.Enums.MyDatacenterAutoRenewModuleType)((int)module.ModuleType);
                            var renewModule = new DTO.MyDatacenterAutoRenewModule()
                            {
                                ModuleID = module.Id,
                                ModuleType = moduleRenewType,
                                FrequencyDuration = project.FrequencyDuration
                            };

                            par.Modules.Add(renewModule);
                        }
                    }
                }
            }

            validator.PostEvaluationValidation(par);


            return ExecuteWorkflowEx<DTO.SetMyDatacenterAutoRenewParameter, ReadModel.SetMyDatacenterAutoRenewResult>(par,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetMyDatacenterAutoRenew",
                                                                            false);
        }

    }
}