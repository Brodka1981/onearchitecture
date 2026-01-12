using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.Common.CloudDcs;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Http;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsSWAASController : CloudDcsBaseController
    {

        //route: CloudDcsSWAAS/GetList
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsSWAAS>> GetList(string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null)
        {

            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsSWAAS>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsSWAAS(searchString, sortBy, sortMode, pageSize, offset);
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

        ////route: CloudDcsSWAAS/GetDetail
        [HttpGet]
        public ApiResponse<CloudDcsSWAASDetails> GetDetail(int id)
        {
            var response = new ApiResponse<CloudDcsSWAASDetails>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsSWAASDetails(id);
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

        //route: CloudDcsSWAAS/GetAvailableModels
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
                var swaasCategories = ConfigurationManager.AppSettings["CloudDcs_Models_SWAASCategories"]?.Split(',');

                response.Body = readModel.GetCloudDcsAvailableModels(swaasCategories);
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


        //route: CloudDcsSWAAS/PostSetCustomName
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
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsSWAAS/PostSetAutoRenew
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
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        #region Virtual Network

        //route: CloudDcsSWAAS/GetVirtualNetworks
        [HttpGet]
        public ApiResponse<List<CloudDcsSWAASVirtualNetwork>> GetVirtualNetworks(int id)
        {
            var response = new ApiResponse<List<CloudDcsSWAASVirtualNetwork>>
            {
                Success = false
            };
            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }
            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(id, DTO.Enums.MyDatacenterModuleType.Switch);

                var res = readModel.GetSWAASVirtualNetworks(id);
                var body = readModel.SwaasVirtualNetworkMapping(res);
                response.Body = body;
                if (res != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CloudDcsSWAASVirtualNetwork>>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_GETVIRTUALNETWORKS.AddPar(id.ToString()))
                {
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        //route: CloudDcsSWAAS/PostCreateVirtualNetwork
        [HttpPost]
        public ApiResponse<PostSwaasVirtualNetworkResponse> PostCreateVirtualNetwork([FromBody] CloudDcsSwaasCreateVirtualNetwork request)
        {

            var response = new ApiResponse<PostSwaasVirtualNetworkResponse>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }


            if (request.FriendlyName.Length > 40)
            {
                return new ApiResponse<PostSwaasVirtualNetworkResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORK.AddPar(new string[] { request.FriendlyName, request.Id.ToString() }))
                {
                    ExceptionMessage = $"Error when trying to create virtual network '{request.FriendlyName}' from switch: {request.Id.ToString()} friendlyName too long",
                };
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Switch);

                //string swaasUsername = readModel.CloudDcsUserIsSwaasOwner(virtualNetwork.Id, true, true, DTO.Enums.MyDatacenterModuleType.Switch).SwaasUsername;
                request.Region = string.IsNullOrEmpty(request.Region) ? "IT1-IT2" : request.Region;

                DTO.MyDatacenterSWAASPostVirtualNetwork par = request.ToMyDatacenterParameter();
                      

                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetwork, PostSwaasVirtualNetworkResponse>(
                    par, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetwork", false);

                response = new ApiResponse<PostSwaasVirtualNetworkResponse>(workflowResult);
                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new PostSwaasVirtualNetworkResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else
                    {
                        throw new Exception(response.Body.Error.Detail);
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                return new ApiResponse<PostSwaasVirtualNetworkResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORK.AddPar(new string[] { request.FriendlyName, request.Id.ToString() }))
                {
                    ResultCode = MapToCloudDcsMessageCode(ex.Message),
                    ExceptionMessage = ex.Message.ToString(),
                    Success = false
                };

            }

            return response;
        }

        //route: CloudDcsSWAAS/PostSetVirtualNetworkFriendlyName
        [HttpPost]
        public ApiResponse<PutSwaasVirtualNetworkFriendlyNameResponse> PostSetVirtualNetworkFriendlyName([FromBody] CloudDcsSwaasSetVirtualNetworkFriendlyName request)
        {
            var response = new ApiResponse<PutSwaasVirtualNetworkFriendlyNameResponse>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Switch);

                MyDatacenterSWAASPutVirtualNetworkFriendlyName par = request.ToMyDatacenterParameter();
                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPutVirtualNetworkFriendlyName, PutSwaasVirtualNetworkFriendlyNameResponse>(
                                              par, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASUpdateVirtualNetworkFriendlyName", false);

                response = new ApiResponse<PutSwaasVirtualNetworkFriendlyNameResponse>(workflowResult);

                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new PutSwaasVirtualNetworkFriendlyNameResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else { throw new Exception(response.Body.Error.Detail); }
                    //response.Success = !string.IsNullOrEmpty(body.OperationId.OperationId);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                return new ApiResponse<PutSwaasVirtualNetworkFriendlyNameResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_UPDATEVIRTUALNETWORK_FRIENDLYNAME.AddPar(new string[] { request.VirtualNetworkId, request.FriendlyName, request.Id.ToString() }))
                {
                    ResultCode = MapToCloudDcsMessageCode(ex.Message),
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        //route: CloudDcsSWAAS/PostDeleteVirtualNetwork
        [HttpPost]
        public ApiResponse<DeleteSwaasVirtualNetworkResponse> PostDeleteVirtualNetwork([FromBody] CloudDcsSwaasDeleteVirtualNetwork request)
        {
            var response = new ApiResponse<DeleteSwaasVirtualNetworkResponse>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Switch);

                var model = new MyDatacenterSWAASDeleteVirtualNetworkParameter() { IdSwitch = request.Id, IdVirtualNetwork = request.VirtualNetworkId };

                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASDeleteVirtualNetworkParameter, DeleteSwaasVirtualNetworkResponse>(
                model, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASDeleteVirtualNetwork", false);

                response = new ApiResponse<DeleteSwaasVirtualNetworkResponse>(workflowResult);

                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new DeleteSwaasVirtualNetworkResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else { throw new Exception(response.Body.Error.Detail); }
                }

            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                return new ApiResponse<DeleteSwaasVirtualNetworkResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_DELETEVIRTUALNETWORK.AddPar(new string[] { request.VirtualNetworkId, request.Id.ToString() }))
                {
                    ResultCode = MapToCloudDcsMessageCode(ex.Message),
                    ExceptionMessage = ex.ToString(),
                    Success = false

                };
            }
            return response;
        }

        #endregion

        #region Collegamenti

        //route: CloudDcsSWAAS/GetVirtualNetworksResources
        [HttpGet]
        public ApiResponse<List<CloudDcsSWAASResourceDetails>> GetVirtualNetworksResources(int id)
        {
            var response = new ApiResponse<List<CloudDcsSWAASResourceDetails>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(id, DTO.Enums.MyDatacenterModuleType.Switch);
                var res = readModel.GetSWAASVirtualNetworksResources(id);
                response.Body = readModel.SwaasResourceMapping(res);
                if (res != null)
                {

                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CloudDcsSWAASResourceDetails>>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_GETALLRESOURCES.AddPar(id.ToString()))
                {
                    //ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        //route: CloudDcsSWAAS/PostCreateVirtualNetworkResource
        [HttpPost]
        public ApiResponse<PostSwaasVirtualNetworkResourceResponse> PostCreateVirtualNetworkResource([FromBody] CloudDcsSwaasCreateVirtualNetworkResource request)
        {
            string swaasUsername = string.Empty;
            string switchName = string.Empty;
            var response = new ApiResponse<PostSwaasVirtualNetworkResourceResponse>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Switch);

                MyDatacenterSWAASPostVirtualNetworkResource par = request.ToMyDatacenterParameter();

                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetworkResource, PostSwaasVirtualNetworkResourceResponse>(
                                                            par, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetworkResource", false);

                response = new ApiResponse<PostSwaasVirtualNetworkResourceResponse>(workflowResult);
                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new PostSwaasVirtualNetworkResourceResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else
                    {
                        if (response.Body.Error.Status == 423)
                        {
                            return new ApiResponse<PostSwaasVirtualNetworkResourceResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKLOCKED.AddPar(new string[] { request.VirtualNetworkId, request.Id.ToString() }))
                            {
                                ExceptionMessage = response.Body.Error.Detail.ToString(),
                                Success = false
                            };
                        }
                        throw new Exception(response.Body.Error.Detail);
                    }

                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                return new ApiResponse<PostSwaasVirtualNetworkResourceResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORKRESOURCE.AddPar(new string[] { switchName, request.VirtualNetworkId, request.Id.ToString(), request.ServiceToConnect.Id.ToString() }))
                {
                    ResultCode = MapToCloudDcsMessageCode(ex.Message),
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }

            return response;
        }

        //route: CloudDcsSWAAS/PostDeleteVirtualNetworkResource
        [HttpPost]
        public ApiResponse<DeleteSwaasVirtualNetworkResourceResponse> PostDeleteVirtualNetworkResource([FromBody] CloudDcsSwaasDeleteVirtualNetworkResource request)
        {
            var response = new ApiResponse<DeleteSwaasVirtualNetworkResourceResponse>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Switch);
                
                var model = new MyDatacenterSWAASDeleteResourceParameter() { 
                    IdSwitch = request.Id, 
                    IdVirtualNetwork = request.VirtualNetworkId, 
                    IdResource = request.ResourceId
                };

                var workflowResult = ExecuteWorkflowEx <MyDatacenterSWAASDeleteResourceParameter, DeleteSwaasVirtualNetworkResourceResponse>(
                model, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASDeleteVirtualNetworkResource", false);

                response = new ApiResponse<DeleteSwaasVirtualNetworkResourceResponse>(workflowResult);

                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new DeleteSwaasVirtualNetworkResourceResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else
                    {
                        if (response.Body.Error.Status == 423)
                        {
                            return new ApiResponse<DeleteSwaasVirtualNetworkResourceResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKLOCKED.AddPar(new string[] { request.VirtualNetworkId, request.Id.ToString() }))
                            {
                                ExceptionMessage = response.Body.Error.Detail.ToString(),
                                Success = false
                            };
                        }
                        throw new Exception(response.Body.Error.Detail);

                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                return new ApiResponse<DeleteSwaasVirtualNetworkResourceResponse>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_DELETEVIRTUALNETWORKRESOURCE.AddPar(new string[] { request.ResourceId, request.VirtualNetworkId, request.Id.ToString() }))
                {
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        #endregion

        #region UTILITIES

        [HttpGet]
        public ApiResponse<List<CloudDcsServicesWithRegion>> GetServicesWithRegions()
        {
            var response = new ApiResponse<List<CloudDcsServicesWithRegion>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                List<CloudDcsServicesWithRegion> result = readModel.GetCloudDcsServicesWithRegion(true);
                
                response.Body = result;
                if (result != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CloudDcsServicesWithRegion>>(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_GETSERVICESWITHREGION.AddPar(UserContext.IDLoginTechnorail))
                {
                    ResultCode = MapToCloudDcsMessageCode(ex.Message),
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<CloudDcsSWAASRegion>> GetRegions()
        {

            List<CloudDcsSWAASRegion> regions = new List<CloudDcsSWAASRegion>() {
                new CloudDcsSWAASRegion("IT1-IT2", "Arezzo"),
                new CloudDcsSWAASRegion("IT3", "Ponte San Pietro")
            };

            var response = new ApiResponse<List<CloudDcsSWAASRegion>>
            {
                Success = true,
                Body = regions
            };

            return response;
        }

        #endregion

        /*** This function remaps the old error code to new CloudDcs error codes, which are bounded to the new nomenclature used in front end by CMP
         When deprecating Customer Area, we can remove this function and replace the old error with the new ones in all the SWAAS code.
         We can also remove the catch WorkflowOperationException in this file. ***/
        private string MapToCloudDcsMessageCode(string messageCodeMyDC)
        {
            string result = messageCodeMyDC;
            
            if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SERVICE_INACTIVE.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_FRIENDLYNAME_LENGTH.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_FRIENDLYNAME_LENGTH.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_GETVIRTUALNETWORKS.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_GETVIRTUALNETWORKS.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_NOTSWAAS.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_NOTSWAAS.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKNOTEXISTS.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_FRIENDLYNAME_ALREADYUSED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_FRIENDLYNAME_ALREADYUSED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_MAXAVAILABILITYREACHED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_MAXAVAILABILITYREACHED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_SWAAS_PODFAILS.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_PODFAILS.Code;
            }

            return result;
        }

    }
}