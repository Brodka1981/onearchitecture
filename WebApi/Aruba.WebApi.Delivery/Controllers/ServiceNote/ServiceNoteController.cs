using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Delivery.Controllers.ServiceNote.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Delivery.Controllers.ServiceNote
{
    public class ServiceNoteController : ApiControllerBase
    {
        public ApiResponse<ReadModel.GetServiceNotesResult> GetNotes(int serviceId)
        {
            var response = new ApiResponse<ReadModel.GetServiceNotesResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var notes = deliveryReadModelInterface.GetServiceNotes(serviceId);

                // for some reason field name is CreatedOn<<<Utc>>> but in DB it is stored as local date/time
                // to avoid confusion let's convert it to UTC before returning
                notes.Items.ForEach(note => note.CreatedOnUtc = note.CreatedOnUtc.Value.ToUniversalTime());

                response.Body = notes;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesDelivery.ERR_DELIVERY_SERVICENOTE_NOTES_GETNOTESEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.DeliveryServiceInsertResult> PostNote([FromBody]DTO.DeliveryServiceNote request)
        {
            return ExecuteWorkflow<DTO.DeliveryServiceNote, ReadModel.DeliveryServiceInsertResult>(request, new PostNoteValidator(this));
        }
    }
}