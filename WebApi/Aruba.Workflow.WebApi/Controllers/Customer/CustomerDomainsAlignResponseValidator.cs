using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using System.Linq;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    public class CustomerDomainsAlignResponseValidator
    {
        public ApiResponse<CustomerDomainsAlignResponse> ValidateResponse(CustomerDomainsAlignResponse customerDomainsAlignResponse)
        {
            var response = new ApiResponse<CustomerDomainsAlignResponse>();
            response.Body = customerDomainsAlignResponse;
            response.Success = true;

            if (customerDomainsAlignResponse.ErrorsCount > 0)
            {
                response.Success = false;
                response.ExceptionMessage = customerDomainsAlignResponse.Domains.Any() ? JsonSerializer.ObjectToString(customerDomainsAlignResponse.Domains) :  "No domains in body";
                response.SetMessageCode(getErrorMessageCode(customerDomainsAlignResponse.ErrorsCount, customerDomainsAlignResponse.Domains.Count));
            }

            return response;
        }

        private MessageCode getErrorMessageCode(int errorsCount, int totalDomainsToUpdate)
        {
            return errorsCount == totalDomainsToUpdate ? MessageCodesCustomer.ERR_CUSTOMER_DOMAINS_ALIGN_FAILED : MessageCodesCustomer.ERR_CUSTOMER_SOME_DOMAINS_ALIGN_FAILED;
        }
    }
}