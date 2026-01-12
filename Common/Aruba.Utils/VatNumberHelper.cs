using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class VatNumberHelper
    {
        public static string GetVatNumberWithoutPrefix(string countryCode, string vatNumber)
        {
            if(string.IsNullOrWhiteSpace(countryCode) || string.IsNullOrWhiteSpace(vatNumber))
            {
                return string.Empty;
            }

            countryCode = countryCode.Trim().ToUpper();
            vatNumber = vatNumber.Trim().ToUpper();

            //Apply Greek fix
            countryCode = ApplyCountryCodeGreekFix(countryCode);
            vatNumber = ApplyVatNumberGreekFix(vatNumber);              

            string vatNumberResult = string.Empty;
            if (vatNumber.ToUpper().StartsWith(countryCode.ToUpper()))
            {
                vatNumberResult = vatNumber.Remove(0, countryCode.Length);
            }
            else
            {
                vatNumberResult = vatNumber;
            }

            return vatNumberResult;
        }
                                                            
        public static string GetVatNumberWithPrefix(string countryCode, string vatNumber)
        {
            if (string.IsNullOrWhiteSpace(countryCode) || string.IsNullOrWhiteSpace(vatNumber))
            {
                return string.Empty;
            }

            countryCode = countryCode.Trim().ToUpper();
            vatNumber = vatNumber.Trim().ToUpper();

            //Apply Greek fix
            countryCode = ApplyCountryCodeGreekFix(countryCode);
            vatNumber = ApplyVatNumberGreekFix(vatNumber);                        

            string vatNumberResult = string.Empty;
            if (vatNumber.StartsWith(countryCode.ToUpper()))
            {
                vatNumberResult = vatNumber;                
            }
            else
            {
                vatNumberResult = countryCode + vatNumber;
            }

            return vatNumberResult;
        }

        public static string GetArubaNormalizedVatNumber(string countryCode, string vatNumber)
        {
            if (string.IsNullOrWhiteSpace(countryCode) || string.IsNullOrWhiteSpace(vatNumber))
            {
                return string.Empty;
            }

            if (countryCode == "IT")
            {
                return GetVatNumberWithoutPrefix(countryCode, vatNumber);
            }else
            {
                return GetVatNumberWithPrefix(countryCode, vatNumber);
            }
        }

        private static string ApplyCountryCodeGreekFix(string countryCode)
        {
            if (countryCode == "GR")
            {
                return "EL";
            }else
            {
                return countryCode;
            }
        }

        private static string ApplyVatNumberGreekFix(string vatNumber)
        {
            if (vatNumber.StartsWith("GR"))
            {
                return "EL" + vatNumber.Remove(0, 2);
            }
            else
            {
                return vatNumber;
            }
        }

    }
}
