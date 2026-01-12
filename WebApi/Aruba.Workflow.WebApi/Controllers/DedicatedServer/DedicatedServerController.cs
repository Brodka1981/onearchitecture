using System.Collections.Generic;
using System.Configuration;
using System.Net.Http.Headers;
using System.Web.Http;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.WebApi.Managers;
using ReadModel = Aruba.Business.ReadModel;
using System;

namespace Aruba.Workflow.WebApi.Controllers.DedicatedServer
{
    public class DedicatedServerController : ApiControllerBase
    {
        /// <summary>
        /// Gets the dedicated servers.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns></returns>
        public ApiResponse<ReadModel.DedicatedServerInfoResult> GetDedicatedServers(int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(apiRequest.CompanyID);

                response.Body = readModel.GetListDedicatedServer(apiRequest.ContextUsername, null, null, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.DedicatedServerInfoResult>(
                        MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETDEDICATEDSERVERS_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        /// <summary>
        /// Gets the housing servers.
        /// </summary>
        /// <returns></returns>
        public ApiResponse<ReadModel.HousingServerInfoResult> GetHousingServers(int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.HousingServerInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings["ArubaTechnorail"];
                var readModel = new TECHNO_SERV_ReadModelInterface(apiRequest.CompanyID);

                response.Body = readModel.GetHousingServerList(apiRequest.ContextUsername, null, null, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.HousingServerInfoResult>(
                        MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETHOUSINGSERVERS_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        /// <summary>
        /// Gets the virtual servers.
        /// </summary>
        /// <returns></returns>
        public ApiResponse<ReadModel.VPSInfoResult> GetVirtualServers(int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.VPSInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(apiRequest.CompanyID);

                response.Body = readModel.GetVPSList(apiRequest.ContextUsername, null, null, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.VPSInfoResult>(
                        MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETVIRTUALSERVERS_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        public ApiResponse<List<ReadModel.ServerDetailInfo>> GetServerDetail(int? serverID, string description)
        {
            var apiRequest = Helper.GetApiRequest();
            var response = new ApiResponse<List<ReadModel.ServerDetailInfo>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(apiRequest.CompanyID);

                response.Body = readModel.GetServerDetail(serverID, description);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.ServerDetailInfo>>(
                    MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.Message
                };
            }



            return response;
        }
    }
}
