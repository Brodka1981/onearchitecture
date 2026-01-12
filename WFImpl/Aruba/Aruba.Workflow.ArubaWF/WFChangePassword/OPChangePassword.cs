using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF
{
    public class OPChangePassword : OperationBase<DTO.ChangePasswordRequestInternal, ChangePasswordResponse, NullWorkflowOperationValidator<DTO.ChangePasswordRequestInternal>>
    {             
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPChangePassword(DTO.ChangePasswordRequestInternal parameter) : base(parameter) { }

        public override void Run()
        {
              try
                {
                    var newPassword = Parameter.NewPassword;                 

                    var readModelInterface = new AUTH_ReadModelInterface(UserContext);                    
                    var serviceManager = new ServiceManager();

                    var cerberoSecService = serviceManager.GetCerberoSecService();
                    ResponseOfGetUserPasswordResponseData userPasswordResult = null;

                    userPasswordResult = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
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
                    }, Parameter.CompanyId);

                    if (!userPasswordResult.ResponseResult.Success)
                    {
                        throw new InvalidOperationException(String.Format("Error while trying to get old customer password from CerberoSec: {0} - {1}",
                            userPasswordResult.ResponseResult.Result, userPasswordResult.ResponseResult.Message));
                    }
                    
                    var cerberoService = serviceManager.GetCerberoService();                

                    var changePasswordResult = cerberoService.ChangePassword(new Aruba.ServiceReferences.CerberoService.ChangePasswordRequest
                    {
                        UserName = Parameter.UserName,
                        NewPassword = newPassword.GetClearTextValue(),
                        OldPassword = userPasswordResult.ResponseData.Password,
                        IPRequest = ClientIP
                    }, Parameter.CompanyId);

                    if (!changePasswordResult.ResponseResult.Success)
                    {
                        switch (changePasswordResult.ResponseResult.Code)
                        {
                            case 1001:
                            case 2002:
                            case 2003:
                                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_PASSWORD_FORMAT);
                            case 1003:
                                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_PASSWORD_FORMAT);
                            case 2007:
                                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_TOKEN);
                            case 2004:
                                if (changePasswordResult.ResponseResult.Message.IndexOf("Depth password control not succedeed", StringComparison.OrdinalIgnoreCase) > -1)
                                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_SAME_OLD_PWD);
                                else
                                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_TOKEN);
                            default:
                                throw new InvalidOperationException(String.Format(
                                   "Error while trying to change password in Cerbero service: {0} - {1}",
                                   changePasswordResult.ResponseResult.Code,
                                   changePasswordResult.ResponseResult.Message));
                        }

                    }

                    string ssoToken = null;

                    try
                    {
                        var tokenReqest = new Aruba.ServiceReferences.CerberoService.CreateUserSsoTokenRequest()
                        {
                            UserName = Parameter.UserName,
                            Password = newPassword.GetClearTextValue(),
                            IPRequest = ClientIP
                        };
                        var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);
                        var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, Parameter.CompanyId);
                        if (resultToken.ResponseResult.Success)
                        {
                            var userAuthSsoToken = new DTO.UserAuthSsoToken();
                            userAuthSsoToken.CompanyCode = UserContext.CompanyCode;
                            userAuthSsoToken.Login = Parameter.UserName;
                            userAuthSsoToken.CerberoToken = resultToken.ResponseData.userSsoToken;

                            ssoToken = userAuthSsoToken.FormatSsoToken();
                        }
                    }
                    catch (Exception)
                    {
                        // leave ssoToken null if call to Cerbero fails
                    }

                    Result = new ChangePasswordResponse { SsoToken = ssoToken };
                }
                catch (WorkflowOperationException wex)
                {
                    throw wex;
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

        }

    }
}
