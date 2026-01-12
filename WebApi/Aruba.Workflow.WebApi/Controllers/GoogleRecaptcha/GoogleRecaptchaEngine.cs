using Aruba.Business.DTO.Enums;
using System;
using System.Configuration;

namespace Aruba.Workflow.WebApi.Controllers.GoogleRecaptcha
{
    public class GoogleRecaptchaEngine
    {
        public string getGoogleKeyByHostAndVersion(bool isSecret, string id, GoogleRecaptchaVersionEnum version)
        {
            if (String.IsNullOrWhiteSpace(id))
                throw new Exception($"Il nameId è obbligatorio");
            
            string GoogleKey = "";

            string RecaptchaV3SecretKeysString = ConfigurationManager.AppSettings[isSecret == true ? "GoogleRecaptchaV3SecretKeys" : "GoogleRecaptchaV3SiteKeys"].Replace(" ", "");
            string RecaptchaV2SecretKeysString = ConfigurationManager.AppSettings[isSecret == true ? "GoogleRecaptchaV2SecretKeys" : "GoogleRecaptchaV2SiteKeys"].Replace(" ", "");

            switch (version)
            {
                case GoogleRecaptchaVersionEnum.V2:
                    {
                        var RecaptchaV2SecretKey = RecaptchaV2SecretKeysString.Split(';');
                        foreach (var item in RecaptchaV2SecretKey)
                        {
                            var V2SecretKey = item.Split(',');
                            if (V2SecretKey[0].Equals(id))
                            {
                                GoogleKey = V2SecretKey[1];
                                break;
                            }
                        }
                        break;
                    }
                case GoogleRecaptchaVersionEnum.V3:
                    {
                        var RecaptchaV3SecretKey = RecaptchaV3SecretKeysString.Split(';');
                        foreach (var item in RecaptchaV3SecretKey)
                        {
                            var V3SecretKey = item.Split(',');
                            if (V3SecretKey[0].Equals(id))
                            {
                                GoogleKey = V3SecretKey[1];
                                break;
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
            if (String.IsNullOrWhiteSpace(GoogleKey))
            {
                throw new Exception("Chiave segreta non presente");
            }

            return GoogleKey;
        }
    }
}