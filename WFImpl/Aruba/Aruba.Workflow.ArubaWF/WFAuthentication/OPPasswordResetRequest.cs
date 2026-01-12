using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.LoginService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFAuthentication
{
    public class OPPasswordResetRequest : OperationBase<DTO.PasswordResetDetailsOldArch, bool, PasswordResetRequestValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPasswordResetRequest(DTO.PasswordResetDetailsOldArch parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var serviceManager = new ServiceManager();
                var loginService = serviceManager.GetLoginService();

                var result = loginService.InsertRestorePasswordRequests(new RestorePasswordRequests
                {
                    IDAnagrafica = Parameter.CustomerID,
                    IP = ClientIP,
                    Logins = new[] { ContextUserName }
                });

                Result = result.Success;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != false)
            {

            }
        }
    }
}
