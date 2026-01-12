using System;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateUserServiceNote : OperationBase<DTO.CreateUserServiceNoteRequest, int, NullWorkflowOperationValidator<DTO.CreateUserServiceNoteRequest>>
    {
        public OPCreateUserServiceNote(DTO.CreateUserServiceNoteRequest parameter) : base(parameter)
        {

        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var Request = this.Parameter;
            Result = -1; // new DTO.OPCreateUserServiceNoteResponse(false, null);
            var technoModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            //Result.UserServiceNoteID = technoModelInterface.CreateServiceNote(Request.ServiceID, Request.ServiceTypeID, Request.NoteType, Request.Note, Request.OperatorName);
            Result = technoModelInterface.CreateServiceNote(Request.ServiceID, Request.ServiceType, Request.NoteType, Request.Note, Request.OperatorName);
            //Result.Result = true;
        }
    }
}
