using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.Cloud
{
    internal class OPSetSharedFriendCode : OperationBase<SharedFriendCode, bool, NullWorkflowOperationValidator<SharedFriendCode>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetSharedFriendCode(SharedFriendCode parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                Result = cloudModelInterface.SetSharedFriendCode(Parameter);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_SET_SHARED_FRIEND_CODE_FAILED)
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