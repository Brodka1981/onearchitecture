using System;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPDeleteUserServiceNote : OperationBase<DTO.DeleteUserServiceNoteRequest, bool, NullWorkflowOperationValidator<DTO.DeleteUserServiceNoteRequest>>
    {
        public OPDeleteUserServiceNote(DTO.DeleteUserServiceNoteRequest parameter) : base(parameter)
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
            Result = false;
            var technoModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            Result = technoModelInterface.DeleteServiceNote(Request.UserServiceNoteID, Request.TextToAppend, Request.OperatorName);
        }
    }
}
