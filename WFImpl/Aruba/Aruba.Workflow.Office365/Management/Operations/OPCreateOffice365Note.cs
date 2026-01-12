using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPCreateOffice365Note : OperationBase<CreateOffice365Note, CreateOffice365NoteResult, OPCreateOffice365NoteValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCreateOffice365Note(CreateOffice365Note parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                
                delivery_ModelInterface.InsertServiceNote(this.Parameter.ServiceID, this.Parameter.Note, this.Parameter.Operator);
                this.Result = new CreateOffice365NoteResult();
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_SERVICE_NOTE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}