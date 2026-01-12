using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Cloud.Controllers.ProductListTypes
{
    public class ProductListTypeController : ApiControllerBase
    {
        /// <summary>
        /// Returns the list of product list types
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<List<ReadModel.ProductListType>> GetProductListTypes()
        {
            var response = new ApiResponse<List<ReadModel.ProductListType>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetProductListTypes();
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<List<ReadModel.ProductListType>>(
                        MessageCodesCloud.ERR_CLOUD_GET_PRODUCT_LIST_TYPE.AddPar(UserContext.UserID))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }
    }
}