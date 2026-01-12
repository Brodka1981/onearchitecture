using System;
using System.Collections.Generic;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Sms.Controllers.Sms
{
    public class SmsController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.SmsProfile>> GetProfileList(string profileName, string login, int? orderId = null)
        {
            var response = new ApiResponse<List<ReadModel.SmsProfile>>();

            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                //var hostTrendoo = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                //response.Body = technoReadModel.GetProfileList(hostTrendoo, profileName, login, orderId);

                var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
                response.Body = technoReadModel.GetProfileList(trendooHost, trendooAdminUserName, trendooAdminPassword, profileName, login, orderId);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_EXISTING_SMS_PROFILES_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.SmsOrderResult> PostSmsOrder([FromBody] DTO.CustomerOrder order)
        {
            var response = new ApiResponse<ReadModel.SmsOrderResult>();

            var validator = new PostSmsOrderValidator(this);
            validator.Validate(order.Order);

            DTO.SmsOrder smsOrder = null;
            try
            {
                smsOrder = SmsHelper.MapCustomerOrderToSmsOrder(order, UserContext);
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_SAVEORDER_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            if (smsOrder != null)
            {
                response = ExecuteWorkflow<DTO.SmsOrder, ReadModel.SmsOrderResult>(smsOrder);
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerSmsProfileList> GetCustomerSmsProfileList(int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CustomerSmsProfileList>();

            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                //var hostTrendoo = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                //response.Body = technoReadModel.GetCustomerSmsProfileList(hostTrendooRest, UserContext.UserName, currentPage, pageSize, sortBy, sortMode);

                var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
                response.Body = technoReadModel.GetCustomerSmsProfileList(trendooHost, trendooAdminUserName, trendooAdminPassword, UserContext.UserName, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_EXISTING_SMS_PROFILES_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerSmsProfileDetails> GetCustomerSmsProfileDetails(int idSmsProfile)
        {
            var response = new ApiResponse<ReadModel.CustomerSmsProfileDetails>();

            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                //var hostTrendoo = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                //response.Body = technoReadModel.GetCustomerSmsProfileDetails(hostTrendooRest, UserContext.UserName, idSmsProfile, Helper.GetApiRequest().ClientIP);

                var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
                response.Body = technoReadModel.GetCustomerSmsProfileDetails(trendooHost, trendooAdminUserName, trendooAdminPassword, UserContext.UserName, idSmsProfile, Helper.GetApiRequest().ClientIP);

                response.Success = response.Body != null ? true : false;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_SMS_PROFILE_BY_ID_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PostNewSmsPassword(DTO.SmsResetPassword smsResetPassword)
        {
            var response = new ApiResponse<bool>();

            try
            {
                //I check username logged
                //smsResetPassword contains arubaLogin, smsLogin and newSmsPassword
                //CheckOwnerDataCompanyUser check if arubaLogin is the same of customer logged
                //  otherwire if login logged is different but itsn'y a SubjectType.customer.
                //Later in the rows below I check also if smsResetPassword.UserName is the same of the Login@Aruba of this SmsLogin
                CheckOwnerDataCompanyUser(UserContext.CompanyCode, smsResetPassword.UserName);

                if (String.IsNullOrEmpty(smsResetPassword.SmsLogin))
                {
                    throw new InvalidOperationException(String.Format("Error while trying to get smsLogin"));
                }

                if (String.IsNullOrEmpty(smsResetPassword.NewPassword.GetClearTextValue()))
                {
                    throw new InvalidOperationException(String.Format("NewPassword can not be an empty string"));
                }


                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoModel = new TECHNO_SERV_ModelInterface(UserContext);

                //controllo che la login della request sia la stessa associata alla smsLogin
                var login = technoReadModel.GetLoginByUsernameMobyt(smsResetPassword.SmsLogin);
                if (string.IsNullOrEmpty(login))
                {
                    throw new InvalidOperationException(String.Format("Error: smsLogin not exists or not v2."));
                }

                if (!login.Equals(smsResetPassword.UserName, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new InvalidOperationException(String.Format("Error: request login and sms login are different."));
                }

                var sso_ReadModel = new SSO_ReadModelInterface(UserContext);
                var pwdTrendooResetOK = false;
                //var pwdSmsTechnorailResetOK = false;

                var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                var Trendoo_Password = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
                if (string.IsNullOrEmpty(trendooHost) || string.IsNullOrEmpty(trendooAdminUserName) || string.IsNullOrEmpty(Trendoo_Password))
                {
                    throw new InvalidOperationException(String.Format("Error: one of keys Trendoo_Host, Trendoo_Username, Trendoo_Password not set."));
                }


                pwdTrendooResetOK = sso_ReadModel.SmsResetPassword(smsResetPassword, trendooHost, trendooAdminUserName, Trendoo_Password);
                if (pwdTrendooResetOK)
                {
                    var passwordResetTrendooProfileInfo = technoModel.GetTrendooProfileInfo(smsResetPassword.SmsLogin);
                    if (passwordResetTrendooProfileInfo != null)
                    {
                        // https://jira.aruba.it/browse/SWALSD-1499 - SMS - gestione SSO
                        if (!passwordResetTrendooProfileInfo.IsTokenCerbero)
                        {
                            if (passwordResetTrendooProfileInfo.IsPwdCerbero)
                            {
                                bool esitoCerbero;
                                esitoCerbero = technoReadModel.UpdatePasswordOnCerbero(passwordResetTrendooProfileInfo.IDSmsMobyt, smsResetPassword.NewPassword.GetClearTextValue());

                                //sbianchettiamo la password sul DB? si è scelto di no...
                                //technoModel.UpdateSmsPassword(smsResetPassword.UserName, smsResetPassword.SmsLogin, null, String.Empty, false);
                            }
                            else
                            {
                                string newPassword = smsResetPassword.NewPassword.IsCrypted
                                    ? smsResetPassword.NewPassword.SecureData
                                    : smsResetPassword.NewPassword.GetClearTextValue();

                                technoModel.UpdateSmsPassword(smsResetPassword.UserName, smsResetPassword.SmsLogin, null, newPassword, smsResetPassword.NewPassword.IsCrypted);
                            }
                        }

                    }
                    else
                    {
                        throw new InvalidOperationException(String.Format($"Error: profile {smsResetPassword.SmsLogin} not found on DB."));
                    }
                }
                else
                {
                    throw new InvalidOperationException(String.Format($"Error: problem updating password with adminsms api. Profile {smsResetPassword.SmsLogin} not found on trendoo."));
                }

                response.Body = true;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_SMS_UPDATE_PWD_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PostActivateSmsProfile([FromBody] DTO.SmsActivationProfileInfo smsActivateProfileInfo)
        {
            return ExecuteWorkflow<DTO.SmsActivationProfileInfo, bool>(smsActivateProfileInfo);
        }

        public ApiResponse<bool> PostResendActivationCode([FromBody] DTO.SmsResendActivationCodeRequest profileName)
        {
            return ExecuteWorkflow<DTO.SmsResendActivationCodeRequest, bool>(profileName);
        }

        /// <summary>
        /// API called after a "Subentro", to update the data of the user in Trendoo
        /// </summary>
        /// <param name="smsMobytUpdateTrendooSubentro">IdSmsMobyt: Id of the sms account</param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<ReadModel.TECHNORAIL.UpdateAfterTrendooResult> AfterSubentroUpdateTrendoo([FromUri] DTO.SmsMobytUpdateTrendooSubentro smsMobytUpdateTrendooSubentro)
        {
            var response = new ApiResponse<ReadModel.TECHNORAIL.UpdateAfterTrendooResult>
            {
                Success = false
            };

            if (smsMobytUpdateTrendooSubentro.IdSmsMobyt <= 1)
                return new ApiResponse<ReadModel.TECHNORAIL.UpdateAfterTrendooResult>(MessageCodesSms.ERR_SMS_IDSMSMOBYT_INVALID);

            var workflowResponse = ExecuteWorkflow<DTO.SmsMobytUpdateTrendooSubentro, bool>(smsMobytUpdateTrendooSubentro);

            response.Body = new ReadModel.TECHNORAIL.UpdateAfterTrendooResult() { UpdateResult = workflowResponse.Body };
            response.Success = true;

            return response;
        }

        public ApiResponse<ReadModel.SmsOperatorDetail> GetSmsOperatorDetail(string profileName)
        {
            var response = new ApiResponse<ReadModel.SmsOperatorDetail>();

            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = new ReadModel.SmsOperatorDetail
                {
                    Password = technoReadModel.GetSecurePassword(profileName).GetClearTextValue()
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_OPERATOR_SMS_DETAIL_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.SmsCheckUserAllowedResult> GetCheckUserAllowed(string username)
        {
            var response = new ApiResponse<ReadModel.SmsCheckUserAllowedResult>();

            try
            {
                var custReadModel = new CUST_ReadModelInterface(UserContext);
                var techReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);

                var customerData = custReadModel.GetCustomer(username, UserContext.IDAnagraficaTechnorail.ToString());

                //Check for registered customer that has some registration data in blacklist
                var checkMailResult = custReadModel.GetBlacklistCheckItem(customerData.ContactData.Email, (int)DTO.Blacklist.BlacklistItemTypes.EMail);
                var isMailOk = checkMailResult.Allowed;

                var domain = customerData.ContactData.Email.Split('@')[1];
                var checkDomainResult = custReadModel.GetBlacklistCheckItem(domain, (int)DTO.Blacklist.BlacklistItemTypes.Domain);
                var isDomainOk = checkDomainResult.Allowed;

                var isPhoneNumberOk = CheckBlackListPhoneNumber(custReadModel, customerData.CustomerCode, customerData.ContactData.PhoneNumber);
                var isMobilePhoneNumberOk = CheckBlackListPhoneNumber(custReadModel, customerData.CustomerCode, customerData.ContactData.MobilePhoneNumber);
                var isFaxNumberOk = CheckBlackListPhoneNumber(custReadModel, customerData.CustomerCode, customerData.ContactData.FaxNumber);

                var isAllowedOnTechnorail = techReadModel.IsAllowed(username);

                response.Body = new ReadModel.SmsCheckUserAllowedResult
                {
                    Allowed = isMailOk && isDomainOk && isPhoneNumberOk && isMobilePhoneNumberOk && isFaxNumberOk && isAllowedOnTechnorail
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_CHECK_USER_ALLOWED_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PutSmsAutomaticRenewal([FromBody] DTO.SmsAutomaticRenewal smsAutomaticRenewal)
        {
            var validator = new PutSmsAutomaticRenewalValidator(this);
            validator.Validate(smsAutomaticRenewal);

            DTO.SmsAutomaticRenewalInternal smsAutomaticRenewalInternal = new DTO.SmsAutomaticRenewalInternal(smsAutomaticRenewal);
            smsAutomaticRenewalInternal.UserLogin = UserContext.UserName;
            smsAutomaticRenewalInternal.Company = UserContext.CompanyID;
            smsAutomaticRenewalInternal.ProductFamily = DTO.Enums.ProductFamily.Other; // Office365 = AltriProdotti = 5
            smsAutomaticRenewalInternal.ServiceType = DTO.Enums.ServiceType.SmsTrendoo;
            smsAutomaticRenewalInternal.UserType = DTO.Enums.UserType.Login;
            smsAutomaticRenewalInternal.AddressIp = Helper.GetApiRequest().ClientIP;

            try
            {
                if (!IsCustomer)
                {
                    var servReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                    ReadModel.SmsProfileBasicInfo profileBasicInfo = servReadModel.GetSmsProfileBasicInfo(smsAutomaticRenewal.ServiceId);

                    if (profileBasicInfo != null)
                    {
                        smsAutomaticRenewalInternal.UserLogin = profileBasicInfo.OwnerLogin;
                        smsAutomaticRenewalInternal.OperatorUser = UserContext.UserName;
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                {
                    SystemException = ex
                };
            }

            return ExecuteWorkflow<DTO.SmsAutomaticRenewal, bool>(smsAutomaticRenewalInternal);
        }

        public ApiResponse<List<ReadModel.SmsAutoRenewPackage>> GetSmsAutoRenewPackage()
        {
            var response = new ApiResponse<List<ReadModel.SmsAutoRenewPackage>>();

            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = technoReadModel.GetSmsAutoRenewPackage();
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_AUTORENEW_PACKAGE);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        
// https://jira.aruba.it/browse/SWALSD-1501
        // SMS - errato invio mail in fase di creazione anagrafica
        public ApiResponse<List<AllineaSMSTrendooResult>> PutSmsSubAccountUserData(int idAnagrafica)
        {
            var response = new ApiResponse<List<AllineaSMSTrendooResult>>();

            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
                response.Body = technoReadModel.PutSmsSubAccountUserData(trendooHost, trendooAdminUserName, trendooAdminPassword, idAnagrafica);
                response.Success = true;
            }
            catch (Exception e)
            {

                response.SetMessageCode(MessageCodesSms.ERR_SMS_GET_AUTORENEW_PACKAGE);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        private bool CheckBlackListPhoneNumber(CUST_ReadModelInterface custReadModel, string customerCode, ReadModel.PhoneNumber phoneNumber)
        {
            if (phoneNumber != null)
            {
                string formattedPhoneNumber = string.Format("{0} {1}", phoneNumber.Prefix, phoneNumber.Number);
                var checkResult = custReadModel.GetBlacklistCheckItem(formattedPhoneNumber, (int)DTO.Blacklist.BlacklistItemTypes.PhoneNumber);

                return checkResult.Allowed;
            }

            return true;
        }
    }
}