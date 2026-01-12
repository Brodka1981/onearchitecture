using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.WebApi.Connectivity.Controllers.VPS
{
    public class VpsController : ApiControllerBase
    {
        public ApiResponse<ServerRenewableInfo> GetIsRenewable(int serverId)
        {
            return new ApiResponse<ServerRenewableInfo>
            {
                Success = true,
                Body = new ServerRenewableInfo
                {
                    IsRenewable = true
                }
            };
            //var response = new ApiResponse<ServerRenewableInfo>
            //{
            //    Success = false
            //};

            //try
            //{
            //    var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            //    var results = readModel.IsRenewable(serverId, ServiceTypes.Vps);

            //    if (!results.ServerID.HasValue || IsCustomer && (!results.CustomerID.HasValue || !UserContext.IDAnagraficaTechnorail.HasValue || results.CustomerID.Value != UserContext.IDAnagraficaTechnorail.Value))
            //        return new ApiResponse<ServerRenewableInfo>(MessageCodesDedicatedServer.VLD_DC_SERVICES_IS_RENEWABLE_INVALID_SERVER);

            //    response.Success = true;
            //    response.Body = readModel.TranslateIsRenewableResult(results);
            //}
            //catch (Exception ex)
            //{
            //    return new ApiResponse<ServerRenewableInfo>(MessageCodesDedicatedServer.ERR_DC_SERVICES_IS_RENEWABLE_KO)
            //    {
            //        ExceptionMessage = ex.ToString()
            //    };
            //}

            //return response;
        }

        public ApiResponse<VpsListResult> GetServers(string serverName = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<VpsListResult>();

            try
            {
                var readInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readInterface.GetListVpsServer(UserContext.UserName, serverName, sortBy, sortMode, currentPage, pageSize);

                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<VpsListResult>(MessageCodesVpsServer.ERR_VPS_SERVER_GETSERVERS) { ExceptionMessage = ex.ToString() };
            }

            return response;
        }

        public ApiResponse<VpsDetailsInfo> GetServerDetails(int serverId)
        {
            var response = new ApiResponse<VpsDetailsInfo>();

            try
            {
                var readInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readInterface.GetVpsServerDetails(serverId, UserContext.IDAnagraficaTechnorail.GetValueOrDefault());

                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<VpsDetailsInfo>(MessageCodesVpsServer.ERR_VPS_SERVER_GETSERVERS) { ExceptionMessage = ex.ToString() };
            }

            return response;
        }
    }
}
