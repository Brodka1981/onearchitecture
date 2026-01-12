using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Office365.Provisioning;
using System;

namespace Aruba.Workflow.Office365.Management.Operations
{
    class OPGetMicrosoftRefreshTokenUrl : OperationBase<Office365MicrosoftRefreshTokenUrl, Office365MicrosoftRefreshTokenUrlResult, NullWorkflowOperationValidator<Office365MicrosoftRefreshTokenUrl>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPGetMicrosoftRefreshTokenUrl(Office365MicrosoftRefreshTokenUrl parameter)
            : base(parameter)
        {

        }

        public override void Run()
        {
            Result = new Office365MicrosoftRefreshTokenUrlResult()
            {
                AuthorityUri = MicrosoftOnlineHelper.GetMicrosoftRefreshTokenUrl(this.Parameter.RedirectUri)
            };
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
