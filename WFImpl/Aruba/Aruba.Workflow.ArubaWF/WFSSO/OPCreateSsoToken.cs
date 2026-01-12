using System;
using System.Configuration;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.ServiceReferences.CerberoSecService;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreateSsoToken : OperationBase<DTO.SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateSsoToken(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                CUST_ReadModelInterface custReadInterface = new CUST_ReadModelInterface(UserContext);

                int companyID = custReadInterface.Get_CerberoCompanyId_By_CompanyCode(Parameter.CompanyCode).GetValueOrDefault();

                var serviceManager = new ServiceManager();
                var cerberoSecService = serviceManager.GetCerberoSecService();
                var userPasswordResult = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
                {
                    Authorization = new CerberoAuthorization
                    {
                        CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                        CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                    },
                    Data = new GetUserPasswordRequestData
                    {
                        UserName = Parameter.UserName
                    },
                    IPRequest = ClientIP
                },
                companyID);


                if (!userPasswordResult.ResponseResult.Success)
                {
                    throw new InvalidOperationException(String.Format("Error while trying to get old customer password from CerberoSec: {0} - {1}",
                        userPasswordResult.ResponseResult.Result, userPasswordResult.ResponseResult.Message));
                }

                var tokenRequest = new CreateUserSsoTokenRequest()
                {
                    UserName = Parameter.UserName,
                    Password = userPasswordResult.ResponseData.Password,
                    IPRequest = ClientIP,
                };
                var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);
                var cerberoService = serviceManager.GetCerberoService();
                var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenRequest, tokenExpiry, companyID);

                var userAuthSsoToken = new UserAuthSsoToken()
                {
                    Login = Parameter.UserName, 
                    CerberoToken = resultToken.ResponseData.userSsoToken, 
                    CompanyCode = Parameter.CompanyCode, 
                    Provider = UserContext.Provider,
                    ProviderLogin = UserContext.ProviderLogin,
                    RequestImpersonationLogin = UserContext.UserName,
                    //RequiredBrandCodes = Parameter.RequiredBrandCodes,
                    //RequiredSubjectTypes = Parameter.RequiredSubjectTypes,
                    //RequiredRoles = Parameter.RequiredRoles
                 };

                Result = userAuthSsoToken.FormatSsoToken();

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != null)
            {

            }
        }
    }
}
