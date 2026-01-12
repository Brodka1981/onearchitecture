using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Brand
{
    public class BrandController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.Brand>> GetBrands(string companyCode)
        {
            var response = new ApiResponse<List<ReadModel.Brand>>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            var result = new List<ReadModel.Brand>();

            try
            {
                var custReadModel = new CUST_ReadModelInterface(UserContext);
                var brands = custReadModel.GetBrands(companyCode); 

                if (IsAdmin || IsOperator)
                {
                    result.AddRange(brands);
                }
                else if (IsCustomer)
                {
                    
                    var commReadModel = new COMM_ReadModelInterface(UserContext);

                    // WORK IN PROGRESS

                    string customerBrandCode = commReadModel.GetCustomerBrandCode(UserContext.SubjectCode);
                    var customerBrand = brands.FirstOrDefault(brand => brand.BrandCode == customerBrandCode);
                    if (customerBrand != null)
                    {
                        result.Add(customerBrand);
                    }
                    
                }

                response.Success = true;
                response.Body = result;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<ReadModel.Brand>>(MessageCodesBrand.ERR_BRAND_GETALL_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<bool> PutBrandPriceList(DTO.BrandPriceList brandPriceListDTO)
        {
            // ATTENTION
            // SIMPLY RETURN ExecuteWorkflow that return correct ApiResponse with specific error
            //  or in alternative catch WorkflowOperationException

            return ExecuteWorkflow<DTO.BrandPriceList, bool>(brandPriceListDTO, new PutBrandPriceListValidator(this));
        }
    }
}
