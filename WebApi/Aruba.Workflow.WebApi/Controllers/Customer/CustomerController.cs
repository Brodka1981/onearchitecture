using Aruba.Business.DTO;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.CUST;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.PecAccountData;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.Specialized;
using Aruba.Interfaces.Common.Extensions;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    public class CustomerController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CustomerInfo> Get(string customerCode, string companyCode, ReadModel.enums.InvoiceServiceType? serviceType = null)
        {
            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            if (!this.IsAdmin && !this.IsOperator && this.IsCustomer && UserContext.SubjectCode != customerCode)
            {
                return new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = "Customer can't get info for another customer"
                };
            }

            if (UserContext.IsCloudResellerCustomerUser()) {
                return new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_NOT_ALLOWED_PROVIDER.AddPar(UserContext.Provider));
            }

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                string contextUsername = null;
                if (string.IsNullOrEmpty(customerCode) || this.IsCustomer)
                {
                    contextUsername = apiRequest.ContextUsername;
                }
                var result = readModel.GetCustomer(companyCode, contextUsername, customerCode, serviceType);

                if (result != null)
                {
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.ContactData);
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.LegaleRepresentative);
                    response.Success = true;
                    response.Body = result;
                    try
                    {
                        var customerAreaHelper = new CustomerAreaHelper(UserContext, Helper);
                        response.Body.DataValidazioneFiscale = customerAreaHelper.GetDataValidazioneFiscale(result.ContactData.FiscalCode,
                                                                                         result.ContactData.VatNumber1);
                    }
                    catch (Exception e)
                    {
                        response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_GET_DATA_VALIDAZIONE_FISCALE)
                        {
                            ExceptionMessage = e.ToString()
                        };
                    }
                }
                else
                    response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_ID_NOT_EXIST.AddPar(customerCode));
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.GetCustomersResult> GetCustomers(
            int currentPage, int pageSize,
            int? customerTypeID = null,
            string companyCode = null, string brandCode = null, string userName = null,
            DateTime? registerDateMin = null, DateTime? registerDateMax = null,
            string firstName = null, string lastName = null, string businessName = null,
            string fiscalCode = null, string vatNumber = null,
            string countryCode = null, string provinceCode = null, string cityCode = null, string cityName = null,
            string streetAddress = null, string zipCode = null,
            string phoneNumber = null, string mobilePhoneNumber = null, string email = null,
            string priceListCode = null, string customerCode = null, bool? onlyActive = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.GetCustomersResult>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                GetCustomersResult result;

                if (companyCode != null && companyCode.ToUpperInvariant() == "ARUBA" && brandCode != null && brandCode.ToUpperInvariant() == "ARUBA")
                {
                    var technorailReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                    var parsedLoginId = !string.IsNullOrWhiteSpace(customerCode) ? (int?)int.Parse(customerCode) : null;

                    result = technorailReadModel.GetCustomers(customerTypeID, userName, firstName, lastName, businessName, fiscalCode, vatNumber, countryCode,
                        provinceCode, cityName, streetAddress, zipCode, phoneNumber, mobilePhoneNumber, email, parsedLoginId, onlyActive, currentPage, pageSize);
                }
                else
                {
                    var customerReadModel = new CUST_ReadModelInterface(UserContext);

                    result = customerReadModel.GetCustomers(false, sortBy, sortMode, currentPage, pageSize,
                    customerTypeID,
                    companyCode, brandCode, userName,
                    registerDateMin, registerDateMax,
                    firstName, lastName, businessName,
                    fiscalCode, vatNumber,
                    countryCode, provinceCode, cityCode, cityName,
                    streetAddress, zipCode,
                    phoneNumber, mobilePhoneNumber, email,
                    priceListCode, customerCode, onlyActive);
                }

                response.Success = true;
                response.Body = result;
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.GetCustomersResult>(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMERS)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="login"></param>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public ApiResponse<ReadModel.CustomerInfo> GetCustomerByLogin(string companyCode, string login, ReadModel.enums.InvoiceServiceType? serviceType = null)
        {
            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                // TODO: shouldn't we check if ContextUsername == login to provide consistent logic flow with Get(int id) action?
                // if we pass both login (ContextUsername) and requested customer ID to readModel.GetCustomer
                // then it checks if customer ID for specified login equals to requested customer ID
                // but when we pass only login (like in this case) that check is not performed so therefore behaviour is inconsistent
                var result = readModel.GetCustomer(companyCode, login, null, serviceType);

                if (result != null)
                {
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.ContactData);
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.LegaleRepresentative);
                    response.Success = true;
                    response.Body = result;
                }
                else
                    response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_LOGIN_NOT_EXIST.AddPar(login));
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<bool> CheckAnagraficaHasFullPersonalData(string login)
        {
            ApiResponse<bool> retVal = new ApiResponse<bool>();
            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);

                retVal.Body = readModel.CheckAnagraficaHasFullPersonalData(login);
                retVal.Success = true;

            }
            catch (Exception e)
            {
                retVal = new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            return retVal;
        }

        public ApiResponse<ReadModel.CustomerInfo> GetCustomerByFiscalCodeForRelocate(string fiscalCode, string companyCode, string countryCode = null)
        {
            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                // Validates the fact that one customer can get the anagraphic data relative to a fiscal code only if that fiscal code is coherent with the name and surname of the customer that call the action
                var validator = new GetCustomerByFiscalCodeValidator(this);
                var data = new GetCustomerByFiscalCodeData()
                {
                    CountryCode = countryCode,
                    FiscalCode = fiscalCode,
                };
                validator.Validate(data);

                var readModel = new CUST_ReadModelInterface(UserContext);
                var result = readModel.GetCustomerOldArchByFiscalCode(fiscalCode, companyCode, countryCode);

                if (result != null)
                {
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.ContactData);
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.LegaleRepresentative);
                    response.Success = true;
                    response.Body = result;
                }
                else
                {
                    response.Success = true;
                    response.Body = null;
                }

            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerInfo> GetCustomerByVatNumberForRelocate(string vatNumber, string companyCode, string countryCode = null)
        {
            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                // Validates the fact that one customer can get the anagraphic data relative to a fiscal code only if that fiscal code is coherent with the name and surname of the customer that call the action
                var validator = new GetCustomerByVatNumberValidator(this);
                validator.Validate(vatNumber);

                var readModel = new CUST_ReadModelInterface(UserContext);
                var result = readModel.GetCustomerOldArchByVatNumber(vatNumber, companyCode, countryCode);

                if (result != null)
                {
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.ContactData);
                    CustomerOperations.ClearFakeCustomerAdditionalData(result.LegaleRepresentative);
                    response.Success = true;
                    response.Body = result;
                }
                else
                {
                    response.Success = true;
                    response.Body = null;
                }

            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }


        /// <summary>
        /// Get Customer data from email, fiscal code or vat number. This method Accepts only one input out of email, fiscal code and vat number.
        /// </summary>
        /// <param name="value">The customer data.</param>
        /// <returns></returns>
        public ApiResponse<ReadModel.CustomerHints> PostCustomerHintsRequest([FromBody] DTO.CustomerHintsInput value)
        {
            return ExecuteWorkflow<DTO.CustomerHintsInput, ReadModel.CustomerHints>(value, new PostCustomerHintsRequestValidator(this));
        }

        public ApiResponse<bool> PostUsernameRemindRequest([FromBody] DTO.UsernameRemindRequest request)
        {
            return ExecuteWorkflow<DTO.UsernameRemindRequest, bool>(request, new PostUsernameRemindRequestValidator(this));
        }

        /// <summary>
        /// Creates a new customer.
        /// </summary>
        /// <param name="value">The customer data.</param>
        /// <param name="validateOnly">true to only validate input data without creating the new customer.</param>
        /// <returns>Data about the new customer.</returns>
        public ApiResponse<ReadModel.CustomerInfo> PostCustomer([FromBody] DTO.Customer value, bool? validateOnly = false)
        {
            string appName = null;
            try
            {
                var apiRequest = Helper.GetApiRequest();
                appName = apiRequest.AppName;
            }
            catch { }


            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };
            var internalCustomerEntity = new DTO.CustomerInternal()
            {
                CompanyCode = value.CompanyCode,
                BrandCode = value.BrandCode,
                PaymentTypeId = value.PaymentTypeId,
                AutomaticRenew = value.AutomaticRenew,
                FullFillmentAutomaticRenew = value.FullFillmentAutomaticRenew,
                GdprParameters = value.GdprParameters,
                ProvenienceType = value.ProvenienceType,
                SecretAnswer = value.SecretAnswer,
            };
            internalCustomerEntity.ContactData = value.ContactData;
            internalCustomerEntity.LegaleRepresentative = value.LegaleRepresentative;
            internalCustomerEntity.NewMailbox = value.NewMailbox;
            internalCustomerEntity.CreateNewMailbox = value.CreateNewMailbox;
            internalCustomerEntity.CommLanguage = value.CommLanguage;
            internalCustomerEntity.IsFreeVat = value.IsVatFree;
            internalCustomerEntity.IsVatNumberNotAvailable = value.IsVatNumberNotAvailable;
            internalCustomerEntity.RequestAppName = appName;
            internalCustomerEntity.RequestDevice = value.RequestDevice;

            //If Phone number is null copy the mobile phone number
            if (internalCustomerEntity.ContactData != null &&
                    (internalCustomerEntity.ContactData.PhoneNumber == null || string.IsNullOrEmpty(internalCustomerEntity.ContactData.PhoneNumber.Number)))
            {
                internalCustomerEntity.ContactData.PhoneNumber = internalCustomerEntity.ContactData.MobilePhoneNumber;
            }
            //If Phone number is null copy the mobile phone number
            if (internalCustomerEntity.LegaleRepresentative != null &&
                    (internalCustomerEntity.LegaleRepresentative.PhoneNumber == null || string.IsNullOrEmpty(internalCustomerEntity.LegaleRepresentative.PhoneNumber.Number))
               )
            {
                internalCustomerEntity.LegaleRepresentative.PhoneNumber = internalCustomerEntity.LegaleRepresentative.MobilePhoneNumber;
            }

            try
            {
                if ((UserContext.CompanyCompatibilityLevel == enCompatibilityLevel.OldArch) || (UserContext.CompanyCompatibilityLevel == enCompatibilityLevel.Undefined))
                {
                    var validator = new PostCustomerValidatorOldArch(this);
                    validator.Validate(internalCustomerEntity);
                }
                else
                {
                    var validator = new PostCustomerValidatorNewArch(this);
                    validator.Validate(internalCustomerEntity);
                }

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    response = ExecuteWorkflow<DTO.CustomerInternal, ReadModel.CustomerInfo>(internalCustomerEntity);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        public ApiResponse<ReadModel.SimpleCustomerResponse> PostSimpleCustomer([FromBody] DTO.SimpleCustomer simpleCustomer)
        {
            var response = new ApiResponse<ReadModel.SimpleCustomerResponse>() { Success = false };

            try
            {
                if (!string.IsNullOrEmpty(simpleCustomer.MobilePhoneNumber))
                {
                    var validator = new PostSimpleCustomerValidatorPhonNumber(this);
                    validator.Validate(simpleCustomer);
                }

                simpleCustomer.ClientIP = Helper.GetApiRequest().ClientIP ?? HttpContext.Current.Request.UserHostAddress;


                response = ExecuteWorkflow<DTO.SimpleCustomer, ReadModel.SimpleCustomerResponse>(simpleCustomer);
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        /// <summary>
        /// Creates a new customer.
        /// </summary>
        /// <param name="value">The customer data.</param>
        /// <param name="validateOnly">true to only validate input data without creating the new customer.</param>
        /// <returns>Data about the new customer.</returns>
        public ApiResponse<ReadModel.CustomerInfo> PostImportedCustomer([FromBody] DTO.ImportedCustomer value, bool? validateOnly = false)
        {
            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };
            var internalCustomerEntity = new DTO.ImportedCustomerInternal()
            {
                //CustomerTypeID = value.CustomerTypeID,
                BrandCode = value.BrandCode,
                PaymentTypeId = value.PaymentTypeId,
                AutomaticRenew = value.AutomaticRenew,
                FullFillmentAutomaticRenew = value.FullFillmentAutomaticRenew,
                ExternalUsername = value.ExternalUsername
            };
            internalCustomerEntity.ContactData = value.ContactData;
            internalCustomerEntity.LegaleRepresentative = value.LegaleRepresentative;
            try
            {
                //Transform ImportedCustomer in Customer to use Customer Formal Validation
                var transformedCustomer = new DTO.Customer()
                {
                    //CustomerTypeID = value.CustomerTypeID,
                    BrandCode = value.BrandCode,
                    PaymentTypeId = value.PaymentTypeId,
                    AutomaticRenew = value.AutomaticRenew,
                    FullFillmentAutomaticRenew = value.FullFillmentAutomaticRenew,
                    ContactData = value.ContactData,
                    LegaleRepresentative = value.LegaleRepresentative,
                };

                var responseValidation = this.ValidateParameter(transformedCustomer);

                if (!responseValidation.Success)
                {
                    return new ApiResponse<ReadModel.CustomerInfo>(responseValidation);
                }

                var validator = new PostImportedCustomerValidator(this);
                validator.Validate(internalCustomerEntity);

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    response = ExecuteWorkflow<DTO.ImportedCustomerInternal, ReadModel.CustomerInfo>(internalCustomerEntity);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        /// <summary>
        /// Updates a customer in the Customer Area.
        /// </summary>
        /// <param name="customer">The customer information to update.</param>
        /// <param name="validateOnly">Set to true to validate input data without updating the customer.</param>
        /// <returns>An API response containing the updated customer information.</returns>
        [HttpPut]
        public ApiResponse<ReadModel.CustomerInfo> PutCustomerArea([FromBody] DTO.ModifiedCustomer customer, bool? validateOnly = false)
        {
            // Inizializza la risposta con il flag di successo impostato su falso
            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };
            try
            {
                var customerAreaHelper = new CustomerAreaHelper(UserContext, Helper);
                // Verifica la presenza del tipo giuridico
                if (!customer.ContactData.LegalTypeID.HasValue)
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_LEGAL_TYPE_ABSENT);

                // Inizializza un oggetto per contenere le informazioni del cliente originale
                var originalCustomer = new CustomerInfo();
                // Esegue le validazioni comuni per i campi del cliente
                customerAreaHelper.ValidateCommonFields(customer, out originalCustomer, this);

                // Esegue le validazioni specifiche in base al tipo giuridico
                switch ((SubjectLegalType)customer.ContactData.LegalTypeID)
                {
                    // Valida il cliente come individuo
                    case SubjectLegalType.Individual:
                        customerAreaHelper.ValidateIndividualCustomer(customer, originalCustomer);
                        break;
                    // Valida il cliente come libero professionista
                    case SubjectLegalType.Freelance:
                        customerAreaHelper.ValidateFreelanceCustomer(customer, originalCustomer);
                        break;
                    // Valida il cliente come ditta individuale
                    case SubjectLegalType.IndividualBusiness:
                        customerAreaHelper.ValidateIndividualBusinessCustomer(customer, originalCustomer);
                        break;
                    // Valida il cliente come azienda o altro
                    case SubjectLegalType.Company_Business:
                    case SubjectLegalType.Other:
                    case SubjectLegalType.No_Profit_Organization:
                        customerAreaHelper.ValidateBusinessOrOtherCustomer(customer, originalCustomer);
                        break;
                    default:
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID);
                }

                // Effettua l'operazione di inserimento o aggiornamento del cliente
                return PutCustomer(customer, validateOnly);
            }
            catch (WorkflowOperationException wex)
            {
                // Gestisce le eccezioni relative al flusso di lavoro
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        /// <summary>
        /// Updates a customer.
        /// </summary>
        /// <param name="customer">The customer to update.</param>
        /// <param name="validateOnly">true to only validate input data without updating the new customer.</param>
        /// <returns>Nothing.</returns>
        public ApiResponse<ReadModel.CustomerInfo> PutCustomer([FromBody] DTO.ModifiedCustomer customer, bool? validateOnly = false)
        {
            if (UserContext.IsCloudResellerCustomerUser()) {
                return new ApiResponse<ReadModel.CustomerInfo>(MessageCodesCustomer.ERR_CUSTOMER_NOT_ALLOWED_PROVIDER.AddPar(UserContext.Provider));
            }

            string appName = null;
            try
            {
                var apiRequest = Helper.GetApiRequest();
                appName = apiRequest.AppName;
            }
            catch { }

            var custInterface = new CUST_ReadModelInterface(UserContext);
            var originalCustomer = custInterface.GetCustomer(null, customer.CustomerCode);

            CheckOwnerDataCompanySubject(originalCustomer.CompanyCode, originalCustomer.CustomerCode);

            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };
            var internalCustomerEntity = new DTO.CustomerInternal()
            {
                CompanyCode = customer.CompanyCode,
                CustomerCode = customer.CustomerCode,
                BrandCode = originalCustomer.BrandCode
            };
            internalCustomerEntity.CommLanguage = customer.CommLanguage;

            var contactData = customer.ContactData;

            // Fix: country is never updatable, province is not updatable only if country is not Italia
            contactData.CountryCode = originalCustomer.ContactData.CountryCode;
            if (!(contactData.CountryCode == "IT" || contactData.CountryCode == "ITALY" || contactData.CountryCode == "ITALIA"))
            {
                contactData.ProvinceCode = originalCustomer.ContactData.ProvinceCode;
                contactData.Province = originalCustomer.ContactData.Province;
            }
            //

            if (contactData != null)
            {
                var customerAreaHelper = new CustomerAreaHelper(UserContext, Helper);
                internalCustomerEntity.ContactData = new DTO.CustomerContactData()
                {
                    //CoutryCode = originalCustomer.ContactData.CoutryCode,
                    //BirthCity = originalCustomer.ContactData.BirthCity,
                    //BirthCityCode = originalCustomer.ContactData.BirthCityCode,
                    //BirthCountryCode = originalCustomer.ContactData.BirthCountryCode,
                    //BirthDate = originalCustomer.ContactData.BirthDate.GetValueOrDefault(),
                    //BirthProvince = originalCustomer.ContactData.BirthProvince,
                    //BirthProvinceCode = originalCustomer.ContactData.BirthProvinceCode,
                    ////Gender = originalCustomer.ContactData.Gender,
                    //FirstName = originalCustomer.ContactData.FirstName,
                    //LastName = originalCustomer.ContactData.LastName,

                    SubjectLegalTypeID = (int)customerAreaHelper.CheckSubjectLegalTypeID(originalCustomer.ContactData.SubjectLegalTypeID, contactData.LegalTypeID),
                    CertifiedEmail = contactData.CertifiedEmail,
                    City = contactData.City,
                    CityCode = contactData.CityCode,
                    CountryCode = contactData.CountryCode,

                    DocumentTypeID = contactData.DocumentTypeID,
                    Email = contactData.Email,
                    Facebook = contactData.Facebook,
                    FaxNumber = contactData.FaxNumber,
                    Gender = contactData.Gender,
                    IdentificationDocumentCertificationAuthority = contactData.IdentificationDocumentCertificationAuthority,
                    IdentificationDocumentNumber = contactData.IdentificationDocumentNumber,
                    IdentificationDocumentValidFromDate = contactData.IdentificationDocumentValidFromDate,
                    MobilePhoneNumber = contactData.MobilePhoneNumber,
                    PhoneNumber = contactData.PhoneNumber,
                    Province = contactData.Province,
                    ProvinceCode = contactData.ProvinceCode,
                    SecondaryEmail = contactData.SecondaryEmail,
                    Skype = contactData.Skype,
                    StreetAddress = contactData.StreetAddress,
                    StreetNumber = contactData.StreetNumber,
                    Twitter = contactData.Twitter,
                    ZipCode = contactData.ZipCode,
                    FiscalCode = contactData.FiscalCode,
                    VatNumber1 = contactData.VatNumber,
                    FirstName = contactData.FirstName,
                    LastName = contactData.LastName,
                    BusinessName = customerAreaHelper.CheckBusinessName(originalCustomer.ContactData.BusinessName, contactData.BusinessName)
                };
            }
            internalCustomerEntity.LegaleRepresentative = customer.LegaleRepresentative;
            internalCustomerEntity.GdprParameters = customer.GdprParameters;
            internalCustomerEntity.RequestAppName = appName;
            internalCustomerEntity.RequestDevice = customer.RequestDevice;

            //If Phone number is null copy the mobile phone number
            if (internalCustomerEntity.ContactData != null &&
                    (internalCustomerEntity.ContactData.PhoneNumber == null || string.IsNullOrEmpty(internalCustomerEntity.ContactData.PhoneNumber.Number)))
            {
                internalCustomerEntity.ContactData.PhoneNumber = internalCustomerEntity.ContactData.MobilePhoneNumber;
            }
            //If Phone number is null copy the mobile phone number
            if (internalCustomerEntity.LegaleRepresentative != null &&
                    (internalCustomerEntity.LegaleRepresentative.PhoneNumber == null || string.IsNullOrEmpty(internalCustomerEntity.LegaleRepresentative.PhoneNumber.Number))
               )
            {
                internalCustomerEntity.LegaleRepresentative.PhoneNumber = internalCustomerEntity.LegaleRepresentative.MobilePhoneNumber;
            }
            //14/09/2023 vengono aggiornati tutti i dati
            //internalCustomerEntity.UpdateNotEditableFields = (!string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.FirstName) && !string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.LastName));

            // 10/01/2024 controllo per tipo oggetto legale se i campi editabili sono valorizzati o meno  
            switch (internalCustomerEntity.ContactData.SubjectLegalTypeID)
            { //Persona fisica
                case 1:
                //Libero Professionista (freelance)
                case 2:
                    internalCustomerEntity.UpdateNotEditableFields = (!string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.FirstName) &&
                                                                     !string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.LastName));
                    break;
                //Azienda
                case 3:
                // pubblica amministrazione
                case 5:
                    internalCustomerEntity.UpdateNotEditableFields = (!string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.BusinessName));
                    break;
                //Ditta individuale
                case 4:
                    internalCustomerEntity.UpdateNotEditableFields = (internalCustomerEntity.ContactData.FirstName != null) &&
                                                                      (internalCustomerEntity.ContactData.LastName != null) &&
                                                                      !string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.BusinessName);
                    break;
                //Altro   
                case null:
                default:
                    internalCustomerEntity.UpdateNotEditableFields = (!string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.FirstName) &&
                                                                     !string.IsNullOrWhiteSpace(internalCustomerEntity.ContactData.LastName));
                    break;
            }
            try
            {
                if ((UserContext.CompanyCompatibilityLevel == enCompatibilityLevel.OldArch) || (UserContext.CompanyCompatibilityLevel == enCompatibilityLevel.Undefined))
                {
                    var validator = new PutCustomerValidatorOldArch(this);
                    validator.Validate(internalCustomerEntity);
                    // HACK
                    internalCustomerEntity.ContactData.SubjectLegalTypeID = validator.CustomerTypeID ?? 0;
                }
                else
                {
                    var validator = new PutCustomerValidatorNewArch(this);
                    // Validate only the legal representative
                    validator.Validate(internalCustomerEntity);
                }

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    response = ExecuteWorkflow<DTO.CustomerInternal, ReadModel.CustomerInfo>(internalCustomerEntity);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        /// <summary>
        /// Updates a customer for Aruba Core only.
        /// </summary>
        /// <param name="customer">The customer to update.</param>
        /// <param name="validateOnly">true to only validate input data without updating the new customer.</param>
        /// <returns>Nothing.</returns>
        public ApiResponse<ReadModel.CustomerInfo> PutCustomerCore([FromBody] DTO.ModifiedCustomerCore customer, bool? validateOnly = false)
        {
            //var modifiedCustomerBase = new DTO.ModifiedCustomer
            //{
            //    CommLanguage = customer.CommLanguage,
            //    CompanyCode = customer.CompanyCode,
            //    ContactData = customer.ContactData,
            //    CustomerCode = customer.CustomerCode,
            //    GdprParameters = customer.GdprParameters,
            //    LegaleRepresentative = customer.LegaleRepresentative,
            //    RequestDevice = customer.RequestDevice
            //};

            //var formalValidationResult = ValidateParameter(modifiedCustomerBase);
            //if (!formalValidationResult.Success)
            //{
            //    return new ApiResponse<ReadModel.CustomerInfo>(formalValidationResult);
            //}

            string appName = null;
            try
            {
                var apiRequest = Helper.GetApiRequest();
                appName = apiRequest.AppName;
            }
            catch { }

            var custInterface = new CUST_ReadModelInterface(UserContext);
            var originalCustomer = custInterface.GetCustomer(null, customer.CustomerCode);

            CheckOwnerDataCompanySubject(originalCustomer.CompanyCode, originalCustomer.CustomerCode);

            var response = new ApiResponse<ReadModel.CustomerInfo>() { Success = false };
            var internalCustomerEntity = new DTO.CustomerInternal()
            {
                CompanyCode = customer.CompanyCode,
                CustomerCode = customer.CustomerCode,
                BrandCode = "Aruba",
                UpdateNotEditableFields = true,
                IsInternalProcedure = IsOperator
            };
            internalCustomerEntity.CommLanguage = customer.CommLanguage;

            var contactData = customer.ContactData;

            if (contactData != null)
            {
                internalCustomerEntity.ContactData = new DTO.CustomerContactData()
                {
                    SubjectLegalTypeID = contactData.SubjectLegalTypeID,
                    CertifiedEmail = contactData.CertifiedEmail,
                    City = contactData.City,
                    CityCode = contactData.CityCode,
                    CountryCode = contactData.CountryCode,
                    DocumentTypeID = contactData.DocumentTypeID,
                    Email = contactData.Email,
                    Facebook = contactData.Facebook,
                    FaxNumber = contactData.FaxNumber,
                    Gender = contactData.Gender,
                    IdentificationDocumentCertificationAuthority = contactData.IdentificationDocumentCertificationAuthority,
                    IdentificationDocumentNumber = contactData.IdentificationDocumentNumber,
                    IdentificationDocumentValidFromDate = contactData.IdentificationDocumentValidFromDate,
                    MobilePhoneNumber = contactData.MobilePhoneNumber,
                    PhoneNumber = contactData.PhoneNumber,
                    Province = contactData.Province,
                    ProvinceCode = contactData.ProvinceCode,
                    SecondaryEmail = contactData.SecondaryEmail,
                    Skype = contactData.Skype,
                    StreetAddress = contactData.StreetAddress,
                    StreetNumber = contactData.StreetNumber,
                    Twitter = contactData.Twitter,
                    ZipCode = contactData.ZipCode,
                    FiscalCode = contactData.FiscalCode,
                    VatNumber1 = contactData.VatNumber,
                    FirstName = contactData.FirstName,
                    LastName = contactData.LastName,
                    BusinessName = contactData.BusinessName,
                    BirthDate = contactData.BirthDate
                };
                if (Enum.IsDefined(typeof(DTO.Enums.CustomerIdentityType), contactData.IdentityType))
                    internalCustomerEntity.ContactData.IdentityType = (DTO.Enums.CustomerIdentityType)contactData.IdentityType;
            }
            else
            {
                internalCustomerEntity.ContactData = new CustomerContactData();
            }

            internalCustomerEntity.LegaleRepresentative = customer.LegaleRepresentative;
            internalCustomerEntity.GdprParameters = customer.GdprParameters;
            internalCustomerEntity.RequestAppName = appName;
            internalCustomerEntity.RequestDevice = customer.RequestDevice;

            //If Phone number is null copy the mobile phone number
            if (internalCustomerEntity.ContactData != null &&
                    (internalCustomerEntity.ContactData.PhoneNumber == null || string.IsNullOrEmpty(internalCustomerEntity.ContactData.PhoneNumber.Number)))
            {
                internalCustomerEntity.ContactData.PhoneNumber = internalCustomerEntity.ContactData.MobilePhoneNumber;
            }
            //If Phone number is null copy the mobile phone number
            if (internalCustomerEntity.LegaleRepresentative != null &&
                    (internalCustomerEntity.LegaleRepresentative.PhoneNumber == null || string.IsNullOrEmpty(internalCustomerEntity.LegaleRepresentative.PhoneNumber.Number))
               )
            {
                internalCustomerEntity.LegaleRepresentative.PhoneNumber = internalCustomerEntity.LegaleRepresentative.MobilePhoneNumber;
            }

            DateTime defaultMinDateAnagrafica = new DateTime(1900, 1, 1);

            if (internalCustomerEntity.ContactData.BirthDate == DateTime.MinValue)
            {
                internalCustomerEntity.ContactData.BirthDate = defaultMinDateAnagrafica;
            }

            if (internalCustomerEntity.ContactData.IdentificationDocumentValidFromDate == null)
            {
                internalCustomerEntity.ContactData.IdentificationDocumentValidFromDate = defaultMinDateAnagrafica;
            }

            try
            {
                //var validator = new PutCustomerValidatorCore(this);
                //validator.Validate(internalCustomerEntity);

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    response = ExecuteWorkflow<DTO.CustomerInternal, ReadModel.CustomerInfo>(internalCustomerEntity);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fiscalValidationSearch"></param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<ReadModel.Cerved.CompanyInfoCerved> CompanyDirectoryCervedSearch([FromBody] DTO.CervedSearchRequest fiscalValidationSearch)
        {
            var response = new ApiResponse<ReadModel.Cerved.CompanyInfoCerved>() { Success = false };

            try
            {
                response = ExecuteWorkflow<DTO.CervedSearchRequest, ReadModel.Cerved.CompanyInfoCerved>(fiscalValidationSearch);
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }


        /// <summary>
		/// Updates an anagrafica
		/// </summary>
		/// <param name="anagrafica">the anagrafica to update</param>
		/// <returns>Nothing.</returns>
		public ApiResponse<ReadModel.AnagraficaExtended> PutAnagrafica([FromBody] DTO.Anagrafica anagrafica)
        {
            var response = new ApiResponse<ReadModel.AnagraficaExtended>() { Success = false };

            try
            {
                var validator = new PutAnagraficaValidator(this);
                validator.Validate(anagrafica);

                response = ExecuteWorkflow<DTO.Anagrafica, ReadModel.AnagraficaExtended>(anagrafica);
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        public ApiResponse<bool> PutCustomerPriceList(DTO.CustomerPriceList customerPriceListDTO)
        {
            // ATTENTION
            // SIMPLY RETURN ExecuteWorkflow that return correct ApiResponse with specific error
            //  or in alternative catch WorkflowOperationException

            return ExecuteWorkflow<DTO.CustomerPriceList, bool>(customerPriceListDTO, new PutCustomerPriceListValidator(this));
        }

        #region Customer preferences

        /// <summary>
        /// Gets the preferences.
        /// </summary>
        /// <param name="customerCode">The customer identifier.</param>
        /// <returns></returns>
        public ApiResponse<List<ReadModel.CustomerPreference>> GetPreferences(string customerCode)
        {
            var apiRequest = Helper.GetApiRequest();
            var response = new ApiResponse<List<ReadModel.CustomerPreference>>
            {
                Success = false
            };

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);

                response.Body = readModel.GetCustomerPreferences(customerCode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<List<ReadModel.CustomerPreference>>(MessageCodesCustomer.ERR_CUSTOMER_GET_PREFERENCES_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        /// <summary>
        /// Posts the preferences.
        /// </summary>
        /// <param name="customerPreferences">The customer preferences.</param>
        /// <returns></returns>
        public ApiResponse PostPreferences([FromBody] DTO.CustomerPreferences customerPreferences)
        {
            try
            {
                return ExecuteWorkflow<DTO.CustomerPreferences, bool>(customerPreferences, new PostPreferencesValidator(this));
            }
            catch (Exception ex)
            {
                return new ApiResponse(MessageCodesCustomer.ERR_CUSTOMER_PREFERENCES_UPDATE_FAILED)
                {
                    ExceptionMessage = ex.Message
                };
            }
        }

        #endregion Customer preferences

        public ApiResponse<List<SecretQuestion>> GetSecretQuestions(string companyCode, string language)
        {
            var apiRequest = Helper.GetApiRequest();

            var response = new ApiResponse<List<SecretQuestion>>
            {
                Success = false
            };

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                response.Body = readModel.GetSecretQuestions(companyCode, language, apiRequest.ClientIP);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<List<SecretQuestion>>(MessageCodesCustomer.ERR_CUSTOMER_GET_SECRET_QUESTIONS_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }


        public ApiResponse<CustomerSummaryResult> GetCustomerSummary(string customerCode, string serviceTypes)
        {
            var response = new ApiResponse<CustomerSummaryResult> { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;
            try
            {
                if (string.IsNullOrEmpty(customerCode) || string.IsNullOrEmpty(serviceTypes))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_INVALID_PARAMS);
                }

                string login = UserContext.SubjectCode == customerCode ? UserContext.UserName : "";
                if (string.IsNullOrEmpty(login))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_FAILED.AddPar(customerCode));
                }

                var custReadModel = new CUST_ReadModelInterface(UserContext);
                response.Body = custReadModel.GetCustomerSummary(login, serviceTypes);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response = new ApiResponse<CustomerSummaryResult>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CustomerSummaryResult>(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_FAILED.AddPar(customerCode))
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        /// <summary>
        /// Update birth Data for Customer or Legal Rapresentative if the customer is a Company
        /// </summary>
        /// <param name="customerBirthData"></param>
        /// <returns></returns>
        public ApiResponse<bool> PostCustomerBirthDataAdmin([FromBody] DTO.CustomerContactDataBirth customerBirthData)
        {
            CheckOwnerDataCompanySubject(UserContext.CompanyCode, customerBirthData.CustomerCode);
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                response = ExecuteWorkflow<DTO.CustomerContactDataBirth, bool>(customerBirthData);
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="codFisc"></param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<bool> IsCodFiscHasSpid([FromUri] string codFisc)
        {
            TECHNO_CUST_ReadModelInterface _technoCustReadmodelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var customerAreaHelper = new CustomerAreaHelper(UserContext, Helper);
                int customerId = _technoCustReadmodelInterface.GetAnagraficaByCodiceFiscale(codFisc).IDAnagrafica;
                response.Body = customerAreaHelper.GetCustomerSpid(customerId, false);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }


        public ApiResponse<string> PostNewLogin([FromBody] CreateLogin loginData)
        {
            var response = new ApiResponse<string>() { Success = false };

            loginData.IDAnagrafica = UserContext.IDAnagraficaTechnorail;
            loginData.ClientIP = Helper.GetApiRequest().ClientIP;
            loginData.CompanyCode = UserContext.CompanyCode;
            loginData.CustomerCode = UserContext.SubjectCode;
            loginData.UserName = UserContext.UserName;

            try
            {
                var responseWithObject = ExecuteWorkflow<CreateLogin, DTO.CreatedLogin>(loginData, new PostNewLoginValidator(this));
                response.Success = responseWithObject.Success;
                response.ExceptionMessage = responseWithObject.ExceptionMessage;
                response.ResultMessage = responseWithObject.ResultMessage;
                response.ResultCode = responseWithObject.ResultCode;
                response.IsAsync = responseWithObject.IsAsync;
                response.MessageId = responseWithObject.MessageId;
                response.ResultMessageParameters = responseWithObject.ResultMessageParameters;
                response.ValidationResultSummary = responseWithObject.ValidationResultSummary;
                response.Version = responseWithObject.Version;
                response.Body = responseWithObject.Body != null ? responseWithObject.Body.Login : null;
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        public ApiResponse<DTO.CreatedLogin> PostNewLoginAdmin([FromBody] CreateLogin loginData)
        {
            var response = new ApiResponse<DTO.CreatedLogin>() { Success = false };

            loginData.ClientIP = Helper.GetApiRequest().ClientIP;
            loginData.CompanyCode = null;
            loginData.CustomerCode = null;
            loginData.SkipNotification = true;
            loginData.UseImportTemplateForNotification = false;
            loginData.UserName = null;

            try
            {
                if (loginData.IDAnagrafica == null)
                    throw new Exception("IdAnagrafica Obbligatorio");

                response = ExecuteWorkflow<CreateLogin, DTO.CreatedLogin>(loginData, new PostNewLoginValidator(this));
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        public ApiResponse<string> PostNewEmail([FromBody] MailboxData mailbox)
        {
            try
            {
                MailboxDataExtension mailboxDataExtension = new MailboxDataExtension
                {
                    Email = mailbox.CreateMailbox ? mailbox.Email : "aruba",
                    OrderId = mailbox.OrderId,
                    Password = mailbox.CreateMailbox ? mailbox.Password : new SecureString("arubaaruba"),
                    CreateMode = mailbox.CreateMode,
                    CreateMailbox = mailbox.CreateMailbox
                };

                if (mailbox.CreateMailbox)
                {
                    return ExecuteWorkflow<MailboxDataExtension, string>(mailboxDataExtension, new PutEnableNewEmailValidator(this));
                }
                else
                {
                    var validator = new PutEnableNewEmailValidator(this);
                    validator.Validate(mailboxDataExtension);
                    return new ApiResponse<string>() { Success = true };
                }
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<string>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        public ApiResponse<string> GetInfoFromFreeMailPasswordResetToken([FromUri] string token)
        {
            try
            {
                var _procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                if (!_procedureInterne_ModelInterface.IsValidPasswordResetToken(token))
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_REQUEST_RESET_EXPIRED);
                var response = new ApiResponse<string>();

                string cryptKey = ConfigurationManager.AppSettings.Get("FreeMailResetPassword.EncryptKey").ToStringEx("25heEt%/yrwG3$r_");
                token = token.Replace("\n", "");
                //token = HttpUtility.UrlDecode(token);

                var tdes = new TripleDESCryptoExtensions(cryptKey);
                var decriptedQuerystring = tdes.Decrypt(token);

                var parameters = UrlHelper.GetParametersFronQuerystring(decriptedQuerystring);
                var nomecasella = parameters["nomecasella"];
                var datacreazione = DateTime.ParseExact(parameters["datacreazione"], "yyyyMMddHHmm", CultureInfo.InvariantCulture);

                if (string.IsNullOrEmpty(nomecasella))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_MAILBOXNAME_EMPTY);
                }

                if (datacreazione == DateTime.MinValue)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_DATE_EMPTY);
                }

                if ((DateTime.Now - datacreazione).TotalMinutes >= 30)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_REQUEST_RESET_EXPIRED);
                }

                response.Body = nomecasella;
                response.Success = true;

                return response;

            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<string>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        public ApiResponse<bool> PostNewMailBoxPassword([FromBody] PostNewMailBoxPasswordRequest request)
        {
            var mailBoxNewPasswordRequest = new MailBoxNewPasswordRequest();
            try
            {
                var tokenrequest = GetInfoFromFreeMailPasswordResetToken(request.Token);
                if (!tokenrequest.Success)
                {
                    throw new Exception(tokenrequest.ExceptionMessage);
                }
                mailBoxNewPasswordRequest.Token = request.Token;
                mailBoxNewPasswordRequest.MailBoxName = tokenrequest.Body;
                mailBoxNewPasswordRequest.SessionId = request.SessionId;
                mailBoxNewPasswordRequest.NewPassword = request.NewPassword;
                return ExecuteWorkflow<MailBoxNewPasswordRequest, bool>(mailBoxNewPasswordRequest);
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<bool> CheckNewMailBoxAvailability([FromUri] string mailboxName)
        {
            try
            {
                Guid sessionId;

                if (!Guid.TryParse(Helper.GetApiRequest().SessionID, out sessionId))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MAILBOX_INCOMPLETE_DATA);
                }

                NameValueCollection queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString.Add("orig_ip", Helper.GetApiRequest().ClientIP);
                queryString.Add("session_id", sessionId.ToString());
                string _querystring = $"{mailboxName}&{queryString.ToString()}";
                var response = new ApiResponse<bool>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.CheckNewMailBoxAvailability(_querystring);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<bool> ExistsFiscalCode([FromUri] string fiscalCode)
        {
            try
            {
                var response = new ApiResponse<bool>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.ExistsFiscalCode(fiscalCode);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<bool> ExistsVatNumber([FromUri] string vatNumber, string countryCode = null)
        {
            try
            {
                var response = new ApiResponse<bool>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.ExistsVatNumber(vatNumber, countryCode);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpPut]
        public ApiResponse<int?> PutRelocateLoginAnagrafica([FromBody] RelocateLoginAnagraficaRequest relocateLoginAnagraficaRequest)
        {
            var relocateLoginAnagraficaInput = new RelocateLoginAnagraficaInput
            {
                IdLogin = UserContext.IDLoginTechnorail.Value,
                NewIdAnagrafica = relocateLoginAnagraficaRequest.NewIDAnagrafica
            };

            var validator = new PutRelocateLoginAnagraficaValidator(this);
            validator.Validate(relocateLoginAnagraficaInput);

            var ret = ExecuteWorkflow<RelocateLoginAnagraficaInput, int?>(relocateLoginAnagraficaInput);

            if (ret.Success)
            {
                ExternalCacheManager.ClearAuthCache(UserAuthSsoToken);
            }

            return ret;
        }

        [HttpPut]
        public ApiResponse<DataValidazioneFiscaleServiceRequest> PutDataValidazioneFiscale([FromBody] ValidazioneFiscaleRequest validazioneFiscale)
        {
            var apiRequest = Helper.GetApiRequest();

            var response = new ApiResponse<DataValidazioneFiscaleServiceRequest>();

            try
            {
                var readModel = new TECHNO_COMM_ModelInterface(UserContext);
                response.Body = readModel.UpdateDataValidazioneFiscale(validazioneFiscale);
                response.Success = response.Body.Success;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<DataValidazioneFiscaleServiceRequest>(MessageCodesCustomer.ERR_PUT_DATA_VALIDAZIONE_FISCALE)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> PutCustomerDefaultLanguage([FromBody] CustomerDefaultLanguage value)
        {
            ApiResponse<bool> response;
            try
            {
                var result = ExecuteWorkflow<CustomerDefaultLanguage, bool>(value);
                return result;
            }
            catch (WorkflowOperationException wex)
            {
                response = new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_UPDATEDEFAULTLANGUAGE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<bool> CanRelocateLoginAnagrafica()
        {
            try
            {
                var response = new ApiResponse<bool>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.CanRelocateLoginAnagrafica(UserContext.IDLoginTechnorail.Value);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<bool> IsCloudMigratedCustomer()
        {
            try
            {
                var response = new ApiResponse<bool>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.IsCloudMigratedCustomer(UserContext.IDLoginTechnorail.Value);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<bool>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<int?> GetCustomerCloudCompany()
        {
            try
            {
                var response = new ApiResponse<int?>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.GetCustomerCloudCompany(UserContext.IDLoginTechnorail.Value);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<int?>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.ValidationVatNumberVIES> ValidateVatNumberVIES(string countryCode, string vatNumber, bool forceNoCallVIES = false, bool includeDetails = false)
        {
            try
            {
                var response = new ApiResponse<ReadModel.ValidationVatNumberVIES>();
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technoCustreadModelInterface.ValidateVatNumberVIES(countryCode, vatNumber, forceNoCallVIES, includeDetails);
                response.Success = true;
                return response;
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<ReadModel.ValidationVatNumberVIES>(wex.MessageCode)
                {
                    Success = false,
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
        }

        [HttpPost]
        public ApiResponse<bool> PostVIESVatNumberValidation([FromBody] DTO.ValidationVatNumberVIES validationVatNumberVIES)
        {
            if (validationVatNumberVIES == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_POST_VIES_VAT_BODY_NULL);
            if (string.IsNullOrWhiteSpace(validationVatNumberVIES.VatNumber))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_POST_VIES_VAT_NUMBER_NULL);
            if (string.IsNullOrWhiteSpace(validationVatNumberVIES.CountryCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_POST_VIES_VAT_COUNTRY_CODE_NULL);

            //Fix VAT number
            validationVatNumberVIES.VatNumber =
                VatNumberHelper.GetVatNumberWithoutPrefix(validationVatNumberVIES.CountryCode,
                    validationVatNumberVIES.VatNumber);

            return ExecuteWorkflow<DTO.ValidationVatNumberVIES, bool>(validationVatNumberVIES);
        }


        public ApiResponse<string> GetCustomerLanguage(string customerCode)
        {
            var response = new ApiResponse<string>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            if (!this.IsAdmin && !this.IsOperator && this.IsCustomer && UserContext.SubjectCode != customerCode)
            {
                return new ApiResponse<string>(MessageCodesCustomer.ERR_CUSTOMER_GET_LANGUAGE_FAILED)
                {
                    ExceptionMessage = "Customer can't get language info for another customer"
                };
            }

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);

                var result = readModel.GetCustomerLanguage(customerCode);

                if (result != null)
                {
                    response.Success = true;
                    response.Body = result;
                }
                else
                    response = new ApiResponse<string>(MessageCodesCustomer.ERR_CUSTOMER_LANGUAGE_NOT_FOUND.AddPar(customerCode));
            }
            catch (Exception e)
            {
                response = new ApiResponse<string>(MessageCodesCustomer.ERR_CUSTOMER_GET_LANGUAGE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }


        public ApiResponse<VatNumberInfo> GetVatNumberInfo(string customerCode)
        {
            var response = new ApiResponse<VatNumberInfo>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            if (!this.IsAdmin && !this.IsOperator && this.IsCustomer && UserContext.SubjectCode != customerCode)
            {
                return new ApiResponse<VatNumberInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_VATNUMBERINFO_FAILED)
                {
                    ExceptionMessage = "Customer can't get Vat Number info for another customer"
                };
            }

            try
            {
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var result = technoCustreadModelInterface.GetVatNumberInfo(customerCode);

                if (result != null)
                {
                    response.Success = true;
                    response.Body = result;
                }
                else
                    response = new ApiResponse<VatNumberInfo>(MessageCodesCustomer.ERR_CUSTOMER_LANGUAGE_NOT_FOUND.AddPar(customerCode));
            }
            catch (Exception e)
            {
                response = new ApiResponse<VatNumberInfo>(MessageCodesCustomer.ERR_CUSTOMER_GET_VATNUMBERINFO_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        /// <summary>
        /// Updates customer service owner data
        /// </summary>
        /// <param name="serviceOwnerData">Service owner data to update. Set CustomerID and OwnerDataID properties to update data.</param>
        /// <returns>Boolean: true if success</returns>
        public ApiResponse<bool> PutServiceOwnerData([FromBody] DTO.ServiceOwnerData serviceOwnerData)
        {
            try
            {
                //Validate
                new PutServiceOwnerDataValidator(this).Validate(serviceOwnerData);
                //Exec WF
                return ExecuteWorkflow<DTO.ServiceOwnerData, bool>(serviceOwnerData);
            }
            catch (WorkflowOperationException wfexc)
            {
                return new ApiResponse<bool>(wfexc.MessageCode)
                {
                    ExceptionMessage = wfexc.ToString()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Update customer service billing data
        /// </summary>
        /// <param name="serviceBillingData">Service billing data to update. Set CustomerId and BillingDataId properties to update data.</param>
        /// <returns></returns>
	    public ApiResponse<bool> PutServiceBillingData([FromBody] DTO.ServiceBillingData serviceBillingData)
        {
            try
            {
                //Validate
                new PutServiceBillingDataValidator(this).Validate(serviceBillingData);
                //Exec WF
                return ExecuteWorkflow<DTO.ServiceBillingData, bool>(serviceBillingData);
            }
            catch (WorkflowOperationException wfexc)
            {
                return new ApiResponse<bool>(wfexc.MessageCode)
                {
                    ExceptionMessage = wfexc.ToString()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<bool> IsFiscalCodeValid([FromUri] string fiscalCode, string name, string surname, string countryCode, int subjectLegalType, bool? checkExistence, bool noName = false)
        {
            try
            {
                var fiscalCodeValidationData = new DTO.FiscalCodeValidationData
                {
                    CheckExistence = checkExistence,
                    CountryCode = countryCode,
                    FiscalCode = fiscalCode,
                    Name = name,
                    SubjectLegalType = (DTO.Enums.SubjectLegalType)subjectLegalType,
                    Surname = surname,
                    NoName = noName
                };
                var validator = new FiscalCodeValidator(this);
                validator.Validate(fiscalCodeValidationData);
                return new ApiResponse<bool>()
                {
                    Success = true,
                    Body = true
                };
            }
            catch (WorkflowOperationException wfexc)
            {
                return new ApiResponse<bool>(wfexc.MessageCode)
                {
                    ExceptionMessage = wfexc.ToString(),
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_FISCALCODE_VALIDATION)
                {
                    Success = true,
                    ExceptionMessage = ex.Message
                };
            }
        }

        [HttpGet]
        public ApiResponse<bool> IsVatNumberValid([FromUri] string vatNumber, string countryCode, bool? checkExistence)
        {
            var technorailReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
            try
            {
                if (!FiscalValidator.IsVatValid(vatNumber, countryCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_INVALID_VAT_FORMAT);

                if (checkExistence.HasValue && checkExistence.Value && technorailReadModel.ExistsVatNumber(vatNumber, countryCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_VAT_EXISTS);

                return new ApiResponse<bool>()
                {
                    Success = true,
                    Body = true
                };
            }
            catch (WorkflowOperationException wfexc)
            {
                return new ApiResponse<bool>(wfexc.MessageCode)
                {
                    ExceptionMessage = wfexc.ToString(),
                    Success = false
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_VAT_VALIDATION)
                {
                    ExceptionMessage = ex.Message,
                    Success = false,
                };
            }
        }

        [HttpGet]
        public ApiResponse<VatRateMOSS> GetDefaultVATRateMOSS()
        {
            var response = new ApiResponse<VatRateMOSS>();

            try
            {
                var commModelInterface = new COMM_ReadModelInterface(UserContext);
                var defVatRateFromMOSS = commModelInterface.GetMOSSVatRateDefault();

                response.Body = new VatRateMOSS
                {
                    VatRateCode = defVatRateFromMOSS.VatRateCode,
                    Rate = defVatRateFromMOSS.Rate
                };

                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<VatRateMOSS>(MessageCodesCustomer.ERR_CUSTOMER_GET_DEFAULTVATRATEMOSS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CUST.ServiceInfo>> GetCustomerServices(int serviceTypeId)
        {
            var response = new ApiResponse<List<ReadModel.CUST.ServiceInfo>>();

            try
            {
                List<ReadModel.CUST.ServiceInfo> resultList = new List<ReadModel.CUST.ServiceInfo>();

                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var custReadModel = new CUST_ReadModelInterface(UserContext);
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                var cloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var readModelInterface = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var connReadModel = new CONNECTIVITY_ReadModelInterface(UserContext);

                ServiceTypes serviceType;
                if (!Enum.TryParse(serviceTypeId.ToString(), out serviceType))
                    throw new Exception("Error while parsing service type");

                switch (serviceType)
                {
                    case ReadModel.Enums.ServiceTypes.DedicatedServer:
                        var dedicatedServers = technoReadModel.GetListDedicatedServer(UserContext.UserName, null, null, null, null, null);


                        resultList.AddRange(dedicatedServers.DedicatedServerInfoList.Select(profile =>
                        {
                            return new ReadModel.CUST.ServiceInfo() { Id = profile.LinkID, Name = profile.Name };
                        })
                        );

                        break;
                    case ReadModel.Enums.ServiceTypes.Housing:
                        var housings = technoReadModel.GetListHousing(UserContext.UserName, null, null, null, null, null);


                        resultList.AddRange(housings.HousingServersInfoList.Select(profile =>
                        {
                            return new ReadModel.CUST.ServiceInfo() { Id = profile.LinkID, Name = profile.Name };
                        })
                        );

                        break;
                    case ReadModel.Enums.ServiceTypes.ServerGroup:
                        var serverGroups = technoReadModel.GetListServerGroup(UserContext.IDAnagraficaTechnorail, null, null, null, null, null);


                        resultList.AddRange(serverGroups.ServerGroupInfoList.Select(profile =>
                        {
                            return new ReadModel.CUST.ServiceInfo() { Id = profile.LinkID, Name = profile.Name };
                        })
                        );
                        break;
                    case ReadModel.Enums.ServiceTypes.MSOffice:
                        int userId = commReadModel.GetIDLoginByLogin(UserContext.UserName);

                        var statusesList = Enum.GetValues(typeof(ServiceStatuses))
                                            .Cast<ServiceStatuses>()
                                            .Where(serviceTypeE =>
                                                        serviceTypeE == ServiceStatuses.Activating ||
                                                        serviceTypeE == ServiceStatuses.InApproval ||
                                                        serviceTypeE == ServiceStatuses.Active ||
                                                        serviceTypeE == ServiceStatuses.Suspending ||
                                                        serviceTypeE == ServiceStatuses.Suspended ||
                                                        serviceTypeE == ServiceStatuses.Deactivating ||
                                                        serviceTypeE == ServiceStatuses.ToBeActivated ||
                                                        serviceTypeE == ServiceStatuses.ToBeUpgraded ||
                                                        serviceTypeE == ServiceStatuses.ActivatingError)
                                            .Select(serviceTypeE => (int)serviceTypeE)
                                            .ToArray();
                        var statusesIds = string.Join(",", statusesList);
                        var deliveryBody = deliveryReadModel.GetOffice365ServiceByIdUser(userId, statusesIds, null, null, null, null);

                        var office365Ids = string.Join(",", deliveryBody.Items.Select(item => item.LicenseId.ToString()).ToArray());

                        var licenses = commReadModel.GetOfficeLicenses(UserContext.UserName, office365Ids);

                        licenses.Items = deliveryReadModel.MergeOffice365LicenseDetail<Office365LicenseInfo>(deliveryBody.Items, licenses.Items);


                        resultList.AddRange(licenses.Items.Select(profile =>
                        {
                            return new ReadModel.CUST.ServiceInfo() { Id = profile.LicenseId, Name = profile.PrimaryDomainName };
                        })
                        );

                        break;
                    case ReadModel.Enums.ServiceTypes.CommercialContract:
                        var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);
                        var commercialContracts = readModelInterface.GetCommercialContracts(UserContext.UserName, nextRenewCloudInDays, null, null, null, null);


                        resultList.AddRange(commercialContracts.CommercialContracts.Select(profile =>
                        {
                            return new ReadModel.CUST.ServiceInfo() { Id = profile.ContractId, Name = profile.ContractCode };
                        })
                        );

                        break;
                    case ReadModel.Enums.ServiceTypes.Cloud:
                        var cloudDetails = cloudReadModel.GetCustomerCloudDetails(UserContext.UserName, UserContext.IDAnagraficaTechnorail.Value).GetAwaiter().GetResult();

                        if (cloudDetails != null)
                        {
                            resultList.Add(new ReadModel.CUST.ServiceInfo()
                            {
                                Id = cloudDetails.CloudId,
                                Name = cloudDetails.Username
                            });
                        }

                        break;
                    case ReadModel.Enums.ServiceTypes.Sms:
                        //var hostTrendoo = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                        //var smsList = readModel.GetCustomerSmsProfileList(hostTrendoo, UserContext.UserName, null, null, "ExpirationDate", "Desc");

                        var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                        var trendooAdminUser = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                        var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
                        var smsList = technoReadModel.GetCustomerSmsProfileList(trendooHost, trendooAdminUser, trendooAdminPassword, UserContext.UserName, null, null, "ExpirationDate", "Desc");

                        resultList.AddRange(smsList
                                             .Items
                                             .Select(profile => new ReadModel.CUST.ServiceInfo
                                             {
                                                 Id = profile.IDSmsProfile,
                                                 Name = profile.SmsProfileName
                                             })
                        );

                        break;
                    case ReadModel.Enums.ServiceTypes.Rdns:
                        var rdnsList = custReadModel.GetIPAddressListForReversDNS(UserContext.UserName, null, null, null, null, null, "", "Desc");

                        resultList.AddRange(rdnsList);

                        break;
                    case ServiceTypes.ADSL:
                        var adslList = connReadModel.GetCustomerADSLServices(UserContext.UserName);
                        resultList.AddRange(adslList
                            .Select(adsl => new ReadModel.CUST.ServiceInfo
                            {
                                Id = adsl.ServiceId,
                                Name = string.Format("{0}, {1} {2}", adsl.ActivationAddress.City, adsl.ActivationAddress.Address, adsl.ActivationAddress.AddressNumber)
                            }));
                        break;
                    case ServiceTypes.Fiber:
                        var statusIds = string.Join(",", Array.ConvertAll(Enum.GetValues(typeof(ConnectivityServiceStatus))
                                                                             .Cast<ConnectivityServiceStatus>()
                                                                             .Where(s => s != ConnectivityServiceStatus.Deactivated && s != ConnectivityServiceStatus.ActivationCancelled)
                                                                             .ToArray(), value => (int)value));
                        var fiberList = connReadModel.GetCustomerFiberServices(UserContext.IDLoginTechnorail.Value, statusIds);
                        resultList.AddRange(fiberList
                            .Select(adsl => new ReadModel.CUST.ServiceInfo
                            {
                                Id = adsl.ServiceId,
                                Name = string.Format("{0}, {1} {2}", adsl.ActivationAddress.City, adsl.ActivationAddress.Address, adsl.ActivationAddress.AddressNumber)
                            }));
                        break;
                    case ReadModel.Enums.ServiceTypes.SmsInActivation:
                    case ReadModel.Enums.ServiceTypes.Discount:
                    default:
                        break;
                }

                response.Body = resultList;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<ReadModel.CUST.ServiceInfo>>(MessageCodesCustomer.ERR_CUSTOMER_GET_SERVICES_ERROR)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<SendDisconoscimentoNotificationResponse> SendDisconoscimentoNotification([FromBody] DTO.SendDisconoscimentoNotificationRequest request)
        {
            return ExecuteWorkflowEx<DTO.SendDisconoscimentoNotificationRequest, SendDisconoscimentoNotificationResponse>(request, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFSendDisconoscimentoNotification", false);
        }

        public ApiResponse<RestoreDataDisconoscimentoResponse> RestoreDataDisconoscimento([FromBody] DTO.RestoreDataDisconoscimentoRequest request)
        {
            var result = ExecuteWorkflowEx<DTO.RestoreDataDisconoscimentoRequest, RestoreDataDisconoscimentoResponse>(request, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFRestoreDataDisconoscimento", false);
            return result;
        }

        public ApiResponse<CustomerModifiedData> GetCustomerModifiedDataByGuid(Guid guidChange)
        {
            var response = new ApiResponse<CustomerModifiedData>() { Success = false };

            try
            {
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var result = technoCustreadModelInterface.GetCustomerModifiedDataByGuid(guidChange);

                if (result != null)
                {
                    response.Success = true;
                    response.Body = result;
                }
                else
                {
                    response = new ApiResponse<CustomerModifiedData>(MessageCodesCustomer.ERR_DISCONOSCIMENTO_DATA_NOT_FOUND);
                }

            }
            catch (Exception e)
            {
                response = new ApiResponse<CustomerModifiedData>(MessageCodesCustomer.ERR_DISCONOSCIMENTO_GETMODIFICATION)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<CustomerCertifiedServices> CheckCustomerCertifiedServices()
        {
            var customerAreaHelper = new CustomerAreaHelper(UserContext, Helper);
            return customerAreaHelper.GetCustomerCertifiedServices();
        }
        public ApiResponse<List<CustomerDomainsResponse>> GetCustomerDomains()
        {
            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var response = new ApiResponse<List<CustomerDomainsResponse>>();
                response.Body = technoReadModel.GetCustomerDomains();
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CustomerDomainsResponse>>(MessageCodesCustomer.ERR_GET_CUSTOMER_DOMAINS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [HttpPost]
        public ApiResponse<CustomerDomainsAlignResponse> CustomerDomainsAlign([FromBody] List<CustomerDomainsResponse> customerDomains)
        {
            try
            {
                var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                return new CustomerDomainsAlignResponseValidator().ValidateResponse(technoReadModel.CustomerDomainsAlign(customerDomains));
            }
            catch (Exception ex)
            {
                return new ApiResponse<CustomerDomainsAlignResponse>(MessageCodesCustomer.ERR_CUSTOMER_DOMAINS_ALIGN_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [HttpPost]
        public ApiResponse<PECGetTitolareDataResponse> GetCustomerTitolareData([FromBody] CustomerTitolareDataRequest castomerTitleDataRequest)
        {

            var response = new ApiResponse<ReadModel.PecAccountData.PECGetTitolareDataResponse>();

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetAccountDataPec(castomerTitleDataRequest.FiscalCode, castomerTitleDataRequest.VatNumber, castomerTitleDataRequest.IdRiv);

                response.Success = true;
            }
            catch (Exception e)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<PECTitolareDataResponseCode> SetCustomerTitolareDataById([FromBody] PECTitolareData pecTitolareDataRequest)
        {

            var response = new ApiResponse<PECTitolareDataResponseCode>();

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.SetAccountDataPecById(pecTitolareDataRequest);

                response.Success = true;
            }
            catch (Exception e)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<PECTitolareDataResponseCode> SetCustomerTitolareDataByIdMovingMailbox([FromBody] PECTitolareData pecTitolareDataRequest)
        {

            var response = new ApiResponse<PECTitolareDataResponseCode>();

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.SetAccountDataPecByIdMovingMailbox(pecTitolareDataRequest);

                response.Success = true;
            }
            catch (Exception e)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<bool> AlignmentInvoiceData(int idAnagrafica)
        {
            var response = new ApiResponse<bool>();
            string json = string.Empty;

            try
            {
                var customerAreaHelper = new CustomerAreaHelper(UserContext, Helper);
                var respListIdLogin = customerAreaHelper.GetIdLoginByIdAnagrafica(idAnagrafica);

                var respCustomerAreaServiceIdList = respListIdLogin?.Success == true
                ? customerAreaHelper.GetCustomerAreaServiceIdListByIdLogin(respListIdLogin.Body)
                : null;

                List<ApiResponse<SetInvoicingDataResponse>> listSetInvoicingDataResponse = new List<ApiResponse<SetInvoicingDataResponse>>();
                if (respCustomerAreaServiceIdList != null && respCustomerAreaServiceIdList.Success)
                {
                    var singleSetInvoicingDataResponse = new ApiResponse<SetInvoicingDataResponse>();
                    dynamic jsonstring = new ExpandoObject();
                    jsonstring.CountServicies = respCustomerAreaServiceIdList.Body.Count();
                    List<ExpandoObject> listExpandoObject = new List<ExpandoObject>();
                    int errorServicies = 0;
                    foreach (var respCustomerAreaServiceId in respCustomerAreaServiceIdList.Body)
                    {
                        try
                        {
                            var invoicingDataRequest = customerAreaHelper.PrepareSetCustomerInvoiceData(idAnagrafica, respCustomerAreaServiceId);
                            singleSetInvoicingDataResponse = SetInvoiceData(invoicingDataRequest);
                            dynamic _result = new ExpandoObject();
                            _result.IdService = respCustomerAreaServiceId.Id;
                            _result.Success = singleSetInvoicingDataResponse.Success;
                            _result.ExceptionMessage = singleSetInvoicingDataResponse.ExceptionMessage;
                            listExpandoObject.Add(_result);
                            listSetInvoicingDataResponse.Add(singleSetInvoicingDataResponse);
                        }
                        catch (Exception e)
                        {
                            var x = new ApiResponse<SetInvoicingDataResponse>
                            {
                                Success = false,
                                Body = new SetInvoicingDataResponse { SuccessOperation = false },
                                ExceptionMessage = e.Message

                            };

                            listSetInvoicingDataResponse.Add(x);
                            dynamic _result = new ExpandoObject();
                            _result.IdService = respCustomerAreaServiceId.Id;
                            _result.Success = false;
                            _result.ExceptionMessage = e.Message;
                            listExpandoObject.Add(_result);
                        }
                        errorServicies = (!listSetInvoicingDataResponse.LastOrDefault().Success) ? (errorServicies + 1) : errorServicies;
                        singleSetInvoicingDataResponse = new ApiResponse<SetInvoicingDataResponse>();
                    }
                    jsonstring.countErrorServicies = errorServicies;
                    jsonstring.listServicies = listExpandoObject;
                    json = Newtonsoft.Json.JsonConvert.SerializeObject(jsonstring);
                }


                response.Success = listSetInvoicingDataResponse.All(x => x.Success);
                response.ResultMessage = json;
                response.Body = listSetInvoicingDataResponse.All(x => x.Success);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Body = false;
                response.SetMessageCode(MessageCodesCustomer.ALIGNMENT_INVOICE_DATA);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> AllineamentoInvoicingAllServicies([FromBody] DTO.AnagraficaExtendedWithServices model)
        {
            var response = new ApiResponse<bool>();
            try
            {
                ExecuteWorkflowEx<DTO.AnagraficaExtendedWithServices, ReadModel.UpdateAnagraficaExtendedWithServicesResult>(model, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateAnagraficaExtendedWithServices", true);
                return new ApiResponse<bool>()
                {
                    Success = true,
                    Body = true,
                    IsAsync = true,
                };
            }
            catch (Exception e)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS);
                response.ExceptionMessage = e.ToString();
                return response;
            }
        }

        [HttpPost]
        public ApiResponse<CustomerNormalizedPhoneNumbersResponse> GetNormalizedPhoneNumbers([FromBody] CustomerNormalizedPhoneNumbersRequest request)
        {
            var response = new ApiResponse<CustomerNormalizedPhoneNumbersResponse>();

            try
            {
                if (request?.Entries != null)
                {
                    var resultEntries = new List<CustomerNormalizedPhoneNumbersResponse.Entry>();

                    var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

                    List<string> phonePrefixes = custReadModelInterface.GetPhonePrefixes();

                    foreach (CustomerNormalizedPhoneNumbersRequest.Entry entry in request.Entries)
                    {
                        ReadModel.PhoneNumber phoneNumber = custReadModelInterface.ParsePhoneNumber(entry.Number, phonePrefixes);

                        resultEntries.Add(new CustomerNormalizedPhoneNumbersResponse.Entry
                        {
                            EntryId = entry.EntryId,
                            Prefix = phoneNumber?.Prefix,
                            Number = phoneNumber?.Number
                        });
                    }

                    response.Body = new CustomerNormalizedPhoneNumbersResponse { Entries = resultEntries };
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCustomer.ERR_CUSTOMER_GETNORMALIZEDPHONENUMBERS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        private ApiResponse<SetInvoicingDataResponse> SetInvoiceData([FromBody] DTO.SetInvoicingDataRequest model)
        {
            try
            {
                return ExecuteWorkflowEx<DTO.SetInvoicingDataRequest, ReadModel.SetInvoicingDataResponse>(model, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", false);

            }
            catch (Exception e)
            {
                var response = new ApiResponse<SetInvoicingDataResponse>()
                {
                    Success = false,
                    ExceptionMessage = e.ToString()
                };
                response.SetMessageCode(MessageCodesCustomer.ERR_SET_INVOCE_CUSTOMER_DATA);
                return response;
            }
        }
    }
}

