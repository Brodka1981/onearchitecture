using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common.CloudDcs;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs {

    public class CloudDcsFirewallsController : CloudDcsBaseController
    {
        //route: CloudDcsFirewalls/GetList
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsFirewall>> GetList(string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null)
        {

            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsFirewall>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsFirewalls(searchString, sortBy, sortMode, pageSize, offset);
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

        //route: CloudDcsFirewalls/GetDetail
        [HttpGet]
        public ApiResponse<CloudDcsFirewallDetails> GetDetail(int id)
        {                                         
            var response = new ApiResponse<CloudDcsFirewallDetails>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetCloudDcsFirewallDetails(id);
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

        //Informazioni DNS
        //route: CloudDcsFirewalls/GetReverseDNS
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsReverseDns>> GetReverseDNS(int id, string searchString = null, int? offset = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsReverseDns>>
            {
                Success = false
            };

            var request = new DTO.CloudDcsReverseDnsRequest()
            {
                ServiceId = id,
                ServiceType = DTO.Enums.CloudDcsServiceType.Firewall,
                SearchString = searchString,
                Offset = offset,
                PageSize = pageSize,
                SortBy = sortBy,
                SortMode = sortMode
            };

            //TODO: Check on server owner and then execute workflow

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                tReadModel.EnsureServiceOwnership(id, DTO.Enums.MyDatacenterModuleType.Firewall);

                response.Body = readModel.GetCloudDcsServiceIPsForReverseDNS(Helper.GetApiRequest(), UserContext.IDLoginTechnorail.Value, request);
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

        //Lista VLanId
        //route: CloudDcsFirewalls/GetVlanIds
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsFirewallVlanId>> GetVlanIds(int id, string searchString = null, int? offset = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsFirewallVlanId>>
            {
                Success = false
            };

            var request = new DTO.CloudDcsFirewallVlanIdRequest();
            request.FirewallId = id;
            request.SearchString = searchString;
            request.Offset = offset;

            if(sortMode != null) request.SortMode = sortMode;
            if(sortBy != null) request.SortBy = sortBy;
            if(pageSize != null) request.PageSize = pageSize;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetCloudDcsFirewallVlanIds(request);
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

        //route: CloudDcsFirewalls/GetAvailableModels
        public ApiResponse<List<CloudDcsCatalogCategory>> GetAvailableModels()
        {
            var response = new ApiResponse<List<CloudDcsCatalogCategory>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var fwCategories = ConfigurationManager.AppSettings["CloudDcs_Models_FirewallCategories"]?.Split(',');

                response.Body = readModel.GetCloudDcsAvailableModels(fwCategories);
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



        //route: CloudDcsFirewalls/PostSetCustomName

        [HttpPost]
        public ApiResponse<bool> PostSetCustomName([FromBody] DTO.CloudDcsSetCustomName request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };

            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                tReadModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Firewall);

                var workflowParam = new DTO.CloudDcsSetServiceCustomNameParameter(request, DTO.Enums.MyDatacenterModuleType.Firewall);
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

        //route: CloudDcsFirewalls/PostReverseDNS
        [HttpPost]
        public ApiResponse<bool> PostReverseDNS([FromBody] DTO.CloudDcsSetReverseDns reverseDns)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                response = readModel.SetMyDatacenterReverseDNS(Helper.GetApiRequest(), UserContext.UserName, reverseDns.IPAddressID, reverseDns.Hosts, reverseDns.CustomName);
                if (response.Success)
                {
                    response.Body = true;
                }

                return response;

            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsFirewalls/SetAutoRenew
        [HttpPost]
        public ApiResponse<bool> PostSetAutoRenew([FromBody] DTO.CloudDcsSetAutoRenewParameter par)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Success = false, Body = false };

            try
            {
                var validator = new CloudDcsSetAutoRenewValidator(this, DTO.Enums.MyDatacenterModuleType.Firewall);
                validator.Validate(par);

                response = CloudDcsSetAutoRenew(DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall, par);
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