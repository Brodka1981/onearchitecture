using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Microsoft.SqlServer.Server;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Aruba.Workflow.Sms
{
    public class OPSmsSyncTrendoo : OperationBase<bool, ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        private readonly string _trendooHost = ConfigurationManager.AppSettings["Trendoo_Host"];
        private readonly string _trendooAdminUserName = ConfigurationManager.AppSettings["Trendoo_Username"];
        private readonly string _trendooAdminPassword = ConfigurationManager.AppSettings["Trendoo_Password"];
        private readonly int Name_SurnameFieldlimit = ConfigurationManager.AppSettings["Sms.Trendoo.SyncTrendoo.TrendooName_SurnameFieldlimit"].ToInt();
        private readonly int City_Province_CFFieldlimit = ConfigurationManager.AppSettings["Sms.Trendoo.SyncTrendoo.TrendooCity_Province_CFFieldlimit"].ToInt();
        private readonly int ZipCodeFieldlimit = ConfigurationManager.AppSettings["Sms.Trendoo.SyncTrendoo.TrendooZipCodeFieldlimit"].ToInt();
        private readonly int Address_CompanyNameFieldlimit = ConfigurationManager.AppSettings["Sms.Trendoo.SyncTrendoo.TrendooAddress_CompanyNameFieldlimit"].ToInt();


        private ISmsRestConnection _trendooRestService = null;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSmsSyncTrendoo(bool parameter) : base(parameter)
        {
            _trendooRestService = ServiceManager.GetTrendooRestClient(_trendooHost, _trendooAdminUserName, _trendooAdminPassword);
        }

        public override void Run()
        {
            Result = new ProfileSchedulerResult();

            try
            {
                var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var profileBatchSize = ConfigurationManager.AppSettings["Sms.Trendoo.SyncTrendoo.ProfileProcessingBatchSize"].ToInt(20);

                List<SmsTrendooProfile> trendooProfiles = technoReadModelInterface.GetTrendooProfilesForTrendooSync();
                int processedProfileCount = 0;

                while (true)
                {
                    SmsTrendooProfile[] batch = trendooProfiles.Skip(processedProfileCount).Take(profileBatchSize).ToArray();
                    if (batch.Length == 0)
                    {
                        break;
                    }

                    Task<ProfileSchedulerResult.ProfileInfo>[] syncTrendooProfilesTasks =
                        batch.Select(profile => Task.Run(() => ProcessProfile(technoReadModelInterface, profile))).ToArray();
                    Task.WaitAll(syncTrendooProfilesTasks);


                    var processedProfiles = syncTrendooProfilesTasks.Select(syncTrendooProfileTask => syncTrendooProfileTask.Result);
                    Result.ProcessedProfiles.AddRange(processedProfiles);

                    processedProfileCount = processedProfileCount + profileBatchSize;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SYNC_TRENDOO_PROFILE_PROCESS_FAILURE, e);
            }

            //var profilesWithError = Result.ProcessedProfiles.Where(profile => !profile.Success).ToList();
            //if (profilesWithError.Count > 0)
            //{
            //    var profilesName = string.Join(", ", profilesWithError.Select(profile => string.Format("{0}: {1}", profile.ProfileName, profile.Error)));

            //    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SYNC_TRENDOO_PROFILE_SYNC_LAST_USE_DATE_FAILURE, profilesName);
            //}
        }

        public override void Reverse()
        {
        }

        private ProfileSchedulerResult.ProfileInfo ProcessProfile(TECHNO_SERV_ReadModelInterface technoReadModelInterface, SmsTrendooProfile profile)
        {
            bool? successSyncLastUse = null;
            bool? successSyncRegistrationMail = null;
            bool? successSyncSSOToken = null;
            string errorSyncLastUse = null;
            string errorSyncRegistrationMail = null;
            string errorSyncSSOToken = null;

            var result = new ProfileSchedulerResult.ProfileInfo
            {
                ProfileName = profile.ProfileName,
                SmsMobytId = profile.IDSmsMobyt,
                Error = null,
                Success = true,

            };

            if (profile.IDSubAccount.HasValue)
            {
                Subaccount currentSubacoount = null;

                try
                {
                    currentSubacoount = _trendooRestService.GetSubaccount(profile.IDSubAccount.Value);
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.Error = $"Errore eseguendo GetSubaccount su Profile name: {profile.ProfileName} IDSubAccount: {profile.IDSubAccount.Value}.\r\n{ex.ToString()}";
                    result.Error += "\r\nErrorSyncLastUse = \"Not attempted.\"";
                    result.Error += "\r\nErrorSyncRegistrationMail = \"Not attempted.\"";
                    result.Error += "\r\nErrorSyncSSOToken = \"Not attempted.\"";
                    return result;
                }



                // SyncLastUse
                try
                {
                    DateTime? dateOfLastUseOfTrendooProfile = GetDateOfLastUseOfTrendooProfile(profile, currentSubacoount);
                    if (dateOfLastUseOfTrendooProfile.HasValue && (!profile.LastUseDate.HasValue || dateOfLastUseOfTrendooProfile.Value > profile.LastUseDate.Value))
                    {
                        var technoModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                        technoModelInterface.UpdateSmsExpirationAlertAndLastUseDate(profile.IDSmsMobyt, false, dateOfLastUseOfTrendooProfile);
                        successSyncLastUse = true;
                        errorSyncLastUse = "Done.";
                    }
                    else
                    {
                        successSyncLastUse = true;
                        errorSyncLastUse = "Skipped, not necessary.";
                    }
                }
                catch (WebException wex)
                {
                    var statusCode = ((HttpWebResponse)wex.Response).StatusCode;
                    var response = new StreamReader(wex.Response.GetResponseStream()).ReadToEnd();
                    successSyncLastUse = false;
                    errorSyncLastUse = response;
                    if (statusCode == HttpStatusCode.NotFound && string.IsNullOrEmpty(response))
                    {
                        if (profile.IDSubAccount.HasValue)
                        {
                            //In this case I should disable the user, but before it is best to ask trendoo if this account is active or not 
                            //ISmsRestConnection trendooRestService = ServiceManager.GetTrendooRestClient(trendooRestHost, profile.ProfileName, profile.Password.GetClearTextValue());
                            // ISmsRestConnection trendooRestService = ServiceManager.GetTrendooRestClient(_trendooHostRest, _trendooAdminUserName, _trendooAdminPassword);

                            bool? isActive = _trendooRestService.IsSubaccountActive(profile.IDSubAccount.Value);
                            if (isActive.HasValue && !isActive.Value)
                            {
                                var technoModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                                technoModelInterface.SetDataDisattivazione(profile.IDSmsMobyt, DateTime.Now);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    successSyncLastUse = false;
                    errorSyncLastUse = ex.ToString();
                }



                // SyncRegistrationMail
                // SWALSD-1452
                if (string.IsNullOrEmpty(profile.MailDiRegistrazione) || string.IsNullOrEmpty(currentSubacoount.RegistrationEmail) || !string.Equals(profile.MailDiRegistrazione, currentSubacoount.RegistrationEmail))
                {
                    try
                    {
                        SyncronizeMailRegistration(profile, ref currentSubacoount);
                        successSyncRegistrationMail = true;
                        errorSyncRegistrationMail = "Done.";
                    }
                    catch (Exception ex)
                    {
                        successSyncRegistrationMail = false;
                        errorSyncRegistrationMail = ex.ToString();
                    }
                }
                else
                {
                    successSyncRegistrationMail = true;
                    errorSyncRegistrationMail = "Skipped, not necessary.";
                }




                // SyncSSOToken
                // https://jira.aruba.it/browse/SWALSD-1499 - SMS - gestione SSO
                // ottenimento token subaccount, sostituzione in Cerbero della psw con il token
                if (!profile.IsTokenCerbero)
                {
                    try
                    {
                        SaveToken(technoReadModelInterface, profile, currentSubacoount);
                        successSyncSSOToken = true;
                        errorSyncSSOToken = "Done.";
                    }
                    catch (Exception ex)
                    {
                        var loginResult = this.CheckProfilePassword(technoReadModelInterface, profile, currentSubacoount);
                        successSyncSSOToken = false;
                        errorSyncSSOToken = ex.ToString() + $"\r\n {_trendooHost}\\login Result {loginResult}";
                    }
                }
                else
                {
                    successSyncSSOToken = true;
                    errorSyncSSOToken = "Skipped, not necessary.";
                }

                result.Success = successSyncLastUse.Value && successSyncRegistrationMail.Value && successSyncSSOToken.Value;
                result.Error = "No Errors. Ok.";
                result.Error += $"\r\nSuccessSyncLastUse = {successSyncLastUse}";
                result.Error += $"\r\nErrorSyncLastUse = {errorSyncLastUse}\r\n";
                result.Error += $"\r\nSuccessSyncRegistrationMail = {successSyncRegistrationMail}";
                result.Error += $"\r\nErrorSyncRegistrationMail = {errorSyncRegistrationMail}\r\n";
                result.Error += $"\r\nSuccessSyncSSOToken = {successSyncSSOToken}";
                result.Error += $"\r\nErrorSyncSSOToken = {errorSyncSSOToken}\r\n";
                return result;
            }
            else
            {
                result.Success = false;
                result.Error = "IdSubAccount mancante per " + profile.ProfileName + ".";
                result.Error += "\r\nErrorSyncLastUse = \"Not attempted.\"";
                result.Error += "\r\nErrorSyncRegistrationMail = \"Not attempted.\"";
                result.Error += "\r\nErrorSyncSSOToken = \"Not attempted.\"";
                return result;
            }

        }

        private string CheckProfilePassword(TECHNO_SERV_ReadModelInterface technoReadModelInterface, SmsTrendooProfile profile, Subaccount currentSubAccount)
        {
            string loginResult = string.Empty;
            string passwordMobyt;
            if (profile.IsPwdCerbero)
            {
                passwordMobyt = technoReadModelInterface.GetServicePasswordCerbero(profile.IDSmsMobyt);
            }
            else
            {
                passwordMobyt = profile.Password.GetClearTextValue();
            }

            try
            {
                if(!string.IsNullOrEmpty(currentSubAccount.RegistrationEmail))
                {
                    try
                    {
                        loginResult = " login by RegistrationMail: "; 
                        loginResult += string.Join(";", _trendooRestService.GetUserKeyAndSessionId(currentSubAccount.RegistrationEmail, passwordMobyt));
                    }
                    catch (Exception ex) 
                    {
                        loginResult += ex.Message;
                    }
                    try
                    {
                        loginResult += " by Login: ";
                        loginResult += string.Join(";", _trendooRestService.GetUserKeyAndSessionId(currentSubAccount.Login, passwordMobyt));
                    }
                    catch(Exception ex)
                    {
                        loginResult += ex.Message;
                    }
                }

               // loginResult = !string.IsNullOrEmpty(currentSubAccount.RegistrationEmail)
               //? string.Join(";", _trendooRestService.GetUserKeyAndSessionId(currentSubAccount.RegistrationEmail, passwordMobyt))
               //: string.Join(";", _trendooRestService.GetUserKeyAndSessionId(currentSubAccount.Login, passwordMobyt));

                loginResult += $"User : {currentSubAccount.RegistrationEmail} Login: {currentSubAccount.Login}";
            }
            catch (Exception ex)
            {
                return ex.Message;
                throw;
            }
            return loginResult;
        }

        private void SyncronizeMailRegistration(SmsTrendooProfile profile, ref Subaccount currentSubAccount)
        {
            if(currentSubAccount == null)
            {
                string errMsg = $"\r\nErrorSyncRegistrationMail = \"Not attempted.\" SubAccount : Not Found";
                throw new ArgumentNullException(errMsg);

            }
            if (profile == null)
            {
                string errMsg = $"\r\nErrorSyncRegistrationMail = \"Not attempted.\" Profile : Not Found";
                throw new ArgumentNullException(errMsg);

            }
            string mailDiregistrazioneDB = profile?.MailDiRegistrazione;
            string mailDiregistrazioneTrendoo = currentSubAccount?.RegistrationEmail;
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            string companyName;
            string name;
            string surname;
            string cell;
            string fiscalCode;
            string vat_number;
            string email;
            string address;
            string city;
            string cap;
            string province;

            CustomerInfoContactData profileAnagrafica;
            if (profile.IDAnagrafica.HasValue)
            {
                 profileAnagrafica = technoCustReadModelInterface.GetAnagraficaDetails(profile.IDAnagrafica.Value);
            }
            else
            {
                string errMsg = $"\r\nErrorSyncRegistrationMail = \"Not attempted.\" ProfileAnagrafica : Not Found  for {profile.ProfileName}";
                throw new ArgumentNullException(errMsg);
            }
            //Get current Anagrafica values 
            if (profileAnagrafica != null)
            {
                companyName = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.LastName)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Company_name) : profileAnagrafica.LastName;
                name = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.FirstName)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Name) : profileAnagrafica.FirstName;
                surname = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.LastName)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Surname) : profileAnagrafica.LastName;
                cell = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica?.MobilePhoneNumber?.Number)) ? IsNullOrWhiteSpaceValuePhone(currentSubAccount?.Mobile) : profileAnagrafica?.MobilePhoneNumber?.Number;
                fiscalCode = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.FiscalCode)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Fiscal_code) : profileAnagrafica.FiscalCode;
                vat_number = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.VatNumber1)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Vat_number) : profileAnagrafica.VatNumber1;
                email = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.Email)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Email) : profileAnagrafica.Email;
                address = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.StreetAddress)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Address) : profileAnagrafica.StreetAddress;
                city = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.City)) ? IsNullOrWhiteSpaceValue(currentSubAccount.City) : profileAnagrafica.City;
                cap = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.CityCode)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Zip) : profileAnagrafica.CityCode;
                province = IsDoubleDashValue(IsNullOrWhiteSpaceValue(profileAnagrafica.ProvinceCode)) ? IsNullOrWhiteSpaceValue(currentSubAccount.Province) : profileAnagrafica.ProvinceCode;
            }
            else
            {
                companyName = IsNullOrWhiteSpaceValue(currentSubAccount.Company_name);
                name = IsNullOrWhiteSpaceValue(currentSubAccount.Name);
                surname = IsNullOrWhiteSpaceValue(currentSubAccount.Surname);
                cell = IsNullOrWhiteSpaceValuePhone(currentSubAccount.Mobile);
                fiscalCode = IsNullOrWhiteSpaceValue(currentSubAccount.Fiscal_code);
                vat_number = IsNullOrWhiteSpaceValue(currentSubAccount.Vat_number);
                email = IsNullOrWhiteSpaceValue(currentSubAccount.Email);
                address = IsNullOrWhiteSpaceValue(currentSubAccount.Address);
                city = IsNullOrWhiteSpaceValue(currentSubAccount.City);
                cap = IsNullOrWhiteSpaceValue(currentSubAccount.Zip);
                province = IsNullOrWhiteSpaceValue(currentSubAccount.Province);
            }
            if ((string.IsNullOrWhiteSpace(name) || name.Equals("--")) && (!string.IsNullOrWhiteSpace(currentSubAccount.Vat_number) || vat_number.Equals("--")))
            {
                //company
                surname = "--";
            }
            else
            {
                //private
                companyName = "--";
            }

            currentSubAccount.Surname = surname.Length > Name_SurnameFieldlimit ? surname.Substring(0, Name_SurnameFieldlimit) : surname;
            currentSubAccount.Name = name.Length > Name_SurnameFieldlimit ? name.Substring(0, Name_SurnameFieldlimit) : name;
            currentSubAccount.Mobile = cell;
            currentSubAccount.Vat_number = vat_number;
            currentSubAccount.Email = email;
            currentSubAccount.Company_name = companyName.Length > Address_CompanyNameFieldlimit ? companyName.Substring(0, Address_CompanyNameFieldlimit) : companyName;
            currentSubAccount.Address = address.Length > Address_CompanyNameFieldlimit ? address.Substring(0, Address_CompanyNameFieldlimit) : address;
            currentSubAccount.Fiscal_code = fiscalCode.Length > City_Province_CFFieldlimit ? fiscalCode.Substring(0, City_Province_CFFieldlimit) : fiscalCode;
            currentSubAccount.City = city.Length > City_Province_CFFieldlimit ? city.Substring(0, City_Province_CFFieldlimit) : city;
            currentSubAccount.Province = province.Length > City_Province_CFFieldlimit ? province.Substring(0, City_Province_CFFieldlimit) : province;
            currentSubAccount.Zip = cap.Length > ZipCodeFieldlimit ? cap.Substring(0, ZipCodeFieldlimit) : cap;

            if (string.IsNullOrEmpty(mailDiregistrazioneDB) && string.IsNullOrEmpty(mailDiregistrazioneTrendoo))
            {
                // MailDiregistrazione non è presente ne sul db ne su trendoo
                // crea il valore qui
                string suffissoMailDiRegistrazione = ConfigurationManager.AppSettings["SuffissoMailDiRegistrazione"];
                mailDiregistrazioneTrendoo = profile.ProfileName + suffissoMailDiRegistrazione;

                // aggiorno trendoo e ...
                currentSubAccount.RegistrationEmail = mailDiregistrazioneTrendoo;
                _trendooRestService.EditSubaccount(currentSubAccount);

                // ... e aggiorno Db 
                technoServModelInterface.UpdateMailDiregistrazione(profile.IDSmsMobyt, mailDiregistrazioneTrendoo);
            }
            else if (!string.IsNullOrEmpty(mailDiregistrazioneDB) && string.IsNullOrEmpty(mailDiregistrazioneTrendoo))
            {
                // aggiorno trendoo
                currentSubAccount.RegistrationEmail = mailDiregistrazioneDB;
                _trendooRestService.EditSubaccount(currentSubAccount);
            }
            else if (string.IsNullOrEmpty(mailDiregistrazioneDB) && !string.IsNullOrEmpty(mailDiregistrazioneTrendoo))
            {
                // aggiorno DB
                technoServModelInterface.UpdateMailDiregistrazione(profile.IDSmsMobyt, mailDiregistrazioneTrendoo);
            }
            else if (!mailDiregistrazioneDB.Equals(mailDiregistrazioneTrendoo))
            {
                // aggiorno DB
                technoServModelInterface.UpdateMailDiregistrazione(profile.IDSmsMobyt, mailDiregistrazioneTrendoo);
            }
        }


        private void SaveToken(TECHNO_SERV_ReadModelInterface technoReadModelInterface, SmsTrendooProfile profile, Subaccount currentSubAccount)
        {
            string passwordMobyt = null;
            if (profile.IsPwdCerbero)
            {
                passwordMobyt = technoReadModelInterface.GetServicePasswordCerbero(profile.IDSmsMobyt);
            }
            else
            {
                passwordMobyt = profile.Password.GetClearTextValue();
            }

            string accessToken = null;
            if (!string.IsNullOrEmpty(currentSubAccount.RegistrationEmail))
            {
                accessToken = _trendooRestService.GetUserKeyAndAccessToken(currentSubAccount.RegistrationEmail, passwordMobyt)[1];
            }
            else
            {
                accessToken = _trendooRestService.GetUserKeyAndAccessToken(currentSubAccount.Login, passwordMobyt)[1];
            }

            bool esitoCerbero = technoReadModelInterface.UpdatePasswordOnCerbero(profile.IDSmsMobyt, accessToken);
            if (esitoCerbero)
            {
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                technoServModelInterface.UpdateIsTokenCerbero(profile.IDSmsMobyt);
            }
        }

        private DateTime? GetDateOfLastUseOfTrendooProfile(SmsTrendooProfile profile, Subaccount currentSubacoount)
        {
            //https://jira.aruba.it/browse/SWALSD-1122
            //if (!profile.FlagRivenditore)
            //{
            //    ISmsRestConnection trendooRestService = ServiceManager.GetTrendooRestClient(trendooRestHost, profile.ProfileName, profile.Password.GetClearTextValue());
            //    GetDateOfLastUse response = trendooRestService.GetDateOfLastUse(profile.LastUseDate ?? DateTime.MinValue);
            //    return response.DateLatestSms;
            //}
            //else
            //{
            //// resellers
            var ssoReadModelInterface = new SSO_ReadModelInterface(UserContext);

            if (profile.IDSubAccount.HasValue)
            {
                decimal trendooCurrentCreditEuroDec = 0;
                decimal creditSum = 0;
                var trendooCurrentCreditEuroStr = currentSubacoount.CreditsSum;

                if (Decimal.TryParse(trendooCurrentCreditEuroStr.Replace("&euro;", "").Replace("€", "").Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator), NumberStyles.Currency, CultureInfo.InvariantCulture, out creditSum))
                {
                    trendooCurrentCreditEuroDec = creditSum;
                }

                if (!profile.CreditoResiduo.HasValue || profile.CreditoResiduo.Value != trendooCurrentCreditEuroDec)
                {
                    var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                    technoServModelInterface.UpdateSmsCreditoResiduo(profile.IDSmsMobyt, trendooCurrentCreditEuroDec);
                    return DateTime.Now;
                }
                else
                {
                    return profile.LastUseDate;
                }
            }
            else
            {
                return profile.LastUseDate;
            }
            //}
        }

        /// <summary>
        /// return the value or double dash
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private string IsNullOrWhiteSpaceValue(string value) => string.IsNullOrWhiteSpace(value) ? "--" : value;

        private string IsNullOrWhiteSpaceValuePhone(string value) => string.IsNullOrWhiteSpace(value) ? "+393391234567" : value;
        private bool IsDoubleDashValue(string value) => value.Equals("--");
    }
}
