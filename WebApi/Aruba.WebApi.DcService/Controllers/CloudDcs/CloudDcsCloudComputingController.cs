using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsCloudComputingController : CloudDcsBaseController
    {
        [HttpGet]
        public ApiResponse<CloudDcsAutorechargeInfo> GetUserAutorechargeInfo()
        {
            var response = new ApiResponse<CloudDcsAutorechargeInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var autorechargeInfo = readModel.GetUserAutorechargeInfo(UserContext.ProviderLogin);

                response.Body = autorechargeInfo;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<CloudDcsAutorechargeInfo> GetUserAutorechargeInfoAdmin(string CloudUsername = "")
        {
            var response = new ApiResponse<CloudDcsAutorechargeInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var cloudUsername = IsAdmin ? CloudUsername : UserContext.ProviderLogin;

                var autorechargeInfo = readModel.GetUserAutorechargeInfo(cloudUsername);

                response.Body = autorechargeInfo;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return response;
        }

    }
}
