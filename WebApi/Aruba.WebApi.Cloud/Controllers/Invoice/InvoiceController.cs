using Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.Invoice
{
    public class InvoiceController : ApiControllerBase
    {
        /// <summary>
        /// Sends the details of a cloud order to the billing service.
        /// </summary>
        /// <param name="request">
        /// An object with these properties:
        /// - UserID
        /// - BeginPeriod
        /// - EndPeriod
        /// - OrderID
        /// - ExpectedAmound [optional]
        /// </param>
        /// <returns>
        /// Returns the billing reports total amount.
        /// </returns>
        [HttpPost]
        public ApiResponse<RM.SetOrderDetailsResponse> SetOrderDetails(DTO.SetOrderDetailsRequest request)
        {
            return
                ExecuteWorkflow<DTO.SetOrderDetailsRequest, RM.SetOrderDetailsResponse>(
                    request,
                    new SetOrderDetailsValidator(this));
        }
    }
}