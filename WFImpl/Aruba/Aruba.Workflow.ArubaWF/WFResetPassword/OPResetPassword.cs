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

namespace Aruba.Workflow.ArubaWF.WFResetPassword
{
    public class OPResetPassword : OperationBase<DTO.PasswordResetDetailsSecure, PasswordResetInfo, PutPasswordResetValidator>
    {
        private AUTH_ModelInterface modelInterface;
        //private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPResetPassword(DTO.PasswordResetDetailsSecure parameter) : base(parameter) { }

        public override void Run()
        {
              try
                {
                    var newPassword = Parameter.NewPassword;

                 
                    //var validator = new PutPasswordResetValidator();
                    //validator.Validate(Parameter);

                    var readModelInterface = new AUTH_ReadModelInterface(UserContext);
                    var passwordResetRequest = readModelInterface.GetPasswordResetRequestByToken(Parameter.RequestToken);
                    var user = readModelInterface.GetUserByID(passwordResetRequest.UserID, UserContext.CompanyID);

                    var userName = user.Username;
                    var companyID = user.CompanyId;

                    modelInterface = new AUTH_ModelInterface(UserContext);

                    modelInterface.SetPasswordResetRequestAsProcessed(Parameter.RequestToken, userName);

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
                            UserName = userName
                        },
                        IPRequest = ClientIP
                    }, companyID);

                    if (!userPasswordResult.ResponseResult.Success)
                    {
                        throw new InvalidOperationException(String.Format("Error while trying to get old customer password from CerberoSec: {0} - {1}",
                            userPasswordResult.ResponseResult.Result, userPasswordResult.ResponseResult.Message));
                    }

                    var cerberoService = serviceManager.GetCerberoService();
                    var changePasswordResult = cerberoService.ChangePassword(new Aruba.ServiceReferences.CerberoService.ChangePasswordRequest
                    {
                        UserName = userName,
                        NewPassword = newPassword,
                        OldPassword = userPasswordResult.ResponseData.Password,
                        IPRequest = ClientIP
                    }, companyID);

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
                            UserName = userName,
                            Password = newPassword,
                            IPRequest = ClientIP
                        };
                        var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);
                        var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, companyID);
                        if (resultToken.ResponseResult.Success)
                        {
                            var userAuthSsoToken = new DTO.UserAuthSsoToken();
                            userAuthSsoToken.CompanyCode = UserContext.CompanyCode;
                            userAuthSsoToken.Login = userName;
                            userAuthSsoToken.CerberoToken = resultToken.ResponseData.userSsoToken;

                            ssoToken = userAuthSsoToken.FormatSsoToken();
                        }
                    }
                    catch (Exception)
                    {
                        // leave ssoToken null if call to Cerbero fails
                    }

                    Result = new PasswordResetInfo { SsoToken = ssoToken };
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
