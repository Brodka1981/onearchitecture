using System;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.WebApi.DcService.Controllers.Offer
{
    public class OfferController : ApiControllerBase
    {
        public ApiResponse<ImportOffersOutput> PostImportOffersRequest()
        {
            var response = new ApiResponse<ImportOffersOutput>() { Success = false };
            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                response = ExecuteWorkflowEx<ImportOffersInput, ImportOffersOutput>(new ImportOffersInput(), "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFOffer.WFImportOffers", true);
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }
    }
}