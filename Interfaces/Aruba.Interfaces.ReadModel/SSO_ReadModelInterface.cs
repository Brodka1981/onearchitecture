using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.SSO;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aruba.Interfaces.ReadModel
{
    public class SSO_ReadModelInterface : ModelInterfaceBase
    {
        private readonly ArubaConfigReadDAL dalConfig = new ArubaConfigReadDAL();

        public SSO_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public GetSsoDestionationInfo GetSsoDestination(string companyCode, string brandCode, string serviceName, int? cloudCompanyId)
        {
            return dalConfig.Context.GetSsoDestination(companyCode, brandCode, serviceName, cloudCompanyId).Select(x =>
                new GetSsoDestionationInfo()
                {
                    DestinationHttpMethod = x.DestinationHttpMethod,
                    DestinationUrl = x.DestinationUrl,
                    RequiredBrandCodes = x.RequiredBrandCodes.ToListString(),
                    RequiredRoles = x.RequiredRoles.ToListString(),
                    RequiredSubjectTypes = x.RequiredSubjectTypes.ToListInt()
                }).FirstOrDefault();
        }

        public Dictionary<string, string> GetSsoDestinationParameters(string companyCode, string brandCode, string serviceName, int? cloudCompanyId, List<SsoRequestParameter> additionalParameters)
        {
            Dictionary<string, string> list =
                dalConfig.Context.GetSsoDestinationParameters(companyCode, brandCode, serviceName, cloudCompanyId)
                    .ToDictionary(p => p.ParameterName, p => p.ParameterValue);


            var indexes = list.Keys.ToList();

            for (int i = 0; i < list.Count; i++)
            {
                list[indexes[i]] = SetParametersToUrl(list[indexes[i]], additionalParameters, false);
            }

            return list;
        }

        public string SetParametersToUrl(string url, List<SsoRequestParameter> additionalParameters, bool htmlEncode = true)
        {
            if (string.IsNullOrEmpty(url) || additionalParameters == null || additionalParameters.Count == 0)
                return url;

            foreach (var additionalParameter in additionalParameters)
            {
                url = SetParameterToUrl(url, additionalParameter, htmlEncode);
            }

            return url;
        }

        public string SetParameterToUrl(string url, SsoRequestParameter additionalParameter, bool htmlEncode = true)
        {
            if (string.IsNullOrEmpty(url) || additionalParameter == null)
                return url;

            string value = (htmlEncode ? System.Web.HttpUtility.UrlEncode(additionalParameter.Value) : additionalParameter.Value) ?? String.Empty;

            url = url.ReplaceEx(string.Format("%{0}%", additionalParameter.Name), value, false);

            return url;
        }

        public string GetOceanoIDforCustomer(CustomerInfo customerInfo, string userName)
        {
            CUST_ReadModelInterface custReadModel = new CUST_ReadModelInterface(UserContext);

            var clientAna = new Aruba.ServiceReferences.OceanoAnagraficaService.AnagraficaClient();

            var resGetIdAna = clientAna.GetIdAnagrafica(new ServiceReferences.OceanoAnagraficaService.DtoGetIdAnagrafica()
            {
                SubjectCode = customerInfo.CustomerCode,
                CodiceAzienda = customerInfo.CompanyCode,
                CodiceFiscale = customerInfo.ContactData.FiscalCode,
                PartitaIva = !String.IsNullOrEmpty(customerInfo.ContactData.VatNumber1) ? customerInfo.ContactData.VatNumber1 : customerInfo.ContactData.VatNumber2
            });

            string idAna = string.Empty;

            switch (resGetIdAna.NumeroErrore)
            {
                case 0:
                    idAna = resGetIdAna.Valore;
                    break;
                default:
                    throw new Exception("GetIdAnagrafica: " + resGetIdAna.NumeroErrore + " - " + resGetIdAna.DescrizioneErrore);
            }

            return idAna;
        }

        //public string GetSmsPanelLink(string hostTrendoo, string requestTokenUrl, string userName, string smsLogin, string defaultUsername, string defaultPassword, string emailDiRegistrazione = null, bool isTokenCerbero =false)
        //{
        //    var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

        //    var login = technoReadModel.GetLoginByUsernameMobyt(smsLogin);
        //    if (string.IsNullOrEmpty(login))
        //    {
        //        throw new InvalidOperationException(String.Format("Error: smsLogin not exists or not v2"));
        //    }
        //    if (!login.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        throw new InvalidOperationException(String.Format("Error: request login and sms login are different"));
        //    }

        //    var smsSecurePassword = technoReadModel.GetSecurePassword(smsLogin);
        //    var smsPassword = smsSecurePassword.GetClearTextValue();
        //    if (string.IsNullOrEmpty(smsPassword))
        //    {
        //        throw new InvalidOperationException(String.Format("Error: smsPassword not exists or not v2"));
        //    }

        //    if (emailDiRegistrazione != null)
        //    {
        //        //SSO se IsTokenCerbero -> ho il valore del token in smsPassword
        //        return GetSmsSessionUserToken(hostTrendoo, requestTokenUrl, emailDiRegistrazione, smsPassword, defaultUsername, defaultPassword,isTokenCerbero);
        //    }
        //    else
        //    {
        //        return GetSmsSessionUserToken(hostTrendoo, requestTokenUrl, smsLogin, smsPassword, defaultUsername, defaultPassword);
        //    }
        // }

        public string GetSmsPanelLink(string hostTrendoo, string requestTokenUrl, string userName, string userNameMobyt, string defaultUsername, string defaultPassword, USP_SMS_GetDashboardInfoFromUsername_Result dashboardInfo)
        {
            var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            var login = technoReadModel.GetLoginByUsernameMobyt(userNameMobyt);
            if (string.IsNullOrEmpty(login))
            {
                throw new InvalidOperationException(String.Format("Error: smsLogin not exists or not v2"));
            }
            if (!login.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new InvalidOperationException(String.Format("Error: request login and sms login are different"));
            }

            var smsSecurePasswordOrToken = technoReadModel.GetSecurePassword(userNameMobyt);
            var smsPasswordOrAccessToken = smsSecurePasswordOrToken.GetClearTextValue();
            if (string.IsNullOrEmpty(smsPasswordOrAccessToken))
            {
                throw new InvalidOperationException(String.Format("Error: smsPassword not exists or not v2"));
            }

            if (dashboardInfo.IsTokenCerbero)
            {
                // SSO s IsTokenCerbero -> ho il valore del token in smsPassword
                // abbiamo già tutti i dati che ci servono possiamo rimandare alla SSOLINK
                return GetSmsSessionUserToken(hostTrendoo, smsPasswordOrAccessToken, dashboardInfo.IdSubAccount);
            }
            else
            {
                if (dashboardInfo.MailDiregistrazione != null)
                {
                    return GetSmsSessionUserToken(hostTrendoo, requestTokenUrl, userNameMobyt, dashboardInfo.MailDiregistrazione, smsPasswordOrAccessToken, defaultUsername, defaultPassword);
                }
                else
                {
                    return GetSmsSessionUserToken(hostTrendoo, requestTokenUrl, userNameMobyt, smsPasswordOrAccessToken, defaultUsername, defaultPassword);
                }
            }
        }

        private string GetSmsSessionUserToken(string hostTrendoo, string smsAccessToken, int idsubAccount)
        {
            string userKey_AccessToken_Token = $"{idsubAccount};{smsAccessToken}";
            return GetSmsSsoLink(hostTrendoo, userKey_AccessToken_Token, useAccessToken_Token: true);
        }

        private string GetSmsSessionUserToken(string hostTrendoo, string requestTokenUrl, string userNameMobyt, string smsLoginOrMailDiregistrazione, string smsPassword, string defaultUsername, string defaultPassword)
        {
            string userKeySessionId = null;
            try
            {
                userKeySessionId = GetUserKeyAndSessionId(hostTrendoo, requestTokenUrl, smsLoginOrMailDiregistrazione, smsPassword);
            }
            catch { }

            if (string.IsNullOrEmpty(userKeySessionId))
            {
                //reset password with admin credentials
                SmsResetPassword(userNameMobyt, smsPassword, hostTrendoo, defaultUsername, defaultPassword);
                userKeySessionId = GetUserKeyAndSessionId(hostTrendoo, requestTokenUrl, smsLoginOrMailDiregistrazione, smsPassword);
            }
            return GetSmsSsoLink(hostTrendoo, userKeySessionId);

        }

        private string GetSmsSessionUserToken(string hostTrendoo, string requestTokenUrl, string userNameMobyt, string smsPassword, string defaultUsername, string defaultPassword)
        {
            string userKeySessionId = null;
            try
            {
                userKeySessionId = GetUserKeyAndSessionId(hostTrendoo, requestTokenUrl, userNameMobyt, smsPassword);
            }
            catch { }

            if (string.IsNullOrEmpty(userKeySessionId))
            {
                //reset password with admin credentials
                SmsResetPassword(userNameMobyt, smsPassword, hostTrendoo, defaultUsername, defaultPassword);
                userKeySessionId = GetUserKeyAndSessionId(hostTrendoo, requestTokenUrl, userNameMobyt, smsPassword);
            }
            return GetSmsSsoLink(hostTrendoo, userKeySessionId);

        }

        private string GetUserKeyAndSessionId(string host, string requestTokenUrl, string smsLogin, string smsPassword)
        {
            var parameters = new List<SsoRequestParameter>();
            //parameters.Add(new SsoRequestParameter { Name = "usernameSMS", Value = smsLogin });
            //parameters.Add(new SsoRequestParameter { Name = "passwordSMS", Value = smsPassword });
            parameters.Add(new SsoRequestParameter { Name = "host", Value = host });

            requestTokenUrl = SetParametersToUrl(requestTokenUrl, parameters);

            //get session id from trendoo
            string token;
            using (HttpClient httpClient = new HttpClient())
            {
                string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes(smsLogin
                + ":" + smsPassword));

                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + encoded);
                System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        new System.Net.Security.RemoteCertificateValidationCallback(
                        delegate
                        { return true; }
                );
                var res = httpClient.GetStringAsync(requestTokenUrl).Result;
                token = res;
                System.Net.ServicePointManager.ServerCertificateValidationCallback = null;
            }
            if (String.IsNullOrEmpty(token) || token.Split(';').Count() < 2)
            {
                throw new Exception(String.Format("Token invalid"));
            }
            return token;
        }

        private string FixHost(string hostname)
        {
            if (!hostname.StartsWith("http://") && !hostname.StartsWith("https://"))
                hostname = "https://" + hostname;
            if (hostname.StartsWith("http://"))
                hostname = hostname.Replace("http://", "https://");
            if (hostname.EndsWith("/"))
            {
                hostname = hostname.Substring(0, hostname.Length - 1);
            }
            return hostname;
        }

        private string GetSmsSsoLink(string host, string token, bool useAccessToken_Token = false)
        {
            host = FixHost(host);

            var smsPanelLink = "";
            var user_key = token.Split(';')[0].Trim();

            var requestUrl = String.Format("{0}/API/v1.0/REST/dashboard", host);

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);
                if (useAccessToken_Token)
                {
                    var access_token = token.Split(';')[1].Trim();
                    httpClient.DefaultRequestHeaders.Add("access_token", access_token);
                }
                else
                {
                    var session_key = token.Split(';')[1].Trim();
                    httpClient.DefaultRequestHeaders.Add("session_key", session_key);
                }
                var res = httpClient.GetStringAsync(requestUrl).Result;
                smsPanelLink = res;
            }
            return smsPanelLink;
        }

        private string GetTrendooUserKeySessionId(string Trendoo_Host, string Trendoo_Username, string Trendoo_Password)
        {
            var CompanyCode = UserContext.CompanyCode;//ARUBA
            var BrandCode = UserContext.CompanyCode;//ARUBA
            var SsoType = "smsPanel";
            var getSsoDestionationInfo = GetSsoDestination(CompanyCode, BrandCode, SsoType, null);
            if (getSsoDestionationInfo == null)
            {
                throw new InvalidOperationException("ERR_GET_SSO_INVALID_TYPE");
            }

            var requestTokenUrl = getSsoDestionationInfo.DestinationUrl;
            var userKeySessionId = GetUserKeyAndSessionId(Trendoo_Host, requestTokenUrl, Trendoo_Username, Trendoo_Password);
            return userKeySessionId;
        }

        public bool SmsResetPassword(SmsResetPassword smsResetPassword, string Trendoo_Host, string Trendoo_Username, string Trendoo_Password)
        {
            string token = GetTrendooUserKeySessionId(Trendoo_Host, Trendoo_Username, Trendoo_Password);
            return SmsResetPasswordTrendooFromAdmin(Trendoo_Host, token, smsResetPassword.SmsLogin, smsResetPassword.NewPassword.GetClearTextValue());
        }

        private bool SmsResetPassword(string userNameMobyt, string smsPassword, string Trendoo_Host, string Trendoo_Username, string Trendoo_Password)
        {
            string token = GetTrendooUserKeySessionId(Trendoo_Host, Trendoo_Username, Trendoo_Password);
            return SmsResetPasswordTrendooFromAdmin(Trendoo_Host, token, userNameMobyt, smsPassword);
        }

        private bool SmsResetPasswordTrendooFromAdmin(string host, string token, string userNameMobyt, string newPassword)
        {
            host = FixHost(host);

            var response1 = false;
            var response2 = false;
            var user_key = token.Split(';')[0].Trim();
            var session_key = token.Split(';')[1].Trim();
            var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            var idSubAccount = technoReadModel.GetIDSubAccountByUsernameMobyt(userNameMobyt);


            if (idSubAccount == null || idSubAccount == 0)
            {
                throw new InvalidOperationException(String.Format("Error: iDSubAccount not exists or not v2"));
            }


            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Session_key", session_key);
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);

                string body = String.Format("{{\"passwd\":\"{0}\"}}", newPassword);
                var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

                var requestUrl = String.Format("{0}/API/v1.0/REST/subaccount/{1}/changepwd", host, idSubAccount);

                var res = httpClient.PostAsync(requestUrl, content).Result;

                if (res.IsSuccessStatusCode)
                {
                    //If ok: result = "{\"result\":\"OK\"}"
                    var result = res.Content.ReadAsStringAsync().Result.RemoveWhitespacesSmart().ToUpper();
                    if (result.Contains("\"OK\""))
                    {
                        response1 = true;
                    }
                }
            }


            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Session_key", session_key);
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);

                string body = String.Format("{{\"passwd\":\"{0}\"}}", newPassword);
                var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

                var requestUrl = String.Format("{0}/API/v1.0/REST/subaccount/{1}/changepwd/api", host, idSubAccount);

                var res = httpClient.PostAsync(requestUrl, content).Result;

                if (res.IsSuccessStatusCode)
                {
                    //If ok: result = "{\"result\":\"OK\"}"
                    var result = res.Content.ReadAsStringAsync().Result.RemoveWhitespacesSmart().ToUpper();
                    if (result.Contains("\"OK\""))
                    {
                        response2 = true;
                    }
                }
            }

            return response1 && response2;
        }
        private bool SmsResetPasswordTrendoo(string host, string token, string newPassword)
        {
            host = FixHost(host);

            var response1 = false;
            var response2 = false;
            var user_key = token.Split(';')[0].Trim();
            var session_key = token.Split(';')[1].Trim();


            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Session_key", session_key);
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);


                var requestUrl = String.Format("{0}/API/v1.0/REST/pwdreset?password=%passwordSMS%", host);
                requestUrl = SetParameterToUrl(requestUrl, new SsoRequestParameter { Name = "passwordSMS", Value = newPassword });

                var content = new StringContent("");// (body, Encoding.UTF8, "application/json");

                var res = httpClient.PostAsync(requestUrl, content).Result;

                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result.Trim();
                    if (result.Equals("true", StringComparison.InvariantCultureIgnoreCase))
                    {
                        response1 = true;
                    }
                }
            }

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Session_key", session_key);
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);


                var requestUrl = String.Format("{0}/API/v1.0/REST/pwdreset/api", host);

                string body = String.Format("{{\"passwd\":\"{0}\"}}", newPassword);
                var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

                var res = httpClient.PostAsync(requestUrl, content).Result;

                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result.Trim();
                    if (result.Equals("true", StringComparison.InvariantCultureIgnoreCase))
                    {
                        response2 = true;
                    }
                }
            }

            return response1 && response2;
        }

        public decimal SmsGetSubAccountCreditEuro(int SubaccountId, string Trendoo_Host, string Trendoo_Username, string Trendoo_Password)
        {
            string token = GetTrendooUserKeySessionId(Trendoo_Host, Trendoo_Username, Trendoo_Password);

            return SmsGetSubAccountCreditEuroFromAdmin(Trendoo_Host, token, SubaccountId);
        }

        private decimal SmsGetSubAccountCreditEuroFromAdmin(string host, string token, int idSubAccount)
        {
            host = FixHost(host);

            decimal response = -1.0M;
            var user_key = token.Split(';')[0].Trim();
            var session_key = token.Split(';')[1].Trim();

            var requestUrl = String.Format("{0}/API/v1.0/REST/subaccount/{1}", host, idSubAccount);


            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Session_key", session_key);
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);

                var res = httpClient.GetAsync(requestUrl).Result;

                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result.RemoveWhitespacesSmart();
                    dynamic obj = JsonConvert.DeserializeObject(result);

                    decimal creditSum = 0;
                    string credits = obj["credits-sum"];
                    if (Decimal.TryParse(credits.Replace("&euro;", "").Replace("€", "").Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator), NumberStyles.Currency, CultureInfo.InvariantCulture, out creditSum))
                        response = creditSum;
                }
            }
            return response;
        }



        public string SmsGetSubAccountMailRegistrazioneFromAdmin(int idSubAccount, string trendoo_Host, string trendoo_Username, string trendoo_Password)
        {
            string token = GetTrendooUserKeySessionId(trendoo_Host, trendoo_Username, trendoo_Password);
            trendoo_Host = FixHost(trendoo_Host);

            string response = string.Empty;
            var user_key = token.Split(';')[0].Trim();
            var session_key = token.Split(';')[1].Trim();

            var requestUrl = String.Format("{0}/API/v1.0/REST/subaccount/{1}", trendoo_Host, idSubAccount);


            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Session_key", session_key);
                httpClient.DefaultRequestHeaders.Add("user_key", user_key);

                var res = httpClient.GetAsync(requestUrl).Result;

                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result.RemoveWhitespacesSmart();
                    dynamic obj = JsonConvert.DeserializeObject(result);
                    response = obj["registration-email"];
                }
            }
            return response;
        }
    }
}