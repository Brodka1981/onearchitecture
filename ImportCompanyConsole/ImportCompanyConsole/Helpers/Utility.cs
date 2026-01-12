using Aruba.Business.ReadModel;
using ImportCompanyConsole.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;

namespace ImportCompanyConsole.Helpers
{
    public static class Utility
    {
        #region City, Province and International Prefix

        /// <summary>
        /// Get City Code from city name
        /// </summary>
        /// <returns>City Code</returns>
        public static string GetCityCode(Country country, string city)
        {
            return country.Cities.Where(x => x.NameEnglish.ToUpper() == city.ToUpper()).Select(x => x.Code).FirstOrDefault();
        }

        /// <summary>
        /// Get International prefix from country name
        /// </summary>
        /// <returns>International prefix</returns>
        public static string GetInternationalPrefix(Country[] countries, string country)
        {
            return countries.Where(x => x.IsoCode.ToUpper() == country.Substring(0, 2).ToUpper()).Select(x => x.PhonePrefix).FirstOrDefault();
        }

        /// <summary>
        /// Get Province Code from City Code
        /// </summary>
        /// <returns>Province Code</returns>
        public static string GetProvinceCode(Country country, string cityCode)
        {
            var provinceID = country.Cities.Where(x => x.Code.ToUpper() == cityCode.ToUpper()).Select(x => x.ProvinceID).FirstOrDefault();

            return country.Provinces.Where(x => x.ProvinceID == provinceID).Select(x => x.Code).FirstOrDefault();

        }
        #endregion

        #region Get Info from Fiscal Code

        /// <summary>
        /// Get Date of Birth from Fiscal Code
        /// </summary>
        /// <returns>Date of Birth</returns>
        public static DateTime GetBirthDateFromFiscalCode(string fiscalCode)
        {
            var result = DateTime.MinValue;

            try
            {
                if (!String.IsNullOrEmpty(fiscalCode))
                {
                    var monthDict = new Dictionary<string, string>();
                    monthDict.Add("A", "01");
                    monthDict.Add("B", "02");
                    monthDict.Add("C", "03");
                    monthDict.Add("D", "04");
                    monthDict.Add("E", "05");
                    monthDict.Add("H", "06");
                    monthDict.Add("L", "07");
                    monthDict.Add("M", "08");
                    monthDict.Add("P", "09");
                    monthDict.Add("R", "10");
                    monthDict.Add("S", "11");
                    monthDict.Add("T", "12");

                    fiscalCode = fiscalCode.ToUpper();

                    // Get Date
                    var date = fiscalCode.Substring(6, 5);

                    int y = int.Parse(date.Substring(0, 2));
                    var year = ((y < 9) ? "20" : "19") + y.ToString("00");
                    var month = monthDict[date.Substring(2, 1)];
                    var day = int.Parse(date.Substring(3, 2));

                    if (day > 31)
                    {
                        day -= 40;
                    }

                    result = new DateTime(int.Parse(year), int.Parse(month), day);
                }
            }
            catch
            {
                result = DateTime.MinValue;
            }

            return result;
        }

        /// <summary>
        /// Get Birth Country from Fiscal Code
        /// </summary>
        /// <returns>Birth Country</returns>
        public static string GetBirthCountryFromFiscalCode(Country[] countries, string fiscalCode)
        {
            var result = String.Empty;

            try
            {
                if (!String.IsNullOrEmpty(fiscalCode))
                {
                    fiscalCode = fiscalCode.ToUpper();

                    var cityCode = fiscalCode.Substring(11, 4);

                    var isoCode = countries.Where(x => x.ITFCCode == cityCode).Select(x => x.IsoCode).FirstOrDefault();

                    if (isoCode == null)
                    {
                        result = "IT";
                    }
                    else
                    {
                        result = isoCode;
                    }
                }
            }
            catch
            {
                result = String.Empty;
            }
            
            return result;
        }

        /// <summary>
        /// Get Gender from Fiscal Code
        /// </summary>
        /// <returns>Gender</returns>
        public static char GetGenderFromFiscalCode(string fiscalCode)
        {
            var result = new char();

            try
            {
                if (!String.IsNullOrEmpty(fiscalCode))
                {
                    fiscalCode = fiscalCode.ToUpper();

                    var birthDay = int.Parse(fiscalCode.Substring(9, 2));

                    if ((birthDay > 0) && (birthDay <= 31))
                    {
                        result = 'M';
                    }
                    else if ((birthDay > 40) && (birthDay <= 71))
                    {
                        result = 'F';
                    }
                    else
                    {
                        result = 'M';
                    }
                }
            }
            catch
            {
                result = 'M';
            }
            
            return result;
        }

        #endregion

        #region Utility for Excel File

        public static bool IsNotNull(Excel.Range Val, bool IsMandatory)
        {
            if (IsMandatory) if (Val.Value2 == null) new ArgumentNullException("valore nullo");
                else if (Val.Value2 == null) return false;
            return true;
        }

        public static bool IsNotNull(Excel.Range Val)
        {
            return (Val.Value2 != null) ? true : false;
        }

        public static bool IsNotNull(string Val)
        {
            return (Val != null && (Val.Trim().Length > 0)) ? true : false;
        }

        #endregion

        #region Read Data Management

        /// <summary>
        /// Map CustomerType read from excel to enum CustomerType 
        /// </summary>
        /// <returns>CustomerType</returns>
        public static int CustType(string customerType)
        {
            customerType = customerType.Replace(" ", "");
            if (customerType == "Privato") return (int)Enums.CostumerType.Individual;
            if (customerType == "Azienda") return (int)Enums.CostumerType.Company_Business;
            return 0;
        }

        #endregion
    }
}
