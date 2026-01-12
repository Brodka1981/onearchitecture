using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web;
using System.Web.Http;

namespace Aruba.WebApi.DcService.Controllers.VDSOpenStack
{
    public class VDSOpenStackController : ApiControllerBase
    {
        /// <summary>
        /// Api to start the server on cloud
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<VDSOpenStackStartServerResult> StartServer([FromBody] VDSOpenStackStartServerParameter param)
        {
            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(param?.ServerId);

                return ExecuteWorkflowEx<VDSOpenStackStartServerParameter, VDSOpenStackStartServerResult>(param, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack.WFVDSOpenStackStartServer", false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<VDSOpenStackStartServerResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_START_SERVER.AddPar(nv(param?.ServerId)))
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Api to shutdown the server on cloud
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<VDSOpenStackStopServerResult> StopServer([FromBody] VDSOpenStackStopServerParameter param)
        {
            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(param?.ServerId);

                return ExecuteWorkflowEx<VDSOpenStackStopServerParameter, VDSOpenStackStopServerResult>(param, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack.WFVDSOpenStackStopServer", false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<VDSOpenStackStopServerResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_STOP_SERVER.AddPar(nv(param?.ServerId)))
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Api to force the server stopping on cloud
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<VDSOpenStackPowerOffServerResult> PowerOffServer([FromBody] VDSOpenStackPowerOffServerParameter param)
        {
            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(param?.ServerId);

                return ExecuteWorkflowEx<VDSOpenStackPowerOffServerParameter, VDSOpenStackPowerOffServerResult>(param, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack.WFVDSOpenStackPowerOffServer", false);
            }
            catch (Exception ex)
            {
                return new ApiResponse<VDSOpenStackPowerOffServerResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_POWEROFF_SERVER.AddPar(nv(param?.ServerId)))
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Api to retrieve server traffic info from cloud
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<VDSOpenStackGetServerNetMetricsResult> GetServerNetMetrics(int serverId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var response = new ApiResponse<VDSOpenStackGetServerNetMetricsResult> {
                Success = false
            };

            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(serverId, startDate, endDate);

                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var netMetrics = technoServReadModelInterface.VDSOpenStackGetServerNetMetrics(serverId, startDate, endDate, Helper.GetApiRequest()?.ClientIP);

                response.Body = netMetrics;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = 
                    new ApiResponse<VDSOpenStackGetServerNetMetricsResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_GET_NET_METRICS.AddPar(serverId, nv(startDate), nv(endDate))) {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// Api to submit a request to cloud to emit an url in order to allow user to access by remote desktop to the server from web browser  
        /// </summary>
        /// <param name="serverId"></param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<VDSOpenStackRequestRemoteAccessUrlResult> RequestRemoteAccessUrl([FromBody] int serverId)
        {
            var response = new ApiResponse<VDSOpenStackRequestRemoteAccessUrlResult>
            {
                Success = false
            };

            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(serverId);

                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var result = technoServReadModelInterface.VDSOpenStackRequestRemoteAccessUrl(serverId, Helper.GetApiRequest()?.ClientIP);

                response.Body = result;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<VDSOpenStackRequestRemoteAccessUrlResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_REQUEST_REMOTE_ACCESS_URL.AddPar(serverId))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// Api to retrieve an url from Cloud after a request submitted before, and returns it in order to allow user to access by remote desktop to the server from web browser  
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="requestId"></param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<VDSOpenStackGetRemoteAccessUrlResult> GetRemoteAccessUrl(int serverId, int requestId)
        {
            var response = new ApiResponse<VDSOpenStackGetRemoteAccessUrlResult> {
                Success = false
            };

            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(serverId);

                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var result = technoServReadModelInterface.VDSOpenStackGetRemoteAccessUrl(serverId, requestId, Helper.GetApiRequest()?.ClientIP);

                response.Body = result;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<VDSOpenStackGetRemoteAccessUrlResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_GET_REMOTE_ACCESS_URL.AddPar(serverId))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// Api to retrieve current server status on cloud
        /// </summary>
        /// <param name="serverId"></param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<VDSOpenStackGetServerStatusResult> GetServerStatus(int serverId)
        {
            var response = new ApiResponse<VDSOpenStackGetServerStatusResult> {
                Success = false
            };

            try
            {
                var validator = new VDSOpenStackValidator(this);
                validator.Validate(serverId);

                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var result = technoServReadModelInterface.VDSOpenStackGetServerStatus(serverId, Helper.GetApiRequest()?.ClientIP);
                
                response.Body = result;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<VDSOpenStackGetServerStatusResult>(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_API_GET_SERVER_STATUS.AddPar(serverId)){
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }


        private string nv(object param) => param?.ToString() ?? "NULL";

    }
}