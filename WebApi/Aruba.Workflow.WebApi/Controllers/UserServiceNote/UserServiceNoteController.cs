using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.WebApi.Controllers.UserServiceNote
{
    public class UserServiceNoteController : ApiControllerBase
    {
        /*
         CreateServiceNote (int ServiceID, int ServiceTypeID, string NoteType, string Note, string OperatorName);
DeleteServiceNote (int ServiceNoteID, string OperatorName);
UpdateServiceNote (int ServiceNoteID, string TextToAppend, string OperatorName);
GetServiceNote (int ServiceNoteID);
GetServiceNotes (string ServiceID, string ServiceType, string NoteType);
         */

        [HttpGet]
        public ApiResponse<ReadModel.UserServiceNote> GetUserServiceNote([FromUri] int UserServiceNoteID)
        {
            var response = new ApiResponse<ReadModel.UserServiceNote> { Success = false };
            try
            {
                var readModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = readModel.GetUserServiceNote(UserServiceNoteID);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<ReadModel.UserServiceNote>(MessageUserServiceNote.ERR_GET_USERSERVICENOTEBYID.AddPar(UserServiceNoteID))
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.UserServiceNote>> GetUserServiceNotes([FromUri] int ServiceID, [FromUri] string ServiceType, [FromUri] string NoteType)
        {
            var response = new ApiResponse<List<ReadModel.UserServiceNote>> { Success = false };
            try
            {
                var req = new DTO.GetUserServiceNotesRequest(ServiceID, ServiceType, NoteType);

                var readModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = readModel.GetUserServiceNotes(ServiceID, ServiceType, NoteType);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<ReadModel.UserServiceNote>>(MessageUserServiceNote.ERR_GET_USERSERVICENOTES.AddPar(ServiceID, ServiceType, NoteType))
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            return response;
        }

        [HttpPost]
        public ApiResponse<int> CreateUserServiceNote([FromBody]DTO.CreateUserServiceNoteRequest request)
        {
            ApiResponse<int> response = new ApiResponse<int>();
            try
            {
                var validator = new CreateUserServiceNotesValidator(this);
                validator.Validate(request);
                response = ExecuteWorkflow<DTO.CreateUserServiceNoteRequest, int>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<int>(woex.MessageCode)
                {
                    Success = false
                };
            }
            catch (Exception e)
            {
                response = new ApiResponse<int>(MessageUserServiceNote.ERR_CREATE_USERSERVICENOTE)
                {
                    ExceptionMessage = e.Message,
                    Success = false
                };
            }
            return response;
        }

        [HttpPut]
        public ApiResponse<bool> UpdateUserServiceNote([FromBody]DTO.UpdateUserServiceNoteRequest request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new UpdateUserServiceNotesValidator(this);
                validator.Validate(request);
                response = ExecuteWorkflow<DTO.UpdateUserServiceNoteRequest, bool>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode)
                {
                    Success = false
                };
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageUserServiceNote.ERR_UPDATE_USERSERVICENOTE.AddPar(request.UserServiceNoteID))
                {
                    ExceptionMessage = e.Message,
                    Success = false
                };
            }
            return response;
        }

        [HttpPut]
        public ApiResponse<bool> DeleteUserServiceNote([FromBody]DTO.DeleteUserServiceNoteRequest request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new DeleteUserServiceNotesValidator(this);

                validator.Validate(request);

                response = ExecuteWorkflow<DTO.DeleteUserServiceNoteRequest, bool>(request);

            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageUserServiceNote.ERR_DELETE_USERSERVICENOTE.AddPar(request.UserServiceNoteID))
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }
    }
}