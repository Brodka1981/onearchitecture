using Aruba.Business.DTO;

using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common.CloudDcs;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsServicesController : CloudDcsBaseController
    {
        [HttpGet]
        public ApiResponse<List<CloudDcsServiceInfo>> GetLookupList(bool getPrices = false)
        {
            ApiResponse<List<CloudDcsServiceInfo>> response = new ApiResponse<List<CloudDcsServiceInfo>>() { Body = null, Success = false };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var folderServices = readModel.GetCloudDcsServiceInfo(getPrices);

                response.Body = folderServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<List<CloudDcsServiceInfo>> PostGetLookupList([FromBody] CloudDcsPostGetLookupListRequest request)
        {

            ApiResponse<List<CloudDcsServiceInfo>> response = new ApiResponse<List<CloudDcsServiceInfo>>() { Body = null, Success = false };
            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var folderServices = readModel.GetCloudDcsServiceInfo(request.Services, UserContext.ProviderLogin, UserContext.IDLoginTechnorail, request.GetPrices);

                response.Body = folderServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> PostSetAutoRenew([FromBody] CloudDcsServicesSetAutoRenewParameter request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false, Success = false };
            try
            {
                var parameter = new SetMyDatacenterAutoRenewParameter
                {
                    Modules = new List<MyDatacenterAutoRenewModule> { },
                    DeviceId = request.DeviceId,
                    DeviceType = request.DeviceType,
                    EnableAutoRenew = request.EnableAutoRenew
                };

                foreach (var service in request.Services)
                {
                    var validator = new CloudDcsSetAutoRenewValidator(this,
                        (DTO.Enums.MyDatacenterModuleType)((int)service.ServiceType == 6 ? 2 : (int)service.ServiceType));

                    DTO.CloudDcsSetAutoRenewParameter par = new CloudDcsSetAutoRenewParameter()
                    {
                        DeviceId = request.DeviceId,
                        DeviceType = request.DeviceType,
                        EnableAutoRenew = request.EnableAutoRenew,
                        FrequencyDuration = request.FrequencyDuration,
                        Id = service.Id
                    };

                    validator.Validate(par);

                    parameter.Modules.Add(new MyDatacenterAutoRenewModule
                        {
                            ModuleID = service.Id,
                            ModuleType =

                            (DTO.Enums.MyDatacenterAutoRenewModuleType)((int)service.ServiceType == 6 ? 2 : (int)service.ServiceType)
                            ,//ToMyDatacenterAutoRenewModuleType(service.ServiceType),
                            FrequencyDuration = request.FrequencyDuration
                        }
                    );
                }


                var wfResponse = ExecuteWorkflowEx<SetMyDatacenterAutoRenewParameter, SetMyDatacenterAutoRenewResult>(parameter,
                "Aruba.Workflow.ArubaWF.DcServices",
                "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetMyDatacenterAutoRenew",
                false);

                if (wfResponse.Success)
                {
                    response.Success = true;
                    response.Body = true;
                }


            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        #region Admin Calls

        [HttpGet]
        public ApiResponse<List<CloudDcsServiceInfo>> GetLookupListAdmin(string CloudUsername, bool getPrices = false)
        {
            ApiResponse<List<CloudDcsServiceInfo>> response = new ApiResponse<List<CloudDcsServiceInfo>>() { Body = null, Success = false };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var folderServices = readModel.GetCloudDcsServiceInfo(getPrices, CloudUsername);

                response.Body = folderServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.Message;
            }


            return response;
        }

        [HttpPost]
        public ApiResponse<List<CloudDcsServiceInfo>> PostGetLookupListAdmin([FromBody] CloudDcsPostGetLookupListAdminRequest request)
        {

            ApiResponse<List<CloudDcsServiceInfo>> response = new ApiResponse<List<CloudDcsServiceInfo>>() { Body = null, Success = false };
            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var folderServices = readModel.GetCloudDcsServiceInfo(request.Services, request.CloudUsername, null, request.GetPrices);

                response.Body = folderServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return response;
        }

        #endregion
    }
}
