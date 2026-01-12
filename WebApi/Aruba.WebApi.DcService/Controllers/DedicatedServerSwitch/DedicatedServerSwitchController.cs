using Aruba.Business.DTO;
using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers
{
    public class DedicatedServerSwitchController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerSwitchDetailsInfo> GetSwitchDetail(int idSwitch)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerSwitchDetailsInfo>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idSwitch, ReadModel.Enums.MyDatacenterModuleType.Switch, UserContext.IDLoginTechnorail.Value);
                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerSwitchDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var switchDetails = readModel.GetDedicatedServerSwitchDetails(idSwitch);
                switchDetails.MonthlyUnitPrice = readModel.CalculateServicePrice(idSwitch, ReadModel.Enums.MyDatacenterModuleType.Switch, 1);

                if (switchDetails == null)
                {
                    return new ApiResponse<ReadModel.DedicatedServerSwitchDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(idSwitch, ReadModel.Enums.MyDatacenterModuleType.Switch));
                }

                response.Body = switchDetails;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerSwitchDetailsInfo>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        #region VIRTUAL NETWORK
        [HttpGet]
        public ApiResponse<List<SDNVirtualNetworkResponse>> GetSWAASVirtualNetworks(int idSwitch)
        {
            var response = new ApiResponse<List<SDNVirtualNetworkResponse>>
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
                string swaasUsername = readModel.MyDatacenter_UserIsSwitchOwner(idSwitch, true, true).SwaasUsername;
                var body = readModel.GetSWAASVirtualNetworks(swaasUsername);
                response.Body = body;
                if (body != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<SDNVirtualNetworkResponse>>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_GETVIRTUALNETWORKS.AddPar(idSwitch.ToString()))
                {
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        //[HttpGet]
        //public ApiResponse<SDNVirtualNetworkDetailsResponse> GetSWAASVirtualNetwork(int idSwitch, string idVirtualNetwork)
        //{
        //    var response = new ApiResponse<SDNVirtualNetworkDetailsResponse>
        //    {
        //        Success = false
        //    };

        //    var apiRequest = Helper.GetApiRequest();
        //    if (apiRequest == null)
        //    {
        //        return response;
        //    }

        //    try
        //    {
        //        var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
        //        readModel.UserIsSwitchOwner(idSwitch, true, true);

        //        var body = readModel.GetSWAASVirtualNetwork(idSwitch, idVirtualNetwork);
        //        response.Body = body;
        //        if (body != null)
        //        {
        //            response.Success = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ApiResponse<SDNVirtualNetworkDetailsResponse>(MessageCodesMyDatacenter.ERR_DCSERVICE_SWAAS_GETVIRTUALNETWORK.AddPar(new string[] { idVirtualNetwork, idSwitch.ToString() }))
        //        {
        //            ExceptionMessage = ex.ToString()
        //        };
        //    }
        //    return response;
        //}

        [HttpPost]
        public ApiResponse<PostSwaasVirtualNetworkResponse> PostSwaasNewVirtualNetwork([FromBody] MyDatacenterSWAASPostVirtualNetwork virtualNetwork)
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


            if(virtualNetwork.FriendlyName.Length > 40)
            {
                return new ApiResponse<PostSwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_POSTVIRTUALNETWORK.AddPar(new string[] { virtualNetwork.FriendlyName, virtualNetwork.IdSwitch.ToString() }))
                {
                    ExceptionMessage = $"Error when trying to create virtual network '{virtualNetwork.FriendlyName}' from switch: {virtualNetwork.IdSwitch.ToString()} friendlyName too long",
                };
                //update with new code below
                //return new ApiResponse<PostSwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORK_MAXLENGTH.AddPar(new string[] { virtualNetwork.FriendlyName, virtualNetwork.IdSwitch.ToString() }));
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                string swaasUsername = readModel.MyDatacenter_UserIsSwitchOwner(virtualNetwork.IdSwitch, true, true).SwaasUsername;
                virtualNetwork.Region = string.IsNullOrEmpty(virtualNetwork.Region) ? "IT1-IT2" : virtualNetwork.Region;
                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetwork, PostSwaasVirtualNetworkResponse>(
                    virtualNetwork, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetwork", false);

                response = new ApiResponse<PostSwaasVirtualNetworkResponse>(workflowResult);
                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new PostSwaasVirtualNetworkResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else { 
                        throw new Exception(response.Body.Error.Detail); 
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<PostSwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_POSTVIRTUALNETWORK.AddPar(new string[] { virtualNetwork.FriendlyName, virtualNetwork.IdSwitch.ToString() }))
                {
                    ResultCode = ex.Message,
                    ExceptionMessage = ex.Message.ToString(),
                    Success = false
                };
              
            }
            return response;
        }

        [HttpPut]
        public ApiResponse<PutSwaasVirtualNetworkFriendlyNameResponse> PutSwaasVirtualNetworkFriendlyName([FromBody] MyDatacenterSWAASPutVirtualNetworkFriendlyName friendlyName)
        {
            var response = new ApiResponse<ReadModel.SDN.PutSwaasVirtualNetworkFriendlyNameResponse>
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
                string swaasUsername = readModel.MyDatacenter_UserIsSwitchOwner(friendlyName.IdSwitch, true, true).SwaasUsername;
                //friendlyName.SwaasUserName = swaasUsername;
                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPutVirtualNetworkFriendlyName, ReadModel.SDN.PutSwaasVirtualNetworkFriendlyNameResponse>(
                friendlyName, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASUpdateVirtualNetworkFriendlyName", false);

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
            catch (Exception ex)
            {
                return new ApiResponse<PutSwaasVirtualNetworkFriendlyNameResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_UPDATEVIRTUALNETWORK_FRIENDLYNAME.AddPar(new string[] { friendlyName.IdVirtualNetwork, friendlyName.FriendlyName, friendlyName.IdSwitch.ToString() }))
                {
                    ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        [HttpDelete]
        public ApiResponse<DeleteSwaasVirtualNetworkResponse> DeleteSwaasVirtualNetwork(int idSwitch, string idVirtualNetwork)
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
                string swaasUsername = readModel.MyDatacenter_UserIsSwitchOwner(idSwitch, true, true).SwaasUsername;
                var model = new MyDatacenterSWAASDeleteVirtualNetworkParameter() { IdSwitch = idSwitch, IdVirtualNetwork = idVirtualNetwork };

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
            catch (Exception ex)
            {
                return new ApiResponse<DeleteSwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORK.AddPar(new string[] { idVirtualNetwork, idSwitch.ToString() }))
                {
                    ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false

                };
            }
            return response;
        }

        #endregion

        #region retry
        //currently not required in FE and not mapped in ArubaReg.
        //[HttpPut]
        //public ApiResponse<RetrySwaasVirtualNetworkResponse> RetrySwaasVirtualNetwork([FromBody] MyDatacenterSwaasRetryVirtualNetwork resourceInfo)
        //{
        //    var response = new ApiResponse<RetrySwaasVirtualNetworkResponse>
        //    {
        //        Success = false
        //    };

        //    var apiRequest = Helper.GetApiRequest();
        //    if (apiRequest == null)
        //    {
        //        return response;
        //    }

        //    try
        //    {
        //        //retrieve vn infos
        //        var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
        //        var sw = readModel.GetDedicatedServerSwitchDetails(resourceInfo.IdSwitch);
        //        if (sw == null)
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { resourceInfo.IdSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }).Code);
        //        }
        //        var vn = readModel.GetSWAASVirtualNetwork(sw.SwaasUsername, resourceInfo.IdVirtualNetwork);
        //        if (vn == null || vn.Network.Status != SDNVirtualNetworkStatus.ActivationFailed)//retry only to the failed 
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }).Code);
        //        }
        //        //DELETE VN
        //        var model = new SDNDeleteVirtualNetworkResource() { IdSwitch = resourceInfo.IdSwitch, IdVirtualNetwork = resourceInfo.IdVirtualNetwork, SwaasUserName = sw.SwaasUsername };

        //        var workflowDeleteResult = ExecuteWorkflowEx<SDNDeleteVirtualNetworkResource, DeleteSwaasVirtualNetworkResponse>(
        //       model, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASDeleteVirtualNetwork", false);

        //        if (workflowDeleteResult.Success && workflowDeleteResult.Body != null)
        //        {
        //            //err deleting
        //            var bodyDelete = workflowDeleteResult.Body;
        //            response.Body = new RetrySwaasVirtualNetworkResponse() { Error = bodyDelete.Error, OperationId = bodyDelete.OperationId };
        //            if (!string.IsNullOrEmpty(bodyDelete.OperationId.OperationId))
        //            {
        //                response.Success = true;
        //            }
        //            else
        //            {
        //                return new ApiResponse<RetrySwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORK.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }))
        //                {
        //                    ExceptionMessage = string.IsNullOrEmpty(response.Body.Error.ErrorInfo) ? response.Body.Error.Detail : response.Body.Error.ErrorInfo
        //                };
        //            }

        //            //POST VN
        //            MyDatacenterSWAASPostVirtualNetwork virtualNetwork = new MyDatacenterSWAASPostVirtualNetwork()
        //            {
        //                IdSwitch = resourceInfo.IdSwitch,
        //                FriendlyName = vn.Network.FriendlyName,
        //                Region = vn.Network.Region
        //            };
        //            var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetwork, PostSwaasVirtualNetworkResponse>(
        //            virtualNetwork, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetwork", false);
        //            if (workflowResult.Success && workflowResult.Body != null)
        //            {
        //                if (workflowResult.Success && workflowResult.Body != null)
        //                {
        //                    var body = workflowResult.Body;
        //                    response.Body = new RetrySwaasVirtualNetworkResponse() { Error = body.Error, OperationId = body.OperationId };
        //                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
        //                    {
        //                        response.Success = true;
        //                    }
        //                    else { throw new Exception(response.Body.Error.Detail); }
        //                }
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return new ApiResponse<RetrySwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYFAILED.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }))//TO DO 00 ALESSANDRO CENS NEW ERR_MYDC
        //        {
        //            ResultCode = ex.Message,
        //            ExceptionMessage = ex.ToString()
        //        };
        //    }
        //    return response;
        //}

        #endregion

        #region COLLEGAMENTI-RESOURCES
        [HttpGet]
        public ApiResponse<List<SDNResourceDetailsResponse>> GetSWAASVirtualNetworksResources(int idSwitch)
        {
            var response = new ApiResponse<List<SDNResourceDetailsResponse>>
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
                var body = readModel.GetSWAASVirtualNetworksResources(idSwitch);
                response.Body = body;
                if (body != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<SDNResourceDetailsResponse>>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_GETALLRESOURCES.AddPar(idSwitch.ToString()))
                {
                    //ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        [HttpPost]
        public ApiResponse<PostSwaasVirtualNetworkResourceResponse> PostSwaasNewVirtualNetworkResource([FromBody] MyDatacenterSWAASPostVirtualNetworkResource virtualNetworkResource)
        {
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
                var switch_detail = readModel.MyDatacenter_UserIsSwitchOwner(virtualNetworkResource.IdSwitch, true, true);
                //string swaasUsername = switch_detail.SwaasUsername;
                switchName = switch_detail.Name;
                //virtualNetworkResource.ResourceName = switchName;
                //virtualNetworkResource.SwaasUserName = swaasUsername;

                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetworkResource, PostSwaasVirtualNetworkResourceResponse>(
                virtualNetworkResource, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetworkResource", false);

                response = new ApiResponse<PostSwaasVirtualNetworkResourceResponse>(workflowResult);
                if (workflowResult.Success && workflowResult.Body != null)
                {
                    var body = workflowResult.Body;
                    response.Body = new PostSwaasVirtualNetworkResourceResponse() { Error = body.Error, OperationId = body.OperationId };
                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
                    {
                        response.Success = true;
                    }
                    else {
                        if (response.Body.Error.Status == 423)
                        {
                            return new ApiResponse<PostSwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKLOCKED.AddPar(new string[] { virtualNetworkResource.IdVirtualNetwork, virtualNetworkResource.IdSwitch.ToString() }))
                            {
                                ExceptionMessage = response.Body.Error.Detail.ToString(),
                                Success = false
                            };
                        }
                        throw new Exception(response.Body.Error.Detail); }

                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<PostSwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_POSTVIRTUALNETWORKRESOURCE.AddPar(new string[] { switchName, virtualNetworkResource.IdVirtualNetwork, virtualNetworkResource.IdSwitch.ToString(), virtualNetworkResource.IdServizio.ToString() }))
                {
                    ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        [HttpDelete]
        public ApiResponse<DeleteSwaasVirtualNetworkResourceResponse> DeleteSwaasVirtualNetworkResource(int idSwitch, string idVirtualNetwork, string idResource)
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
                string swaasUsername = readModel.MyDatacenter_UserIsSwitchOwner(idSwitch, true, true).SwaasUsername;
                var model = new MyDatacenterSWAASDeleteResourceParameter() { 
                    IdSwitch = idSwitch, 
                    IdVirtualNetwork = idVirtualNetwork, 
                    IdResource = idResource 
                };

                var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASDeleteResourceParameter, DeleteSwaasVirtualNetworkResourceResponse>(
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
                    else { 
                        if(response.Body.Error.Status == 423)
                        {
                            return new ApiResponse<DeleteSwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKLOCKED.AddPar(new string[] { idVirtualNetwork, idSwitch.ToString() }))
                            {
                                ExceptionMessage = response.Body.Error.Detail.ToString(),
                                Success = false
                            };
                        }
                        throw new Exception(response.Body.Error.Detail); 
                    
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<DeleteSwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORKRESOURCE.AddPar(new string[] { idResource, idVirtualNetwork, idSwitch.ToString() }))
                {
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        #endregion

        #region retry
        //currently not required in FE and not mapped in ArubaReg.
        //[HttpPut]
        //public ApiResponse<RetrySwaasVirtualNetworkResourceResponse> RetrySwaasVirtualNetworkResource([FromBody] MyDatacenterSwaasRetryVirtualNetworkResource resourceInfo)
        //{
        //    var response = new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>
        //    {
        //        Success = false
        //    };
        //    var apiRequest = Helper.GetApiRequest();
        //    if (apiRequest == null)
        //    {
        //        return response;
        //    }

        //    try
        //    {
        //        //retrieve vn infos
        //        var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
        //        var sw = readModel.GetDedicatedServerSwitchDetails(resourceInfo.IdSwitch);
        //        if (sw == null)
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { resourceInfo.IdSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }).Code);
        //        }
        //        var vn = readModel.GetSWAASVirtualNetwork(sw.SwaasUsername, resourceInfo.IdVirtualNetwork);
        //        if (vn == null || vn.Network.Status != SDNVirtualNetworkStatus.Active)//retry only to the failed 
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }).Code);
        //        }
        //        var res = vn.Resources.FirstOrDefault(x => x.ResourceId.Equals(resourceInfo.IdResource));
        //        if (res == null || res.Status != SDNResourceStatus.ActivationFailed)
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKRESOURCENOTEXISTS.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), resourceInfo.IdResource }).Code);
        //        }
        //        //DELETE VN
        //        var model = new SDNDeleteResource() { IdSwitch = resourceInfo.IdSwitch, IdVirtualNetwork = resourceInfo.IdVirtualNetwork, IdResource = resourceInfo.IdResource, SwaasUserName = sw.SwaasUsername };
        //        var workflowDeleteResult = ExecuteWorkflowEx<SDNDeleteResource, DeleteSwaasVirtualNetworkResourceResponse>(
        //        model, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASDeleteVirtualNetworkResource", false);

        //        if (workflowDeleteResult.Success && workflowDeleteResult.Body != null)
        //        {

        //            //err deleting
        //            var bodyDelete = workflowDeleteResult.Body;
        //            response.Body = new RetrySwaasVirtualNetworkResourceResponse() { Error = bodyDelete.Error, OperationId = bodyDelete.OperationId };
        //            if (!string.IsNullOrEmpty(bodyDelete.OperationId.OperationId))
        //            {
        //                //response.Success = true;
        //            }
        //            else
        //            {
        //                return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORKRESOURCE
        //                    .AddPar(new string[] { resourceInfo.IdResource, resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }))
        //                {
        //                    ExceptionMessage = string.IsNullOrEmpty(response.Body.Error.ErrorInfo) ? response.Body.Error.Detail : response.Body.Error.ErrorInfo
        //                };
        //            }

        //            //POST VN
        //            MyDatacenterSWAASPostVirtualNetwork virtualNetwork = new MyDatacenterSWAASPostVirtualNetwork()
        //            {
        //                IdSwitch = resourceInfo.IdSwitch,
        //                FriendlyName = vn.Network.FriendlyName,
        //                Region = vn.Network.Region
        //            };
        //            MyDatacenterSWAASPostVirtualNetworkResource postSwaasVirtualnetworkResource = new MyDatacenterSWAASPostVirtualNetworkResource()
        //            {
        //                IdSwitch = resourceInfo.IdSwitch,
        //                ResourceName = res.ResourceName,
        //                IdVirtualNetwork = resourceInfo.IdVirtualNetwork,
        //                SwaasUserName = sw.SwaasUsername,
        //                IdServerDedicato = 0,
        //                POD = res.ResourcePod
        //            };
        //            var workflowCreateResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetworkResource, PostSwaasVirtualNetworkResourceResponse>(
        //            postSwaasVirtualnetworkResource, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetworkResource", false);

        //                if (workflowCreateResult.Success && workflowCreateResult.Body != null)
        //                {
        //                    var body = workflowCreateResult.Body;
        //                    response.Body = new RetrySwaasVirtualNetworkResourceResponse() { Error = body.Error, OperationId = body.OperationId };
        //                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
        //                    {
        //                        response.Success = true;
        //                    }
        //                    else {
        //                        return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYRESOURCEFAILEDTOCREATE
        //                            .AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), res.ResourceName }));
        //                    }
        //                }
        //                else
        //                {
        //                    return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYRESOURCEFAILEDTOCREATE
        //                        .AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), res.ResourceName }));

        //                }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYRESOURCEFAILED
        //            .AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), resourceInfo.IdResource }))
        //        {
        //            ResultCode = ex.Message,
        //            ExceptionMessage = ex.ToString()
        //        };
        //    }
        //    return response;
        //}

        #endregion

        #region ADMIN INTRANET
        [HttpGet]
        public ApiResponse<List<SDNVirtualNetworkResponse>> GetSwaasVirtualNetworksAdmin(int idSwitch)
        {
            var response = new ApiResponse<List<SDNVirtualNetworkResponse>>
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
                var sw = readModel.GetDedicatedServerSwitchDetails(idSwitch);
                if (sw == null)
                {
                    throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { idSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }).Code);
                }
                var swaasUsername = sw.SwaasUsername;
                var body = readModel.GetSWAASVirtualNetworks(swaasUsername);
                response.Body = body;
                if (body != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<SDNVirtualNetworkResponse>>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_GETVIRTUALNETWORKS.AddPar(idSwitch.ToString()))
                {
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<SDNResourceDetailsResponse>> GetSWAASVirtualNetworksResourcesAdmin(int idSwitch)
        {
            var response = new ApiResponse<List<SDNResourceDetailsResponse>>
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
                var sw = readModel.GetDedicatedServerSwitchDetails(idSwitch);
                if (sw == null)
                {
                    throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { idSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }).Code);
                }
                var body = readModel.GetSWAASVirtualNetworksResources(idSwitch);
                response.Body = body;
                if (body != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<SDNResourceDetailsResponse>>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_GETALLRESOURCES.AddPar(idSwitch.ToString()))
                {
                    // ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }
        #endregion
        
        #region retry
        //currently not required in Intranet and not mapped in ArubaReg.
        //[HttpPut]
        //public ApiResponse<RetrySwaasVirtualNetworkResponse> RetrySwaasVirtualNetworkAdmin([FromBody] MyDatacenterSwaasRetryVirtualNetwork resourceInfo)
        //{
        //    var response = new ApiResponse<RetrySwaasVirtualNetworkResponse>
        //    {
        //        Success = false
        //    };

        //    var apiRequest = Helper.GetApiRequest();
        //    if (apiRequest == null)
        //    {
        //        return response;
        //    }

        //    try
        //    {
        //        //retrieve vn infos
        //        var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
        //        var sw = readModel.GetDedicatedServerSwitchDetails(resourceInfo.IdSwitch);
        //        if (sw == null)
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { resourceInfo.IdSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }).Code);
        //        }
        //        var vn = readModel.GetSWAASVirtualNetwork(sw.SwaasUsername, resourceInfo.IdVirtualNetwork);
        //        if (vn == null || vn.Network.Status != SDNVirtualNetworkStatus.ActivationFailed)//retry only to the failed 
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }).Code);
        //        }
        //        //DELETE VN
        //        var model = new SDNDeleteVirtualNetworkResource() { IdSwitch = resourceInfo.IdSwitch, IdVirtualNetwork = resourceInfo.IdVirtualNetwork, SwaasUserName = sw.SwaasUsername };

        //        var workflowDeleteResult = ExecuteWorkflowEx<SDNDeleteVirtualNetworkResource, DeleteSwaasVirtualNetworkResponse>(
        //       model, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASDeleteVirtualNetwork", false);

        //        if (workflowDeleteResult.Success && workflowDeleteResult.Body != null)
        //        {
        //            //err deleting
        //            var bodyDelete = workflowDeleteResult.Body;
        //            response.Body = new RetrySwaasVirtualNetworkResponse() { Error = bodyDelete.Error, OperationId = bodyDelete.OperationId };
        //            if (!string.IsNullOrEmpty(bodyDelete.OperationId.OperationId))
        //            {
        //                //response.Success = true;
        //            }
        //            else
        //            {
        //                return new ApiResponse<RetrySwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORK.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }))
        //                {
        //                    ExceptionMessage = string.IsNullOrEmpty(response.Body.Error.ErrorInfo) ? response.Body.Error.Detail : response.Body.Error.ErrorInfo
        //                };
        //            }

        //            //POST VN
        //            MyDatacenterSWAASPostVirtualNetwork virtualNetwork = new MyDatacenterSWAASPostVirtualNetwork()
        //            {
        //                IdSwitch = resourceInfo.IdSwitch,
        //                FriendlyName = vn.Network.FriendlyName,
        //                Region = vn.Network.Region
        //            };
        //            var workflowResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetwork, PostSwaasVirtualNetworkResponse>(
        //            virtualNetwork, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetwork", false);
        //            if (workflowResult.Success && workflowResult.Body != null)
        //            {
        //                if (workflowResult.Success && workflowResult.Body != null)
        //                {
        //                    var body = workflowResult.Body;
        //                    response.Body = new RetrySwaasVirtualNetworkResponse() { Error = body.Error, OperationId = body.OperationId };
        //                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
        //                    {
        //                        response.Success = true;
        //                    }
        //                    else { throw new Exception(response.Body.Error.Detail); }
        //                }
        //            }
        //        }//

        //    }
        //    catch (Exception ex)
        //    {
        //        return new ApiResponse<RetrySwaasVirtualNetworkResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYFAILED.AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }))//TO DO 00 ALESSANDRO CENS NEW ERR_MYDC
        //        {
        //            ResultCode = ex.Message,
        //            ExceptionMessage = ex.ToString()
        //        };
        //    }
        //    return response;
        //}

    
        //[HttpPut]
        //public ApiResponse<RetrySwaasVirtualNetworkResourceResponse> RetrySwaasVirtualNetworkResourceAdmin([FromBody] MyDatacenterSwaasRetryVirtualNetworkResource resourceInfo)
        //{
        //    var response = new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>
        //    {
        //        Success = false
        //    };
        //    var apiRequest = Helper.GetApiRequest();
        //    if (apiRequest == null)
        //    {
        //        return response;
        //    }

        //    try
        //    {
        //        //retrieve vn infos
        //        var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
        //        var sw = readModel.GetDedicatedServerSwitchDetails(resourceInfo.IdSwitch);
        //        if (sw == null)
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE
        //                .AddPar(new string[] { resourceInfo.IdSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }).Code);
        //        }
        //        var vn = readModel.GetSWAASVirtualNetwork(sw.SwaasUsername, resourceInfo.IdVirtualNetwork);
        //        if (vn == null || vn.Network.Status != SDNVirtualNetworkStatus.Active)//retry only to the failed 
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS
        //                .AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }).Code);
        //        }
        //        var res = vn.Resources.FirstOrDefault(x => x.ResourceId.Equals(resourceInfo.IdResource));
        //        if (res == null || res.Status != SDNResourceStatus.ActivationFailed)
        //        {
        //            throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKRESOURCENOTEXISTS
        //                .AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), resourceInfo.IdResource }).Code);
        //        }
        //        //DELETE VN
        //        var model = new SDNDeleteResource() { IdSwitch = resourceInfo.IdSwitch, IdVirtualNetwork = resourceInfo.IdVirtualNetwork, IdResource = resourceInfo.IdResource, SwaasUserName = sw.SwaasUsername };
        //        var workflowDeleteResult = ExecuteWorkflowEx<SDNDeleteResource, DeleteSwaasVirtualNetworkResourceResponse>(
        //        model, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASDeleteVirtualNetworkResource", false);

        //        if (workflowDeleteResult.Success && workflowDeleteResult.Body != null)
        //        {

        //            //err deleting
        //            var bodyDelete = workflowDeleteResult.Body;
        //            response.Body = new RetrySwaasVirtualNetworkResourceResponse() { Error = bodyDelete.Error, OperationId = bodyDelete.OperationId };
        //            if (!string.IsNullOrEmpty(bodyDelete.OperationId.OperationId))
        //            {
        //                //response.Success = true;
        //            }
        //            else
        //            {
        //                return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORKRESOURCE
        //                    .AddPar(new string[] { resourceInfo.IdResource, resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString() }))
        //                {
        //                    ExceptionMessage = string.IsNullOrEmpty(response.Body.Error.ErrorInfo) ? response.Body.Error.Detail : response.Body.Error.ErrorInfo
        //                };
        //            }

        //            //POST VN
        //            MyDatacenterSWAASPostVirtualNetwork virtualNetwork = new MyDatacenterSWAASPostVirtualNetwork()
        //            {
        //                IdSwitch = resourceInfo.IdSwitch,
        //                FriendlyName = vn.Network.FriendlyName,
        //                Region = vn.Network.Region
        //            };
        //            MyDatacenterSWAASPostVirtualNetworkResource postSwaasVirtualnetworkResource = new MyDatacenterSWAASPostVirtualNetworkResource()
        //            {
        //                IdSwitch = resourceInfo.IdSwitch,
        //                ResourceName = res.ResourceName,
        //                IdVirtualNetwork = resourceInfo.IdVirtualNetwork,
        //                SwaasUserName = sw.SwaasUsername,
        //                IdServerDedicato = 0,
        //                POD = res.ResourcePod
        //            };
        //            var workflowCreateResult = ExecuteWorkflowEx<MyDatacenterSWAASPostVirtualNetworkResource, PostSwaasVirtualNetworkResourceResponse>(
        //            postSwaasVirtualnetworkResource, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSWAASSaveVirtualNetworkResource", false);
        //                if (workflowCreateResult.Success && workflowCreateResult.Body != null)
        //                {
        //                    var body = workflowCreateResult.Body;
        //                    response.Body = new RetrySwaasVirtualNetworkResourceResponse() { Error = body.Error, OperationId = body.OperationId };
        //                    if (!string.IsNullOrEmpty(body.OperationId.OperationId))
        //                    {
        //                        response.Success = true;
        //                    }
        //                    else
        //                    {

        //                        return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYRESOURCEFAILEDTOCREATE
        //                            .AddPar(new string[] {  resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), res.ResourceName }))
        //                        {
        //                            ExceptionMessage = string.IsNullOrEmpty(response.Body.Error.ErrorInfo) ? response.Body.Error.Detail : response.Body.Error.ErrorInfo
        //                        };
        //                    }
        //                }
        //                else
        //                {
        //                    return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYRESOURCEFAILEDTOCREATE
        //                        .AddPar(new string[] {  resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), res.ResourceName }));
        //                }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ApiResponse<RetrySwaasVirtualNetworkResourceResponse>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RETRYRESOURCEFAILED
        //            .AddPar(new string[] { resourceInfo.IdVirtualNetwork, resourceInfo.IdSwitch.ToString(), resourceInfo.IdResource }))
        //        {
        //            ResultCode = ex.Message,
        //            ExceptionMessage = ex.ToString()

        //        };
        //    }
        //    return response;
        //}
        #endregion

        #region UTILITIES
        [HttpGet]
        public ApiResponse<List<DedicatedServerWithRegionResponse>> GetServicesWithRegions()
        {
            var response = new ApiResponse<List<DedicatedServerWithRegionResponse>>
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
                var servers = readModel.GetDedicatedServerWithRegion(0,true);
                var firewalls = readModel.GetFirewallWithRegion(0, true);
                var body = servers.Union(firewalls).ToList();
                response.Body = body;
                if (body != null)
                {
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<DedicatedServerWithRegionResponse>>(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_GETDEDICATEDSERSVERWITHREGION.AddPar(UserContext.IDLoginTechnorail))
                {
                    ResultCode = ex.Message,
                    ExceptionMessage = ex.ToString(),
                    Success = false
                };
            }
            return response;
        }
        #endregion
    }
}