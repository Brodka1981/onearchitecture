using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aruba.ServiceReferences.ExentricaSignUpService;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    internal static class ExentricaExtensions
    {

        private static readonly Regex apostropheReplacementRegex = new Regex("([aeiouAEIOU])'", RegexOptions.Compiled);
        private static readonly IDictionary<string, string> accentedVowelsMap = new Dictionary<string, string>
        {
            { "a", "à" },
            { "e", "è" },
            { "i", "ì" },
            { "o", "ò" },
            { "u", "ù" },
        };

        public static tipoDevisuEnum ToExentricaDeVisuType(this AidpDeVisuType deVisuType)
        {
            switch(deVisuType)
            {
                case AidpDeVisuType.Online:
                    return tipoDevisuEnum.ON_LINE;

                case AidpDeVisuType.InPerson:
                    return tipoDevisuEnum.DI_PERSONA;

                case AidpDeVisuType.Signature:
                case AidpDeVisuType.RemoteSignature:
                    return tipoDevisuEnum.CON_FIRMA_DIGITALE;

                case AidpDeVisuType.TsCns:
                case AidpDeVisuType.Cie:
                    return tipoDevisuEnum.CON_TS_CNS;

                default:
                    return tipoDevisuEnum.UNDEFINED;
            }
        }

        public static string ToExentricaDeVisuTypeActivationLinkParameter(this AidpDeVisuType deVisuType)
        {
            switch (deVisuType)
            {
                case AidpDeVisuType.TsCns:
                    return "CNS";
                case AidpDeVisuType.Cie:
                    return "CIE";
                case AidpDeVisuType.Signature:
                    return "FDG";
                case AidpDeVisuType.RemoteSignature:
                    return "FRE";
                case AidpDeVisuType.Online:
                    return "WEB";
                case AidpDeVisuType.InPerson:
                    return "PER";
                default:
                    return "NON";
            }
        }

        public static tipoIdentitaEnum ToExentricaIdentityType(this AidpCustomerType type)
        {
            switch(type)
            {                
                case AidpCustomerType.LegalEntity:
                    return tipoIdentitaEnum.PERSONA_GIURIDICA;

                case AidpCustomerType.Individual:
                    return tipoIdentitaEnum.PERSONA_FISICA;

                default:
                    return tipoIdentitaEnum.NULL;
            }
        }

        public static tipoCredenzialeEnum ToExentricaCredentialType(this AidpDeviceType credType)
        {
            switch(credType)
            {
                case AidpDeviceType.OtpNewMobile:
                    return tipoCredenzialeEnum.OTP_MOBILE_NEW;

                case AidpDeviceType.OtpDisplay:
                    return tipoCredenzialeEnum.OTP_DISPLAY;

                case AidpDeviceType.OtpUsb:
                    return tipoCredenzialeEnum.OTP_DISPLAY;

                case AidpDeviceType.OtpDisplayCard:
                    return tipoCredenzialeEnum.OTP_DISPLAY;
                               
                default:
                    return tipoCredenzialeEnum.UNDEFINED;
            }
        }

        public static tipoTokenEnum ToExentricaTokenType(this AidpDeviceType credType)
        {
            switch (credType)
            {
                case AidpDeviceType.OtpDisplay:
                    return tipoTokenEnum.C200;

                case AidpDeviceType.OtpUsb:
                    return tipoTokenEnum.YUBICO8;

                case AidpDeviceType.OtpDisplayCard:
                    return tipoTokenEnum.C400;

                default:
                    return tipoTokenEnum.UNDEFINED;
            }
        }

        public static string TurnVowelAndApostropheToAccentedVowel(string municipality)
        {
            Func<string, bool> isUpperCase = input =>
            {
                for (int i = 0; i < input.Length; i++)
                {
                    if (char.IsLetter(input[i]) && !char.IsUpper(input[i]))
                        return false;
                }
                return true;
            };

            if(string.IsNullOrEmpty(municipality)) return "";
            municipality = municipality.Trim();
            var fixedMunicipality = apostropheReplacementRegex.Replace(municipality,
                delegate (Match match)
                {
                    var foundToReplace = (match.Value ?? "").Replace("'", "");
                    var isUpper = isUpperCase(municipality);

                    var key = foundToReplace.ToLowerInvariant();
                    string vowel;
                    if(!accentedVowelsMap.TryGetValue(key, out vowel))
                    {
                        return vowel;
                    }

                    return isUpper ? vowel.ToUpper() : vowel;
                });
          
            return fixedMunicipality;
        }


        public static string ToSpidResultString(this spidResult result)
        {
            if (result != null)
                return string.Format("Status: {0}; Code: {1}; Msg: {2}", result.status, result.code, result.message);
            return null;
        }

        public static string ToSpidResultString(this ServiceReferences.ExentricaAdminService.spidResult result)
        {
            if (result != null)
                return string.Format("Status: {0}; Code: {1}; Msg: {2}", result.status, result.code, result.message);
            return null;
        }
    }
}
