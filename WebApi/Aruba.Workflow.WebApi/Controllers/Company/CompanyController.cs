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

namespace Aruba.Workflow.WebApi.Controllers.Company
{
    public class CompanyController : ApiControllerBase
    {

        public ApiResponse<List<ReadModel.Company>> GetCompanies()
        {
            var response = new ApiResponse<List<ReadModel.Company>>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                var result = readModel.GetCompanies();

                response.Success = true;
                response.Body = result;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<ReadModel.Company>>(MessageCodesCompany.ERR_COMPANY_GETALL_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }


    }
}
