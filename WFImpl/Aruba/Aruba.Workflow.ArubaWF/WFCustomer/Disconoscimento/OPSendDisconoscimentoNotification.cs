using System.Diagnostics.Eventing.Reader;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Aruba.Business.ReadModel;
using System.Net.Http;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Collections.Generic;
using Aruba.Interfaces.Model;
using System.Web;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPSendDisconoscimentoNotification : OperationBase<SendDisconoscimentoNotificationRequest, SendDisconoscimentoNotificationResponse, NullWorkflowOperationValidator<SendDisconoscimentoNotificationRequest>>
    {
        public OPSendDisconoscimentoNotification(SendDisconoscimentoNotificationRequest parameter) : base(parameter) { }
        public override bool CanRetry { get{ return true; }}
        public override bool CanReverse{ get { return true; }}

        public override void Run(){

            Result = new SendDisconoscimentoNotificationResponse()
            {
                NotificationSent = false
            };

            var maxDaysToSendNotification = ConfigurationManager.AppSettings.Get("DisconoscimentoMaxDaysToSendNotification").ToInt();
            
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technoCustModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
                            
            var modifiedCustomerData = technoCustReadModelInterface.GetCustomerModifiedDataByGuid(Parameter.GuidChange);

            if (modifiedCustomerData.DataChange != null)
            {
                if (modifiedCustomerData.DataChange?.AddDays(maxDaysToSendNotification) < DateTime.Now)
                {
                    Result.RequestExpired = true;
                }
                else if(modifiedCustomerData.NotificationJustSent == true && Parameter.ForceSendIfJustSent == false)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_DISCONOSCIMENTO_NOTIFICATION_JUST_SENT);
                }
                else
                {
                    bool sendNotification = false;
                    string modifiedDataNewEmail = string.Empty;
                    string modifiedDataOldEmail = string.Empty;
                    string modifiedDataNewCell = string.Empty;
                    string modifiedDataOldCell = string.Empty;

                    if (modifiedCustomerData.OldEmail.ToUpper() != modifiedCustomerData.NewEmail.ToUpper())
                    {
                        modifiedDataNewEmail = GetTextOrDefault(ObscureEmail(modifiedCustomerData.NewEmail));
                        modifiedDataOldEmail = GetTextOrDefault(modifiedCustomerData.OldEmail);
                        sendNotification = true;
                    }

                    if (modifiedCustomerData.OldCell.ToUpper() != modifiedCustomerData.NewCell.ToUpper())
                    {
                        modifiedDataNewCell = GetTextOrDefault(ObscureCell(modifiedCustomerData.NewCell));
                        modifiedDataOldCell = GetTextOrDefault(modifiedCustomerData.OldCell);
                        sendNotification = true;
                    }

                    if (sendNotification)
                    {
                        var link = GetLink(Parameter.GuidChange, modifiedCustomerData.CommLanguage);
                        var geoLocation = GetGeolocation(modifiedCustomerData.IpChange);
                        var urlServiceMod = modifiedCustomerData.PublicUrl;

                        var recipients = new List<NTF.Recipient>()
                        {
                            new NTF.Recipient(modifiedCustomerData.OldEmail ,NTF.AddressTypes.Mail)
                        };

                        var device = UserAgentHelper.GetDeviceName(modifiedCustomerData.DeviceChange);

                        var parameters = new List<NTF.Parameter>() {
                            new NTF.Parameter("DEVICE",device),
                            new NTF.Parameter("GEOLOCATION",geoLocation),
                            new NTF.Parameter("IPADDRESS",modifiedCustomerData.IpChange),
                            new NTF.Parameter("LINK",link),
                            new NTF.Parameter("NEWEMAIL",modifiedDataNewEmail),
                            new NTF.Parameter("OLDEMAIL",modifiedDataOldEmail),
                            new NTF.Parameter("NEWCELL",modifiedDataNewCell),
                            new NTF.Parameter("OLDCELL",modifiedDataOldCell),
                            new NTF.Parameter("UPDATEDATE",modifiedCustomerData.DataChange),
                            new NTF.Parameter("UPDATETIME",modifiedCustomerData.DataChange?.ToString("HH:mm")),
                            new NTF.Parameter("URLMOD",urlServiceMod),
                            new NTF.Parameter("USERNAME",modifiedCustomerData.LoginChange),
                        };

                        NTF.NotificationsCaller.SendNotification(                            
                            serviceType: NTF.ServiceTypes.ACCOUNT,
                            notificationType: NTF.NotificationTypes.CustomerDisconoscimento,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: modifiedCustomerData.CommLanguage,
                            additionalInfo: new NTF.AdditionalInfo()
                            {
                                CompanyID = UserContext.CompanyID,
                                CustomerID = modifiedCustomerData.CustomerId
                            }
                        );

                        Result.NotificationSent = true;

                        technoCustModelInterface.SetDisconoscimentoNotificationSent(modifiedCustomerData.OldCustomerLogId, true);

                    }
                }                
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_DISCONOSCIMENTO_DATA_NOT_FOUND);
            }
            

        }

        private string GetTextOrDefault(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "n/a";
            }
            else
            {
                return text;
            }
        }

        private string ObscureEmail(string email)
        {
            if(string.IsNullOrWhiteSpace(email)) { return null; }

            StringBuilder result = new StringBuilder();            
            bool obscureChar = false;
            bool afterAt = false;            
            bool firstChar = true;
            int countAfterAt = 0;
            var firstPartEmail = email.Substring(0, email.LastIndexOf("."));
            var lastPartEmail = email.Substring(email.LastIndexOf("."));

            foreach (var charEmail in firstPartEmail)
            {
                if (firstChar)
                {
                    obscureChar = false;
                    firstChar = false;
                }
                else if(charEmail == '@')
                {
                    obscureChar = false;
                    afterAt = true;
                }
                else if (afterAt)
                {
                    countAfterAt++;
                    if((countAfterAt % 2) == 0)
                    {
                        obscureChar = true;
                    }
                    else
                    {
                        obscureChar = false;
                    }
                }                                
                else
                {
                    obscureChar = true;
                }

                //Write
                if (obscureChar)
                {
                    result.Append("*");
                }
                else
                {
                    result.Append(charEmail);
                }
            }
            result.Append(lastPartEmail);

            return result.ToString();
        }

        private string ObscureCell(string cell)
        {
            if (string.IsNullOrWhiteSpace(cell)) { return null; }

            StringBuilder result = new StringBuilder();

            if (cell.StartsWith("+")){
                result.Append(cell.Substring(0, 3));
                result.Append(string.Concat(Enumerable.Repeat("*", (cell.Count() - 6))));
                result.Append(cell.Substring(cell.Count()-3));
            }

            return result.ToString();
        }

        private string GetLink(Guid guidChange, string commLanguage)
        {            
            var baseUrl = ConfigurationManager.AppSettings.Get("GestioneAccessiBaseUrl");

            string commLanguageToUse = string.Empty;

            if (!string.IsNullOrWhiteSpace(commLanguage))
            {
                commLanguageToUse = commLanguage.ToLower();
            }
            
            if (commLanguageToUse != "it" && commLanguageToUse != "en" && commLanguageToUse != "es" && commLanguageToUse != "fr")
            {
                commLanguageToUse = "it";
            }            

            var guidChangeString = guidChange.ToString();
            var guidChangeStringCrypted = guidChangeString.Encrypt();
            var guidChangeStringCryptedEncoded = HttpUtility.UrlEncode(guidChangeStringCrypted);
            return string.Format("{0}/{1}/disconoscimento?token={2}", baseUrl, commLanguageToUse, guidChangeStringCryptedEncoded);
        }

        private string GetGeolocation(string ipAddress)
        {
            try
            {
                var result = GeoLocalizationHelper.GetGeolocationFromIP(ipAddress);
                if (result != null && result.City != null)
                {
                    return string.Format("{0} {1}", result.City, result.Country);
                }
            }
            catch { }
            
            return null;
        }

        public override void Reverse()
        {
        }

        
    }
}