using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;

namespace Aruba.Workflow.Office365.Management.Operations
{
    class OPCreateMicrosoftRefreshToken : OperationBase<Office365CreateMicrosoftRefreshToken, Office365CreateMicrosoftRefreshTokenResult, NullWorkflowOperationValidator<Office365CreateMicrosoftRefreshToken>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCreateMicrosoftRefreshToken(Office365CreateMicrosoftRefreshToken parameter)
            : base(parameter)
        {

        }

        public override void Run()
        {
            try
            {
                var refreshToken = MicrosoftOnlineHelper.GetMicrosoftRefreshToken(this.Parameter.AuthorizationCode.GetClearTextValue(), this.Parameter.RedirectUri);

                MicrosoftOnlineHelper.CreateMicrosoftRefreshToken(refreshToken, this.UserContext);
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
