using System;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateUserServiceNote : OperationBase<DTO.UpdateUserServiceNoteRequest, bool, NullWorkflowOperationValidator<DTO.UpdateUserServiceNoteRequest>>
    {
        public OPUpdateUserServiceNote(DTO.UpdateUserServiceNoteRequest parameter) : base(parameter)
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
            Result = technoModelInterface.UpdateServiceNote(Request.UserServiceNoteID, Request.TextToAppend, Request.OperatorName);
        }
    }
}
