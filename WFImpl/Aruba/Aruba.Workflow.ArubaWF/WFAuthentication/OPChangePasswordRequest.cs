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
    public class OPChangePasswordRequest : OperationBase<DTO.ChangePasswordDetails, bool, ChangePasswordRequestValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPChangePasswordRequest(DTO.ChangePasswordDetails parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var serviceManager = new ServiceManager();
                var loginService = serviceManager.GetLoginService();

                var anagraficaService = serviceManager.GetAnagraficaService();

                var result = loginService.InsertChangePasswordRequest(new ChangePasswordRequest
                {
                    Login = ContextUserName,
                    CustomerID = Parameter.CustomerID,
                    OldPassword = Parameter.OldPassword,
                    NewPassword = Parameter.NewPassword,
                    RequestIP = ClientIP,
                    Email = anagraficaService.GetAnagraficaByIDAnagrafica(Parameter.CustomerID).Value.Email
                });

                Result = result.Success;
            }
            catch (Exception e)
            {

                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED)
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
