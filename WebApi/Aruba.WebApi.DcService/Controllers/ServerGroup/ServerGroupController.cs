using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers.ServerGroup
{
    public class ServerGroupController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ServerRenewableInfo> GetIsRenewable(int serverGroupID)
        {
            return new ApiResponse<ReadModel.ServerRenewableInfo>
            {
                Success = true,
                Body = new ReadModel.ServerRenewableInfo
                {
                    IsRenewable = true
                }
            };
            //var response = new ApiResponse<ReadModel.ServerRenewableInfo>
            //{
            //    Success = false
            //};

            //try
            //{
            //    var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            //    var results = readModel.IsRenewable(serverGroupID, ServiceTypes.ServerGroup);

            //    if (!results.ServerID.HasValue || IsCustomer && (!results.CustomerID.HasValue || !UserContext.IDAnagraficaTechnorail.HasValue || results.CustomerID.Value != UserContext.IDAnagraficaTechnorail.Value))
            //        return new ApiResponse<ReadModel.ServerRenewableInfo>(MessageCodesDedicatedServer.VLD_DC_SERVICES_IS_RENEWABLE_INVALID_SERVER);

            //    response.Success = true;
            //    response.Body = readModel.TranslateIsRenewableResult(results);
            //}
            //catch (Exception ex)
            //{
            //    return new ApiResponse<ReadModel.ServerRenewableInfo>(MessageCodesDedicatedServer.ERR_DC_SERVICES_IS_RENEWABLE_KO)
            //    {
            //        ExceptionMessage = ex.ToString()
            //    };
            //}

            //return response;
        }

        public ApiResponse<ReadModel.ServerGroupInfoResult> GetGroups(string serverName = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.ServerGroupInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetListServerGroup(UserContext.IDAnagraficaTechnorail, serverName, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.ServerGroupInfoResult>(MessageCodesServerGroup.ERR_SERVERGROUP_GETSERVERGROUPS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.ServerInfoResult> GetServers(int serverGroupID, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.ServerInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetListServer(serverGroupID, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.ServerInfoResult>(MessageCodesServerGroup.ERR_SERVERGROUP_GETSERVERGROUPS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.ServerGroupDetailsInfo> GetDetails(int serverGroupID)
        {
            var response = new ApiResponse<ReadModel.ServerGroupDetailsInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var result = readModel.GetServerGroupDetails(serverGroupID, IsCustomer ? UserContext.IDAnagraficaTechnorail : null);
                if (result == null)
                {
                    response.SetMessageCode(MessageCodesServerGroup.ERR_SERVERGROUP_GETSERVERGROUPDETAIL_INACTIVE.AddPar(serverGroupID));
                }
                else
                {
                    response.Success = true;
                    response.Body = result;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.ServerGroupDetailsInfo>(MessageCodesServerGroup.ERR_SERVERGROUP_GETSERVERGROUPDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}