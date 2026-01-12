using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Business.ReadModel;
using System.Collections.Generic;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO;
using System.Linq;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsBaseController : ApiControllerBase
    {

        protected ApiResponse<bool> CloudDcsSetAutoRenew(MyDatacenterAutoRenewModuleType moduleType, CloudDcsSetAutoRenewParameter par)
        {

            var wfPar = new SetMyDatacenterAutoRenewParameter
            {
                Modules = new List<MyDatacenterAutoRenewModule> {
                        new MyDatacenterAutoRenewModule
                        {
                            ModuleID = par.Id.Value,
                            ModuleType = moduleType,
                            FrequencyDuration = par.FrequencyDuration
                        }
                    },
                DeviceId = par.DeviceId,
                DeviceType = par.DeviceType,
                EnableAutoRenew = par.EnableAutoRenew
            };

            var wfResponse = ExecuteWorkflowEx<SetMyDatacenterAutoRenewParameter, SetMyDatacenterAutoRenewResult>(wfPar,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetMyDatacenterAutoRenew",
                                                                            false);

            return new ApiResponse<bool>
            {
                Body = wfResponse.Success,
                Success = wfResponse.Success,
                ResultCode = wfResponse.ResultCode,
                ResultMessage = wfResponse.ResultMessage,
                ExceptionMessage = wfResponse.ExceptionMessage
            };
        }

        protected ApiResponse<bool> CloudDcsSetAutoRenew(List<CloudDcsSetAutoRenewParameterList> parList)
        {
            var wfPar = new SetMyDatacenterAutoRenewParameter();
            wfPar.Modules = new List<MyDatacenterAutoRenewModule>();

            parList.ForEach(par => wfPar.Modules.Add(new MyDatacenterAutoRenewModule()
            {
                ModuleID = par.Id.Value,
                ModuleType = par.moduleType,
                FrequencyDuration = par.FrequencyDuration
            }));

            wfPar.DeviceId = parList.FirstOrDefault().DeviceId;
            wfPar.DeviceType = parList.FirstOrDefault().DeviceType;
            wfPar.EnableAutoRenew = parList.FirstOrDefault().EnableAutoRenew;

            var wfResponse = ExecuteWorkflowEx<SetMyDatacenterAutoRenewParameter, SetMyDatacenterAutoRenewResult>(wfPar,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetMyDatacenterAutoRenew",
                                                                            false);

            return new ApiResponse<bool>
            {
                Body = wfResponse.Success,
                Success = wfResponse.Success,
                ResultCode = wfResponse.ResultCode,
                ResultMessage = wfResponse.ResultMessage,
                ExceptionMessage = wfResponse.ExceptionMessage
            };
        }
    }
}