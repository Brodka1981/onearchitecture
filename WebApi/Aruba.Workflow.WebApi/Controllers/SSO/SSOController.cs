using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Web.Http;
using System.Web.WebPages;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.SSO
{
    public class SsoController : ApiControllerBase
    {
        private static readonly string KeycloakApiUrl = ConfigurationManager.AppSettings["AcuSso.Sso.Keycloak.ApiUrl"];
        private static readonly string KeycloakScope = ConfigurationManager.AppSettings["AcuSso.Sso.Keycloak.Scope"];
        private static readonly string KeycloakClientId = ConfigurationManager.AppSettings["AcuSso.Sso.Keycloak.ClientId"];
        private static readonly string KeycloakClientSecret = ConfigurationManager.AppSettings["AcuSso.Sso.Keycloak.ClientSecret"];
        private static readonly int OperationTimeoutMilliSeconds = ConfigurationManager.AppSettings["AcuSso.Sso.OperationTimeoutSec"].ToInt(60) * 1000;

        /// <summary>
        /// Get true or false if the user is SSO logged
        /// </summary>
        /// <returns></returns>
        public ApiResponse<bool> GetIsSSOLogged()
        {
            return new ApiResponse<bool>
            {
                Success = true,
                Body = !string.IsNullOrWhiteSpace(UserAuthSsoToken.RequestImpersonationLogin) &&
                        UserAuthSsoToken.RequestImpersonationLogin != UserAuthSsoToken.Login
            };
        }

        public ApiResponse<ReadModel.SsoResponse> PostSsoRequest(SsoRequest ssoRequest)
        {
            var result = new ApiResponse<ReadModel.SsoResponse> { Body = new ReadModel.SsoResponse() };

            CheckOwnerDataCompanyUser(ssoRequest.CompanyCode, ssoRequest.UserName);

            try
            {
                var ssoReadModelInterface = new SSO_ReadModelInterface(UserContext);
                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

                var getSsoDestionationInfo = ssoReadModelInterface.GetSsoDestination(ssoRequest.CompanyCode, ssoRequest.BrandCode, ssoRequest.SsoType, ssoRequest.CloudCompanyID);

                if (getSsoDestionationInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_INVALID_TYPE);
                }

                if (getSsoDestionationInfo.DestinationHttpMethod == "POST")
                {
                    result.Body.ActionParameters = ssoReadModelInterface.GetSsoDestinationParameters(ssoRequest.CompanyCode,
                        ssoRequest.BrandCode, ssoRequest.SsoType, ssoRequest.CloudCompanyID, ssoRequest.AdditionalParameters);
                }

                if (ssoRequest.RequiredBrandCodes == null)
                    ssoRequest.RequiredBrandCodes = getSsoDestionationInfo.RequiredBrandCodes;
                if (ssoRequest.RequiredRoles == null)
                    ssoRequest.RequiredRoles = getSsoDestionationInfo.RequiredRoles;
                if (ssoRequest.RequiredSubjectTypes == null)
                    ssoRequest.RequiredSubjectTypes = getSsoDestionationInfo.RequiredSubjectTypes;

                ssoRequest.SsoToken = UserAuthSsoToken.FormatSsoToken();

                string destinationHttpMethod = getSsoDestionationInfo.DestinationHttpMethod;
                string destinationUrl = getSsoDestionationInfo.DestinationUrl;

                // SET STANDARD PARAMETERS TO URL
                destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "username", Value = ssoRequest.UserName ?? String.Empty });
                destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "companycode", Value = ssoRequest.CompanyCode ?? String.Empty });
                destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "brandcode", Value = ssoRequest.BrandCode ?? string.Empty });

                // SET ADDITIONAL PARAMETERS TO URL
                destinationUrl = ssoReadModelInterface.SetParametersToUrl(destinationUrl, ssoRequest.AdditionalParameters);

                // INVOICE - PARTICULAR EXTERNAL CASE
                if (ssoRequest.SsoType.ToLower() == "invoice")
                {
                    if (ssoRequest.CompanyCode == "9NET")
                    {
                        var customerInfo = custReadModelInterface.GetCustomer(ssoRequest.CompanyCode, ssoRequest.UserName, null);

                        string idAnag = ssoReadModelInterface.GetOceanoIDforCustomer(customerInfo, ssoRequest.UserName);
                        string cf = customerInfo.ContactData.FiscalCode;
                        string pIva = !string.IsNullOrEmpty(customerInfo.ContactData.VatNumber1) ? customerInfo.ContactData.VatNumber1 : customerInfo.ContactData.VatNumber2;

                        string cfPIva = !string.IsNullOrEmpty(cf) ? cf : pIva;

                        // SET CUSTOM PARAMETERS TO URL
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "CF_PIVA", Value = cfPIva });
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "IDAnagrafica", Value = idAnag });

                        result.Body.HttpUrl = destinationUrl;
                        result.Body.HttpMethod = destinationHttpMethod;
                        result.Success = true;
                    }
                }
                // CUSTOMER CARE - PARTICULAR EXTERNAL CASE
                else if (ssoRequest.SsoType.ToLower() == "customercare")
                {
                    if (ssoRequest.CompanyCode == "9NET")
                    {
                        ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoToken", false);
                        if (!response.Success)
                        {
                            return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                            {
                                ExceptionMessage = response.ExceptionMessage
                            };
                        }

                        // SET CUSTOM PARAMETERS TO URL
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "companycode", Value = ssoRequest.CompanyCode });
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "username", Value = ssoRequest.UserName });
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "usertoken", Value = response.Body });
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "iprequest", Value = Helper.GetApiRequest().ClientIP });
                    }

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                // WEBMAIL - PARTICULAR EXTERNAL CASE
                else if (ssoRequest.SsoType.ToLower() == "webmail")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateWebmailSessionID", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    // SET CUSTOM PARAMETERS TO URL
                    destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "SessionID", Value = response.Body });

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                // PayPal Payment - PARTICULAR EXTERNAL CASE
                else if (ssoRequest.SsoType.ToLower() == "pay_order")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoCrypt", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_CRYPT_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    // SET CUSTOM PARAMETERS TO URL
                    result.Body.ActionParameters["Crypt"] = ssoReadModelInterface.SetParameterToUrl(
                                                                result.Body.ActionParameters["Crypt"],
                                                                new SsoRequestParameter { Name = "Crypt", Value = response.Body },
                                                                false);

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                // Payment crypt sso
                else if (ssoRequest.SsoType.ToLower() == "pay_order_sso_crypt")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreatePaymentSsoCryptParameter", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_CRYPT_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    result.Body.ActionParameters["Crypt"] = ssoReadModelInterface.SetParameterToUrl(
                                                                result.Body.ActionParameters["Crypt"],
                                                                new SsoRequestParameter { Name = "Crypt", Value = response.Body },
                                                                false);

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "freeinternet_reset_password")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateFreeInternetResetPasswordToken", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(response);
                    }

                    // SET CUSTOM PARAMETERS TO URL
                    destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "token", Value = response.Body });

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "cloudtechnicpanelotpactive" || ssoRequest.SsoType.ToLower() == "cloudtechnicpanelotpinactive")
                {
                    var readmodelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                    var ssoData = readmodelInterface.GetSsoDataForTechnicPanel(UserContext.UserName, UserContext.IDAnagraficaTechnorail.Value, Helper.GetApiRequest().ClientIP);

                    result.Body.HttpUrl = ssoData.HttpUrl;
                    result.Body.ActionParameters = ssoData.ActionParameters;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "cloudchangepassword")
                {
                    var readmodelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "smspanel")
                {
                    string smsLogin = "";
                    if (ssoRequest.AdditionalParameters.Any(p => p.Name == "smsLogin"))
                    {
                        smsLogin = ssoRequest.AdditionalParameters.FirstOrDefault(p => p.Name == "smsLogin").Value;
                    }
                    else
                    {
                        throw new InvalidOperationException(string.Format("Error while trying to get smsLogin"));
                    }

                    var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                    var trendooAdminUserName = ConfigurationManager.AppSettings["Trendoo_Username"];
                    var trendooDefaultPassword = ConfigurationManager.AppSettings["Trendoo_Password"];

                    string smsPanelLink = null;

                    // https://jira.aruba.it/browse/SWALSD-1499 - SMS - gestione SSO
                    // https://jira.aruba.it/browse/SWALSD-1452 - SMS - rendere univoco l'indirizzo email per il login
                    var dashboardInfo = custReadModelInterface.GetGetDashboardInfoFromUsername(smsLogin);

                    smsPanelLink = ssoReadModelInterface.GetSmsPanelLink(trendooHost, destinationUrl, ssoRequest.UserName, smsLogin, trendooAdminUserName, trendooDefaultPassword, dashboardInfo);

                    result.Body.HttpUrl = smsPanelLink;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "tokenfromsms")
                {
                    ssoRequest.UserName = GerUserLoginBySmsProviderCredentials(ssoRequest);

                    CheckOwnerDataCompanyUser(ssoRequest.CompanyCode, ssoRequest.UserName);

                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoToken", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    var apiResponseAuthResult = GetAuthResultFromTokenString(response.Body);
                    if (!apiResponseAuthResult.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                        {
                            ExceptionMessage = apiResponseAuthResult.ExceptionMessage
                        };
                    }

                    destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "companycode", Value = ssoRequest.CompanyCode });
                    destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "username", Value = ssoRequest.UserName });
                    destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "usertoken", Value = response.Body });
                    destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "iprequest", Value = Helper.GetApiRequest().ClientIP });

                    result.Body.AuthToken = response.Body;
                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Body.AuthResult = apiResponseAuthResult.Body;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "smscart")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoToken", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    var apiResponseAuthResult = GetAuthResultFromTokenString(response.Body);
                    if (!apiResponseAuthResult.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                        {
                            ExceptionMessage = apiResponseAuthResult.ExceptionMessage
                        };
                    }

                    var authResult = apiResponseAuthResult.Body;
                    authResult.CacheManagerInfo = null;
                    authResult.OperationAuthorizations = null;

                    result.Body.AuthToken = response.Body;
                    result.Body.HasInternalToken = true;
                    result.Body.AuthResult = authResult;

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "smsarea" || ssoRequest.SsoType.ToLower() == "customerareassosec")
                {
                    result.Body.AuthToken = GetCryptedSsoToken(ssoRequest);
                    result.Body.HasInternalToken = true;
                    result.Body.AuthResult = null;

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "office365renew")
                {
                    var automaticRenewal = GetAutomaticRenewal(ssoRequest);
                    var autoReneweResponse = ExecuteWorkflowEx<AutomaticRenewal, bool>(automaticRenewal, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFPayment.WFPutAutomaticRenewal", false);
                    if (!autoReneweResponse.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                        {
                            ExceptionMessage = autoReneweResponse.ExceptionMessage
                        };
                    }
                    if (destinationUrl.Contains("%SsoToken%") || (!string.IsNullOrEmpty(ssoRequest.UserName) && ssoRequest.UserName != UserContext.UserName))
                    {
                        var response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoToken", false);
                        if (!response.Success)
                        {
                            return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                            {
                                ExceptionMessage = response.ExceptionMessage
                            };
                        }

                        var apiResponseAuthResult = GetAuthResultFromTokenString(response.Body);
                        if (!apiResponseAuthResult.Success)
                        {
                            return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                            {
                                ExceptionMessage = apiResponseAuthResult.ExceptionMessage
                            };
                        }

                        var authToken = response.Body;

                        // SET SSOTOKEN PARAMETER TO URL
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "SsoToken", Value = authToken });
                        result.Body.AuthToken = authToken;
                        result.Body.HasInternalToken = true;
                        result.Body.AuthResult = apiResponseAuthResult.Body;
                    }
                    else
                    {
                        result.Body.HasInternalToken = false;
                    }

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "client_area_pec")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreatePecSsoCrypt", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_CRYPT_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    destinationUrl = string.Format("{0}?{1}", destinationUrl, response.Body);

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "hosting-ca")
                {
                    ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateHostingSsoCrypt", false);
                    if (!response.Success || string.IsNullOrWhiteSpace(response.Body))
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_CRYPT_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Body.ActionParameters = new Dictionary<string, string>() { { "TOKEN_SSO", response.Body } };
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "esecurity-ca")
                {
                    ApiResponse<Dictionary<string, string>> response = ExecuteWorkflowEx<SsoRequest, Dictionary<string, string>>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateEsecuritySsoCrypt", false);
                    if (!response.Success)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_CRYPT_FAILED)
                        {
                            ExceptionMessage = response.ExceptionMessage
                        };
                    }

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Body.ActionParameters = response.Body;
                    result.Success = true;
                }
                else if (ssoRequest.SsoType.ToLower() == "customer-area-core" || ssoRequest.SsoType.ToLower() == "ecommerce-core")
                {
                    var apiRequest = this.Helper.GetApiRequest();
                    var ssoProvider = new ArubaCoreSso.SsoProvider(apiRequest.RequestID, apiRequest.ClientIP, UserContext.CompanyID);
                    ArubaCoreSso.SsoResult ssoResult = ssoProvider.PerformSso(ssoRequest.UserName);
                    if (!ssoResult.IsSuccess)
                    {
                        return new ApiResponse<ReadModel.SsoResponse>(ssoResult.Exception.MessageCode)
                        {
                            ExceptionMessage = ssoResult.Exception.ToString()
                        };
                    }
                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Body.ActionParameters = new Dictionary<string, string>() { { "access_token", ssoResult.Token } };
                    result.Success = true;
                }
                // OTHER DYNAMIC CASES FOR NEW ARCH (customerarea, cart...)
                else
                {
                    // Retrive the SsoToken only when needed, to improve performance of the api
                    if (destinationUrl.Contains("%SsoToken%") || (!string.IsNullOrEmpty(ssoRequest.UserName) && ssoRequest.UserName != UserContext.UserName))
                    {
                        ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoToken", false);
                        if (!response.Success)
                        {
                            return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                            {
                                ExceptionMessage = response.ExceptionMessage
                            };
                        }

                        var apiResponseAuthResult = GetAuthResultFromTokenString(response.Body);
                        if (!apiResponseAuthResult.Success)
                        {
                            return new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                            {
                                ExceptionMessage = apiResponseAuthResult.ExceptionMessage
                            };
                        }

                        var authToken = response.Body;

                        // SET SSOTOKEN PARAMETER TO URL
                        destinationUrl = ssoReadModelInterface.SetParameterToUrl(destinationUrl, new SsoRequestParameter { Name = "SsoToken", Value = authToken });
                        result.Body.AuthToken = authToken;
                        result.Body.HasInternalToken = true;
                        result.Body.AuthResult = apiResponseAuthResult.Body;
                    }
                    else
                    {
                        result.Body.HasInternalToken = false;
                    }

                    result.Body.HttpUrl = destinationUrl;
                    result.Body.HttpMethod = destinationHttpMethod;
                    result.Success = true;
                }
            }
            catch (WorkflowOperationException wex)
            {
                result = new ApiResponse<ReadModel.SsoResponse>();

                result.Success = false;
                result.SetMessageCode(wex.MessageCode);
                result.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                result = new ApiResponse<ReadModel.SsoResponse>(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return result;
        }

        [HttpGet]
        public ApiResponse<DestinationAuthModeResponse> DestinationAuthMode(string DestinationUrl)
        {
            TECHNO_COMM_ReadModelInterface _technoInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ApiResponse<DestinationAuthModeResponse> response = new ApiResponse<DestinationAuthModeResponse>();

            if (DestinationUrl == null || DestinationUrl.IsEmpty())
            {
                response.Success = false;
                response = new ApiResponse<DestinationAuthModeResponse>(MessageCodesSSO.ERR_ACU_DESTINATION_ERROR)
                {
                    ExceptionMessage = "DestinationUrl cannot be null"
                };
                return response;
            }


            try
            {
                var value = _technoInterface.GetAuthModeDestination(DestinationUrl);
                if (value == null ||
                   !string.Equals(value, Enum.GetName(typeof(DestinationAuthModeType), DestinationAuthModeType.Ciam), StringComparison.InvariantCultureIgnoreCase))
                    value = Enum.GetName(typeof(DestinationAuthModeType), DestinationAuthModeType.Cerbero);
                response.Success = true;
                DestinationAuthModeResponse destinationAuthModeResponse = new DestinationAuthModeResponse();
                destinationAuthModeResponse.DestinationAuthMode = value;
                response.Body = destinationAuthModeResponse;
            }
            catch (Exception e)
            {
                response = new ApiResponse<DestinationAuthModeResponse>(MessageCodesSSO.ERR_ACU_DESTINATION_ERROR)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<CiamTokenResponse> CiamToken(CiamTokenRequest ciamTokenRequest)
        {

            ApiResponse<CiamTokenResponse> response = new ApiResponse<CiamTokenResponse>();
            CiamTokenResponse ciamTokenResponse = new CiamTokenResponse();

            var apiRequest = this.Helper.GetApiRequest();

            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();

            var loginRequest = new CheckLoginRequest()
            {
                UserName = ciamTokenRequest.Username,
                Password = ciamTokenRequest.CerberoTokenOrPassword,
                IPRequest = Helper.GetApiRequest().ClientIP
            };


            var resultLogin = cerberoService.CheckLogin(loginRequest, UserContext.CompanyID);

            if (resultLogin.ResponseResult.Success)
            {
                try
                {
                    var cancellationTokenSource = new CancellationTokenSource(OperationTimeoutMilliSeconds);

                    if (resultLogin.ResponseData.isToken)
                    {
                        var ssoProvider = new ArubaCoreSso.SsoProvider(apiRequest.RequestID, apiRequest.ClientIP, UserContext.CompanyID);

                        ArubaCoreSso.SsoResult ssoResult = ssoProvider.PerformSso(ciamTokenRequest.Username);

                        if (!ssoResult.IsSuccess)
                        {
                            return new ApiResponse<CiamTokenResponse>(ssoResult.Exception.MessageCode)
                            {
                                ExceptionMessage = ssoResult.Exception.ToString()
                            };
                        }
                        ciamTokenResponse.CiamToken = ssoResult.Token;
                    }
                    else
                        ciamTokenResponse.CiamToken = GetAccessToken(ciamTokenRequest.Username, ciamTokenRequest.CerberoTokenOrPassword, cancellationTokenSource.Token, ignoreInvalidGrantError: true);


                    response.Body = ciamTokenResponse;
                    response.Success = true;
                }
                catch (WorkflowOperationException ex)
                {
                    response.ExceptionMessage = ex.ToStringEx();
                }
                catch (Exception ex)
                {
                    response.ExceptionMessage = new WorkflowOperationException(MessageCodesSSO.ERR_ACU_CIAMTOKEN_ERROR, ex).ToStringEx();
                }

                return response;
            }

            response.ExceptionMessage = MessageCodeAuth.AUTH_FORBIDDEN.ToString();
            response.Body = null;
            response.Success = false;
            return response;
        }
        private string GetCryptedSsoToken(SsoRequest ssoRequest)
        {
            var result = new ApiResponse<ReadModel.SsoResponse> { Body = new ReadModel.SsoResponse() };
            ApiResponse<string> response = ExecuteWorkflowEx<SsoRequest, string>(ssoRequest, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFSSO.WFCreateSsoToken", false);

            if (!response.Success)
            {
                throw new Exception(response.ExceptionMessage);
            }

            string encryptionKey = (string)Registry.GetValue(@"HKEY_LOCAL_MACHINE\Software\Aruba\OneArchitecture\TheKeys", "CryptKeyForSSO", null);
            if (string.IsNullOrWhiteSpace(encryptionKey))
            {
                throw new Exception("Cannot find encryption key 'CryptKeyForSSO' in the registry.");
            }

            return response.Body.Encrypt(encryptionKey);
        }

        private string GetAccessToken(string login, string password, CancellationToken cancellationToken, bool ignoreInvalidGrantError)
        {
            string accessToken = null;
            try
            {
                var keykloakInterface = new KeyCloakInterface(KeycloakApiUrl, KeycloakClientId, KeycloakClientSecret, login, password, KeycloakScope);
                accessToken = keykloakInterface.GetAccessToken(cancellationToken);
            }
            catch (WorkflowOperationException woe) when (IgnoreWrongUserCredentialsError(ignoreInvalidGrantError, woe.MessageCode.Code))
            {
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_GENERALFAILURE, ex);
            }
            return accessToken;
        }


        private string GerUserLoginBySmsProviderCredentials(SsoRequest ssoRequest)
        {
            var username = ssoRequest.ExternalLogin;
            var password = ssoRequest.ExternalPwd.GetClearTextValue();

            TECHNO_SERV_ReadModelInterface technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            string login = technoReadModel.GerUserLoginBySmsProviderCredentials(username, password);

            if (string.IsNullOrWhiteSpace(login))
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_TOKEN_USER_NOT_EXIST);
            }

            return login;
        }

        private string GetParameterValue(IEnumerable<SsoRequestParameter> parameters, string paramName)
        {
            if (parameters.Any(p => p.Name == paramName))
            {
                return parameters.First(p => p.Name == paramName).Value;
            }

            return string.Empty;
        }

        private static bool IgnoreWrongUserCredentialsError(bool ignoreError, string messageCode) => ignoreError && messageCode == MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_INVALIDGRANT.Code;

        private AutomaticRenewal GetAutomaticRenewal(SsoRequest ssoRequest)
        {
            var automaticRenewal = new AutomaticRenewal();
            automaticRenewal.AddressIp = Helper.GetApiRequest().ClientIP;
            automaticRenewal.Enable = false;
            automaticRenewal.ProductFamily = Business.DTO.Enums.ProductFamily.Other;
            automaticRenewal.Quantity = 1;
            automaticRenewal.ServiceType = Business.DTO.Enums.ServiceType.Office365;
            automaticRenewal.SkipNotifyMail = true;
            automaticRenewal.UserType = Business.DTO.Enums.UserType.Login;
            automaticRenewal.Company = GetValue<int>(ssoRequest.AdditionalParameters, "CompanyId");
            automaticRenewal.ServiceId = GetValue<int>(ssoRequest.AdditionalParameters, "ServiceId");
            automaticRenewal.UserLogin = ssoRequest.UserName;

            return automaticRenewal;
        }

        private T GetValue<T>(List<SsoRequestParameter> parameters, string parameterName)
        {
            T returnValue = default(T);
            SsoRequestParameter parameter = parameters.FirstOrDefault(p => p.Name == parameterName);
            if (parameter != null)
                return ConvertValue<T>(parameter.Value);
            else
                return returnValue;
        }

        private T ConvertValue<T>(string value)
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
    }
}