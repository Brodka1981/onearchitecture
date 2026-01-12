using System;
using System.Collections.Generic;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.Workflow.WebApi.Controllers.Category
{
    public partial class ProductCategoryController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.ProductCategory>> GetProductCategories(string companyCode)
        {
            var response = new ApiResponse<List<ReadModel.ProductCategory>>() { Success = false };
            var apiRequest = Helper.GetApiRequest();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetProductCategories(companyCode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<ReadModel.ProductCategory>>(MessageCodesProductCategory.ERR_PRODUCTCATEGORY_GETALL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

    }
}