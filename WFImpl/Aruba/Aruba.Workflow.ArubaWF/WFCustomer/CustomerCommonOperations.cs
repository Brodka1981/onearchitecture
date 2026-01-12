using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.ServiceReferences.AnagraficaService;


namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public static class CustomerCommonOperations
    {
        public static void ClearCustomerDataUnusedFields(DTO.CustomerContactData contact, SubjectLegalType customerType)
        {
            switch (customerType)
            {
                case SubjectLegalType.Individual:
                    contact.VatNumber1 = null;
                    contact.VatNumber2 = null;
                    contact.BusinessName = null;
                    break;
                case SubjectLegalType.Freelance:
                    contact.BusinessName = null;
                    break;
                case SubjectLegalType.Company_Business:
                case SubjectLegalType.Other:
                    contact.FirstName = null;
                    contact.LastName = null;
                    contact.BirthCity = null;
                    contact.BirthCityCode = null;
                    contact.BirthCountryCode = null;
                    contact.BirthProvince = null;
                    contact.BirthProvinceCode = null;
                    contact.BirthDate = System.Data.SqlTypes.SqlDateTime.MinValue.Value;
                    contact.Gender = null;
                    break;
            }
        }

        public static void ClearCustomerUnusedFields(DTO.CustomerInternal customer)
        {
            if (customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Company_Business &&
                customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Other)

                customer.LegaleRepresentative = null;

            ClearCustomerDataUnusedFields(customer.ContactData, (SubjectLegalType)customer.ContactData.SubjectLegalTypeID);

            if (customer.LegaleRepresentative != null)
                ClearCustomerDataUnusedFields(customer.LegaleRepresentative, (SubjectLegalType.Individual));
        }

        public static void ClearCustomerUnusedFields(DTO.ImportedCustomerInternal customer)
        {
            if (customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Company_Business &&
                customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Other)

                customer.LegaleRepresentative = null;

            ClearCustomerDataUnusedFields(customer.ContactData, (SubjectLegalType)customer.ContactData.SubjectLegalTypeID);

            if (customer.LegaleRepresentative != null)
                ClearCustomerDataUnusedFields(customer.LegaleRepresentative, SubjectLegalType.Individual);
        }

        public static void UpdateLocationCodesAndNames(CUST_ReadModelInterface customerReadInterface, DTO.CustomerInternal customer)
        {
            if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other)
            {
                return;
            }
            var customerContactData = customer.ContactData;
            if (IsItaliano(customerContactData.CountryCode))
            {
                UpdateItalianLocationCodesAndNames(customerReadInterface, customerContactData);
            }
            else
            {
                UpdateOtherLocationCodesAndNames(customerReadInterface, customerContactData);
            }
            if (IsItaliano(customerContactData.BirthCountryCode))
            {
                UpdateItalianBirthLocationCodesAndNames(customerReadInterface, customerContactData);
            }
            else
            {
                UpdateOtherBirthLocationCodesAndNames(customerReadInterface, customerContactData);
            }
        }

        public static void UpdateLocationCodesAndNames(CUST_ReadModelInterface customerReadInterface, DTO.ImportedCustomerInternal customer)
        {
            if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other)
            {
                return;
            }
            var customerContactData = customer.ContactData;
            if (IsItaliano(customerContactData.CountryCode))
            {
                UpdateItalianLocationCodesAndNames(customerReadInterface, customerContactData);
            }
            else
            {
                UpdateOtherLocationCodesAndNames(customerReadInterface, customerContactData);
            }
            if (IsItaliano(customerContactData.BirthCountryCode))
            {
                UpdateItalianBirthLocationCodesAndNames(customerReadInterface, customerContactData);
            }
            else
            {
                UpdateOtherBirthLocationCodesAndNames(customerReadInterface, customerContactData);
            }
        }

        static void UpdateItalianLocationCodesAndNames(CUST_ReadModelInterface customerReadInterface, DTO.CustomerContactData customerContactData)
        {
            if (!customerReadInterface.IsProvinceMappedWithCountry(customerContactData.ProvinceCode, customerContactData.CountryCode))
            {
                customerContactData.ProvinceCode = "";
            }
            if (customerReadInterface.IsCityMappedWithProvinceAndCountry(customerContactData.CityCode, customerContactData.ProvinceCode, customerContactData.CountryCode))
            {
                var city = customerReadInterface.GetCityByCode(customerContactData.CityCode);
                if (city != null)
                    customerContactData.City = city.NameEnglish;
            }
        }

        static void UpdateItalianBirthLocationCodesAndNames(CUST_ReadModelInterface customerReadInterface, DTO.CustomerContactData customerContactData)
        {
            if (!customerReadInterface.IsProvinceMappedWithCountry(customerContactData.BirthProvinceCode, customerContactData.BirthCountryCode))
            {
                customerContactData.BirthProvinceCode = "";
            }
            if (customerReadInterface.IsCityMappedWithProvinceAndCountry(customerContactData.BirthCityCode, customerContactData.BirthProvinceCode, customerContactData.BirthCountryCode))
            {
                var birthCity = customerReadInterface.GetCityByCode(customerContactData.BirthCityCode);
                if (birthCity != null)
                {
                    customerContactData.BirthCity = birthCity.NameEnglish;
                    customerContactData.BirthCityCode = birthCity.Code;
                }
            }
        }

        static void UpdateOtherLocationCodesAndNames(CUST_ReadModelInterface customerReadInterface, DTO.CustomerContactData customerContactData)
        {
            customerContactData.CityCode = null;
            customerContactData.ProvinceCode = customerContactData.CountryCode;
        }

        static void UpdateOtherBirthLocationCodesAndNames(CUST_ReadModelInterface customerReadInterface, DTO.CustomerContactData customerContactData)
        {
            customerContactData.BirthCityCode = null;
            customerContactData.BirthProvinceCode = customerContactData.BirthCountryCode;
        }

        public static string FindContryCodeEx(CUST_ReadModelInterface customerReadInterface, string countryCode)
        {
            return customerReadInterface.GetCountries(countryCode, false).Where(x => x.IsoCode == countryCode).Select(x => x.ITFCCode).FirstOrDefault();
        }

        public static bool IsItaliano(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return false;

            countryCode = countryCode.ToUpperInvariant();
            return
                countryCode == "IT" ||
                countryCode == "ITALY" ||
                countryCode == "ITALIA";

        }



        public static bool isNullAnagraficaDatiAggiuntivi(AnagraficaDatiAggiuntivi anagraficaDatiAggiuntivi)
        {

            if (string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Cognome) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.ComuneNascita) &&
               anagraficaDatiAggiuntivi.DataNascita.Year <= 1900 &&
               anagraficaDatiAggiuntivi.DataRilascioDocumento.Year <= 1900 &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Email) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.EmailCertificata) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.EnteRilascioDocumento) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Facebook) &&
               anagraficaDatiAggiuntivi.IDAnagraficaDocumenti <= 0 &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.NumeroDocumento) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.ProvinciaNascita) &&
               anagraficaDatiAggiuntivi.Sesso == null &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Skype) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.StatoNascita) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Twitter) &&
               string.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.CommLanguage) &&
               !anagraficaDatiAggiuntivi.FlagEsenteIva.HasValue &&
               !anagraficaDatiAggiuntivi.FlagPivaNonDisponibile.HasValue                
               )
            {
                return true;

            }
            else
            {
                return false;
            }

        }


        /// <summary>
        /// Remove any additional contracts that differ from GetGdprLegalContracts response
        /// </summary>
        /// <param name="leglReadModelInterface"></param>
        /// <param name="parameters"></param>
        public static void ClearGdprContracts(LEGL_ReadModelInterface leglReadModelInterface, DTO.CustomerInternal customer, int? idLogin = null)
        {
            if(customer.GdprParameters != null && customer.GdprParameters.GdprContractsRequestParameters != null)
            {
                var requestParams = customer.GdprParameters.GdprContractsRequestParameters;
                List<Business.ReadModel.GdprContractSignature> gdprContracts = null;

                if (string.IsNullOrWhiteSpace(customer.CustomerCode) || !idLogin.HasValue)
                {
                    gdprContracts = leglReadModelInterface.GetGdprLegalContracts(requestParams.LanguageIsoCode, requestParams.ServiceCode, requestParams.SubjectLegalType, requestParams.CountryCode);
                }
                else
                {
                    gdprContracts = leglReadModelInterface.GetGdprLegalContractsForCustomer(requestParams.LanguageIsoCode, requestParams.ServiceCode, idLogin.Value, customer.CustomerCode);
                }

                customer.GdprParameters.GdprContractSignatures.RemoveAll(s => gdprContracts.All(gdprc => gdprc.ContractId != s.ContractId));
            }            
        }
    }
}
