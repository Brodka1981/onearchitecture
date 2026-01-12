using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPCreateOffice365Service : OperationBase<CreateOffice365Service, CreateOffice365Result, NullWorkflowOperationValidator<CreateOffice365Service>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCreateOffice365Service(CreateOffice365Service parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);

                this.Result = delivery_ModelInterface.CreateOffice365Service(this.Parameter);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CREATE_OFFICE365_SERVICE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
