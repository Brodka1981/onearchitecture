using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Utils
{
    public static class ValidationHelper
    {
        public static bool IsValidCerberoPassword(string password)
        {
            return IsValidPassword(password, minLength: 10, maxLength: 50, upperCaseRequired: true, lowerCaseRequired: true, decimalDigitRequired: true, specialCharsRequired: true);
        }

        public static bool IsValidPassword(string password, int minLength = 10, int maxLength = 50, bool upperCaseRequired = true, bool lowerCaseRequired = true, bool decimalDigitRequired = true, bool specialCharsRequired = true)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            var meetsLengthRequirements = password.Length >= minLength && password.Length <= maxLength;
            var hasUpperCaseLetter = false;
            var hasLowerCaseLetter = false;
            var hasDecimalDigit = false;
            var hasSpecialChars = false;

            if (meetsLengthRequirements)
            {
                password.ToList().ForEach(c =>
                {
                    if (char.IsUpper(c)) hasUpperCaseLetter = true;
                    else if (char.IsLower(c)) hasLowerCaseLetter = true;
                    else if (char.IsDigit(c)) hasDecimalDigit = true;
                });
                if (specialCharsRequired)
                {
                    hasSpecialChars = HasSpecialChar(password);
                }

            }

            return meetsLengthRequirements
                && (upperCaseRequired ? hasUpperCaseLetter : true)
                && (lowerCaseRequired ? hasLowerCaseLetter : true)
                && (decimalDigitRequired ? hasDecimalDigit : true)
                && (specialCharsRequired ? hasSpecialChars : true);

        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var ValidPhoneNumberRegex = @"^\+\d{1,5}\s\d{5,20}$";

            return Regex.IsMatch(phoneNumber, ValidPhoneNumberRegex, RegexOptions.IgnoreCase);
        }

        public static bool IsValidEmailAddress(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // RFC 5322 Standard
            var ValidEmailAddressRegex = @"^[\w!#$%&'*+/=?^_`{|}~-]+(?:\.[\w!#$%&'*+/=?^_`{|}~-]+)*@(?:[\w](?:[\w-]*[\w])?\.)+[\w](?:[\w-]*[\w])+$";

            return Regex.IsMatch(email, ValidEmailAddressRegex, RegexOptions.IgnoreCase);
        }

        public static bool IsValidGuid(Guid? dossierGuid = null, string strGuid = null)
        {
            if (dossierGuid.ToString() == "00000000-0000-0000-0000-000000000000")
                return false;
            Guid a;
            return dossierGuid== null 
                    ? Guid.TryParse(strGuid, out a)
                    : Guid.TryParse(dossierGuid.ToString(), out a);

        }
        public static bool IsValid_UTC_DateTime(string datetime, string format = "yyyy-MM-ddTHH:mm:ssZ")
        {
            DateTime parsedDateTime = DateTime.Parse(datetime).ToUniversalTime();
            string formattedDateString = parsedDateTime.ToString(format);
            DateTime _;
            return  DateTime.TryParseExact(formattedDateString, format, null, System.Globalization.DateTimeStyles.None, out _);
        }

        public static bool IsValidIPv4Address(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            var ValidIpV4AddressRegex = @"^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$";

            return Regex.IsMatch(ipAddress, ValidIpV4AddressRegex, RegexOptions.IgnoreCase);
        }

        public static bool IsValidIPv6Address(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            var ValidIpV6AddressRegex = @"(?:^|(?<=\s))(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))(?=\s|$)";

            return Regex.IsMatch(ipAddress, ValidIpV6AddressRegex, RegexOptions.IgnoreCase);
        }

        public static bool IsValidIPAddress(string ipAddress)
        {
            System.Net.IPAddress ip;
            return (IsValidIPv4Address(ipAddress) || IsValidIPv6Address(ipAddress)) && System.Net.IPAddress.TryParse(ipAddress, out ip);
        }

        public static bool IsValidDomainName(string hostName)
        {
            if (string.IsNullOrWhiteSpace(hostName))
                return false;

            var ValidHostnameRegex = @"^([-\w-[_]]+(\.[-\w-[_]]+)+(\p{L}{1,}\d*))$";

            return Regex.IsMatch(hostName, ValidHostnameRegex, RegexOptions.IgnoreCase);
        }

        public static bool IsValidFormalIban(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
            {
                return false;
            }

            iban = iban.Replace(" ", "");
            var ibanCountry = iban.Substring(0, 2).ToUpper();

            switch (ibanCountry)
            {
                //IT-Italia
                case "IT":
                    ////SM-San Marino
                    //case "SM":
                    return iban.Length == 27;

                ////CY-Cipro
                //case "CY":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{2}}[a-zA-Z]\\d{{23}}$").Success;

                ////NL-Paesi Bassi
                //case "NL":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{2}}[A-Z]{{4}}\\d{{10}}$").Success;

                ////LV-Lettonia
                //case "LV":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{2}}[A-Z]{{4}}\\d{{13}}$").Success;

                ////BG-Bulgaria
                //case "BG":
                ////GB-Regno Unito
                //case "GB":
                ////IE-Irlanda
                //case "IE":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{2}}[A-Z]{{4}}\\d{{14}}$").Success;

                ////RO-Romania
                //case "RO":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{2}}[A-Z]{{4}}\\d{{16}}$").Success;

                ////MT-Malta
                //case "MT":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{2}}[A-Z]{{4}}\\d{{23}}$").Success;

                ////NO-Norvegia
                //case "NO":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{13}}$").Success;

                ////DK-Danimarca
                //case "DK":
                ////FI-Finlandia
                //case "FI":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{16}}$").Success;

                ////AT-Austria
                //case "AT":
                ////EE-Estonia
                //case "EE":
                ////KZ-Kazakistan
                //case "KZ":
                ////LU-Lussemburgo
                //case "LU":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{18}}$").Success;

                ////BA-Bosnia Erzegovina
                //case "BA":
                ////HR-Croazia
                //case "HR":
                ////LI-Liechtenstein
                //case "LI":
                ////CH-Svizzero
                //case "CH":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{19}}$").Success;

                ////GE-Georgia
                //case "GE":
                ////DE-Germania
                //case "DE":
                ////LT-Lituania
                //case "LT":
                ////ME-Montenegro
                //case "ME":
                ////RS-Serbia
                //case "RS":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{20}}$").Success;

                ////IL-Israele
                //case "IL":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{21}}$").Success;

                ////CZ-Repubblica ceca
                //case "CZ":
                ////ES-Spagna
                //case "ES":
                ////MD-Moldavia
                //case "MD":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{22}}$").Success;

                ////PT-Portogallo
                //case "PT":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{23}}$").Success;

                ////BE-Belgio
                //case "BE":
                ////IS-Islanda
                //case "IS":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{24}}$").Success;

                ////FR-Francia
                //case "FR":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{25}}$").Success;

                ////AL-Albania
                //case "AL":
                ////PL-Polonia
                //case "PL":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{26}}$").Success;

                ////AZ-Azerbaigian
                //case "AZ":
                ////HU-Ungheria
                //case "HU":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{27}}$").Success;

                ////GR-Grecia
                //case "GR":
                //    return Regex.Match(iban, $"^{countryCode.ToUpper()}\\d{{28}}$").Success;

                default:
                    return true;
            }
        }

        private static bool HasSpecialChar(string input)
        {

            string specialChar = @"!#$@()+.-:?[]_|*";
            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }
    }
}
