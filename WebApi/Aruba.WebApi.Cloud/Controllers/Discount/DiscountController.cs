using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.Discount
{
    public class DiscountController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CloudDiscount> GetBestCloudDiscount(int customerId, decimal rechargeCredit)
        {
            var response = new ApiResponse<ReadModel.CloudDiscount>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetBestActiveCloudDiscount(customerId, rechargeCredit);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.CloudDiscount>(
                        MessageCodesCloud.ERR_CLOUD_GET_CLOUD_BEST_DISCOUNT_FAILED.AddPar(UserContext.UserID))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }
    }
}