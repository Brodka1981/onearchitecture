using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;
using ImportCompanyConsole.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.Helpers
{
    public static class ApiHelper
    {
        /// <summary>
        /// API Authentication
        /// </summary>        
        /// <returns>Token to use for all others API calls</returns>
        public static ApiRequest<T> Authenticate<T>(string login, string password, int companyID, string clientIP, string appName, string sessionID, int requiredRole, int? brandID)
        {
            var token = string.Empty;

            var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID, requiredRole, brandID);
            if (apiResponseAuth.Success)
            {
                token = apiResponseAuth.Body.SsoToken;
            }
            else
            {
                throw new Exception(string.Format("API Error for Authenticate()\n{0}", apiResponseAuth.ResultMessage));
            }

            var apiRequest = new ApiRequest<T>();
            apiRequest.ContextUsername = login;
            apiRequest.AuthToken = token;
            apiRequest.IsAsync = false;
            apiRequest.AppName = appName;
            apiRequest.SessionID = sessionID;
            apiRequest.ClientIP = clientIP;
            apiRequest.Version = Configurations.Version;
            apiRequest.CompanyID = Configurations.CompanyID;

            return apiRequest;
        }

        /// <summary>
        /// Get all countries. For Italy get also all cities and provinces
        /// </summary>
        /// <returns>Countries List (for Italy also cities and provinces list)</returns>
        public static ApiResponse<Country[]> GetCountries<T>(ApiRequest<ImportedCustomer> apiRequest)
        {
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<Country[]>(apiRequest, "Geography", "GetCountries", "isoCodes=", "includeChildren=True");

            if (!apiResponse.Success)
            {
                throw new Exception(string.Format("API Error for GetCountries()\n{0}", apiResponse.ResultMessage));
            }

            return apiResponse;
        }

        /// <summary>
        /// Import Customer
        /// </summary>
        /// <returns>Operation status</returns>
        public static ApiResponse<CustomerInfo> ImportCustomer<T>(ApiRequest<ImportedCustomer> apiRequest, Country[] countries, ImpCliente user)
        {
            apiRequest.Body = GetImportedCustomer(apiRequest, countries, user);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.ImportedCustomer, CustomerInfo>(apiRequest, "customer", "PostImportedCustomer", "validateOnly=false");

            if (!result.Success)
            {
                if (result.ValidationResultSummary != null)
                {
                    var sb = new StringBuilder();

                    foreach (var item in result.ValidationResultSummary.Details)
                    {                                                
                        sb.Append(String.Format("Property: {0}, ErrorCode: {1}", item.PropertyName, item.ErrorCodeID)).AppendLine();
                    }

                    throw new Exception(String.Format("API Error for ImportCustomer()\n{0}\n{1}", result.ResultMessage, sb.ToString()));
                }

                throw new Exception(string.Format("API Error for ImportCustomer()\n{0}", result.ResultMessage));
            }

            return result;
        }

        /// <summary>
        /// Map user (read from Excel) to ImportedCustomer (API object)
        /// </summary>
        /// <returns></returns>
        private static ImportedCustomer GetImportedCustomer(ApiRequest<ImportedCustomer> apiRequest, Country[] countries, ImpCliente user)
        {
            var result = new ImportedCustomer();

            result.AutomaticRenew = user.EvasioneAutomatica;
            result.BrandID = Configurations.BrandID;

            //ContactData
            result.ContactData = new CustomerContactData();
            result.ContactData.BirthCity = null;
            result.ContactData.BirthCityCode = Utility.GetBirthCountryFromFiscalCode(countries, user.CF) == "IT" ? user.CF.Substring(11, 4) : null;
            result.ContactData.BirthCountryCode = Utility.GetBirthCountryFromFiscalCode(countries, user.CF);
            result.ContactData.BirthDate = Utility.GetBirthDateFromFiscalCode(user.CF);
            result.ContactData.BirthProvince = null;
            result.ContactData.BirthProvinceCode = Utility.GetBirthCountryFromFiscalCode(countries, user.CF) == "IT" ? Utility.GetProvinceCode(countries.Where(x => x.IsoCode == "IT").FirstOrDefault(), user.CF.Substring(11, 4)) : null;
            result.ContactData.BusinessName = user.Tipo == (int)Enums.CostumerType.Individual ? null : user.ragSociale;
            result.ContactData.CertifiedEmail = null;
            result.ContactData.City = user.Nazione.Substring(0, 2) == "IT" ? null : user.Citta;
            result.ContactData.CityCode = user.Nazione.Substring(0, 2) == "IT" ? Utility.GetCityCode(countries.Where(x => x.IsoCode == "IT").FirstOrDefault(), user.Citta) : null;
            result.ContactData.CountryCode = user.Nazione.Substring(0, 2);
            result.ContactData.DataExtension = new CustomerContactDataExtension() { };
            result.ContactData.DocumentTypeID = 0;
            result.ContactData.Email = user.EmailAdmin;
            result.ContactData.Facebook = null;
            result.ContactData.FaxNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = Utility.GetInternationalPrefix(countries, user.Nazione), Number = String.IsNullOrEmpty(user.Fax) ? null : user.Fax.Replace(" ", "") };
            result.ContactData.FirstName = user.Nome;
            result.ContactData.FiscalCode = user.CF;
            result.ContactData.Gender = Utility.GetGenderFromFiscalCode(user.CF);
            result.ContactData.IdentificationDocumentCertificationAuthority = null;
            result.ContactData.IdentificationDocumentNumber = null;
            result.ContactData.IdentificationDocumentValidFromDate = null;
            result.ContactData.IdentificationDocumentValidToDate = null;
            result.ContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.Main;
            result.ContactData.LastName = user.Cognome;
            result.ContactData.MobilePhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = Utility.GetInternationalPrefix(countries, user.Nazione), Number = String.IsNullOrEmpty(user.Cellulare) ? null : user.Cellulare.Replace(" ", "") };
            result.ContactData.Notes = null; // new List<CustomerNote> { new CustomerNote(){ Text = user.Note } };
            result.ContactData.PhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = Utility.GetInternationalPrefix(countries, user.Nazione), Number = String.IsNullOrEmpty(user.Telefono) ? null : user.Telefono.Replace(" ", "") };
            result.ContactData.Province = user.Nazione.Substring(0, 2) == "IT" ? null : user.Provincia;
            result.ContactData.ProvinceCode = user.Nazione.Substring(0, 2) == "IT" ? user.Provincia : null;
            result.ContactData.SecondaryEmail = user.EmailTech;
            result.ContactData.Skype = null;
            result.ContactData.StreetAddress = user.Indirizzo;
            result.ContactData.StreetNumber = null;
            result.ContactData.Twitter = null;
            result.ContactData.VatNumber1 = user.Piva;
            result.ContactData.VatNumber2 = null;
            result.ContactData.ZipCode = user.Cap;

            result.CustomerTypeID = (int)user.Tipo; //azienda --> 3 , privato --> 1
            result.ExternalUsername = user.CodCli;
            result.FullFillmentAutomaticRenew = user.EvasioneAutomaticaRinnovo;
            
            //LegalRepresentative    
            result.LegaleRepresentative = null;
            //if (result.CustomerTypeID == (int)Enums.CostumerType.Company_Business)
            //{
            //    result.LegaleRepresentative = new CustomerContactData();
            //    result.LegaleRepresentative.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.LegalRappresentative;
            //}

            //result.PaymentTypeId = user.CodPagamento;

            return result;
        }
    }
}
