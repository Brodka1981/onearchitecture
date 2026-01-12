using Aruba.Business.DTO;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO.ESecurity;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class OPDocFlyLogin : OperationBase<DTO.SecureDocFlyLoginRequest, DTO.DocFlyLoginResponse, NullWorkflowOperationValidator<DTO.SecureDocFlyLoginRequest>>
    {
        public override bool CanRetry
        {
            get
            {
                return false;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public OPDocFlyLogin(DTO.SecureDocFlyLoginRequest parameter): base (parameter)
        {
        }

        public override void Reverse()
        {
            
        }

        public override void Run()
        {
            string baseUrl = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"];

            var subConsProvisioningSession = new DocFlyProvisioningService(baseUrl, Parameter.Username, Parameter.Password.GetClearTextValue());

            bool isSignedIn = false;
            bool infoAziendaSuccess = false;
            string authToken = "";
            GetInfoAziendaResponseDetail infoAziendaData = null;

            using (var loginSession = subConsProvisioningSession.SignIn())
            {
                isSignedIn = loginSession.IsSignedIn;
                if (loginSession.IsSignedIn)
                {
                    authToken = loginSession.AuthToken;
                    var infoAzienda = loginSession.GetInfoAzienda(new GetInfoAziendaRequest() { token = loginSession.AuthToken, username = Parameter.Username });

                    infoAziendaSuccess = infoAzienda.Success;
                    infoAziendaData = infoAzienda.data;
                }
            }

            Result = new DTO.DocFlyLoginResponse()
            {
                AuthToken = authToken,
                IsSignedIn = isSignedIn,
                InfoAziendaSuccess = infoAziendaSuccess,
                InfoAzienda = infoAziendaData
            };


        }
    }
}
