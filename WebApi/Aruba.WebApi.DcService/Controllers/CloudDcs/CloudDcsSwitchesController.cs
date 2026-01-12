using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common.CloudDcs;
using System.Collections.Generic;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using System.Configuration;


namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsSwitchesController : CloudDcsBaseController
    {

        //route: CloudDcsSwitches/GetList
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsSwitch>> GetList(string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null)
        {

            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsSwitch>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsSwitches(searchString, sortBy, sortMode, pageSize, offset);
                response.Success = true;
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

        //route: CloudDcsSwitches/GetDetail
        [HttpGet]
        public ApiResponse<CloudDcsSwitchDetails> GetDetail(int id)
        {                                         
            var response = new ApiResponse<CloudDcsSwitchDetails>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsSwitchDetails(id);
                response.Success = true;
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

        //route: CloudDcsSwitches/GetAvailableModels
        [HttpGet]
        public ApiResponse<List<CloudDcsCatalogCategory>> GetAvailableModels()
        {
            var response = new ApiResponse<List<CloudDcsCatalogCategory>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var swCategories = ConfigurationManager.AppSettings["CloudDcs_Models_SwitchCategories"]?.Split(',');

                response.Body = readModel.GetCloudDcsAvailableModels(swCategories);
                response.Success = true;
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


        //route: CloudDcsSwitches/PostSetCustomName
        [HttpPost]
        public ApiResponse<bool> PostSetCustomName([FromBody] DTO.CloudDcsSetCustomName request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Switch);

                var workflowParam = new DTO.CloudDcsSetServiceCustomNameParameter(request, DTO.Enums.MyDatacenterModuleType.Switch);
                response = ExecuteWorkflowEx<DTO.CloudDcsSetServiceCustomNameParameter, bool>(workflowParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsSetServiceCustomName", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException ex)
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

        //route: CloudDcsSwitches/SetAutoRenew
        [HttpPost]
        public ApiResponse<bool> PostSetAutoRenew([FromBody] DTO.CloudDcsSetAutoRenewParameter par)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Success = false, Body = false };

            try
            {
                var validator = new CloudDcsSetAutoRenewValidator(this, DTO.Enums.MyDatacenterModuleType.Switch);
                validator.Validate(par);

                response = CloudDcsSetAutoRenew(DTO.Enums.MyDatacenterAutoRenewModuleType.Switch, par);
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

    }
}