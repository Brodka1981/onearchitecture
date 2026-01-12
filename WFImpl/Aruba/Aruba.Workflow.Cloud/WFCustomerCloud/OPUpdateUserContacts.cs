using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateUserContacts : OperationBase<DTO.CloudUserContacts, bool, UpdateUserContactsValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateUserContacts(DTO.CloudUserContacts parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                cloudModelInterface.InsertOrUpdateUserContacts(Parameter);
                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_UPDATE_USER_CONTACTS_FAILED)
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