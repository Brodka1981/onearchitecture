using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.UserServiceNote
{
    internal static class UserServiceNoteValidatorHelper
    {
        public static List<Business.ReadModel.UserServiceNote> GetUserServiceNotes(ApiControllerBase controller, int serviceID, string serviceType, string NoteType)
        {
            var readModel = new TECHNO_CUST_ReadModelInterface(controller.UserContext);
            return readModel.GetUserServiceNotes(serviceID, serviceType, NoteType);
        }

        public static Business.ReadModel.UserServiceNote GetUserServiceNote(ApiControllerBase controller, int serviceNoteID)
        {
            var readModel = new TECHNO_CUST_ReadModelInterface(controller.UserContext);
            return readModel.GetUserServiceNote(serviceNoteID);
        }
    }

    public class GetUserServiceNoteValidator : ApiControllerValidatorBase<int>
    {
        public GetUserServiceNoteValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int ServiceNoteID)
        {
        }
    }

    public class GetUserServiceNotesValidator : ApiControllerValidatorBase<DTO.GetUserServiceNotesRequest>
    {
        public GetUserServiceNotesValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.GetUserServiceNotesRequest req)
        {
            if (string.IsNullOrEmpty(req.NoteType))
                throw new WorkflowOperationException(MessageUserServiceNote.ERR_GET_USERSERVICENOTES.AddPar(req.ServiceID, req.ServiceType, req.NoteType));
        }
    }

    public class CreateUserServiceNotesValidator : ApiControllerValidatorBase<DTO.CreateUserServiceNoteRequest>
    {
        public CreateUserServiceNotesValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.CreateUserServiceNoteRequest req)
        {
            List<Business.ReadModel.UserServiceNote> ns = new List<Business.ReadModel.UserServiceNote>();
            try
            {
                ns = UserServiceNoteValidatorHelper.GetUserServiceNotes(Controller, req.ServiceID, req.ServiceType, req.NoteType);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageUserServiceNote.ERR_GET_USERSERVICENOTE.AddPar(ex.Message), ex);
            }
            if (ns != null && ns.Count > 0)
                throw new WorkflowOperationException(MessageUserServiceNote.ERR_CREATE_USERSERVICENOTE.AddPar("Found " + ns.Count.ToString() + " UserServiceNote"));
        }
    }

    public class UpdateUserServiceNotesValidator : ApiControllerValidatorBase<DTO.UpdateUserServiceNoteRequest>
    {
        public UpdateUserServiceNotesValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.UpdateUserServiceNoteRequest req)
        {
            var ns = UserServiceNoteValidatorHelper.GetUserServiceNote(Controller, req.UserServiceNoteID);
            if (ns == null)
                throw new WorkflowOperationException(MessageUserServiceNote.ERR_UPDATE_USERSERVICENOTE);
        }
    }

    public class DeleteUserServiceNotesValidator : ApiControllerValidatorBase<DTO.DeleteUserServiceNoteRequest>
    {
        public DeleteUserServiceNotesValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteUserServiceNoteRequest req)
        {
            var ns = UserServiceNoteValidatorHelper.GetUserServiceNote(Controller, req.UserServiceNoteID);
            if (ns == null)
                throw new WorkflowOperationException(MessageUserServiceNote.ERR_UPDATE_USERSERVICENOTE);
        }
    }
}