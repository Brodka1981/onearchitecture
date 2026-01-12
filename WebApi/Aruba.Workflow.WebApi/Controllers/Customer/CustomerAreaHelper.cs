using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.CUST;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Utils;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    public class CustomerAreaHelper
    {
        private readonly UserContext _userContext;
        private readonly ApiControllerHelper _helper;

        public CustomerAreaHelper(UserContext UserContext, ApiControllerHelper helper)
        {
            _userContext = UserContext;
            _helper = helper;
        }
        internal ApiResponse<List<int?>> GetIdLoginByIdAnagrafica(int idAnagrafica)
        {
            var response = new ApiResponse<List<int?>>();

            try
            {
                var readModel = new TECHNO_CUST_ReadModelInterface(_userContext);
                response.Body = readModel.GetIdLoginByIdAnagrafica(idAnagrafica);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesCustomer.ERR_GET_ID_LOGIN_BY_ID_ANAGRAFICA);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        internal ApiResponse<CustomerCertifiedServices> GetCustomerCertifiedServices()
        {
            var response = new ApiResponse<CustomerCertifiedServices>
            {
                Body = new CustomerCertifiedServices(),
                Success = true
            };

            CheckPec_DigitalSignature_Fatturazione(response);
            CustomerHasSpid(response);
            CustomerHasPecPlus(response);
            CustomerHasPecAAA(response);
            CustomerHasSubConservationService(response);

            return response;
        }
        internal void CheckPec_DigitalSignature_Fatturazione(ApiResponse<CustomerCertifiedServices> customerCertifiedServicesResponse)
        {
            var serviceManager = new ServiceManager();
            var loginServiceClient = serviceManager.GetLoginService();

            try
            {
                var loginServices = loginServiceClient.GetLoginServices(new ServiceReferences.LoginService.LoginInfoBase()
                {
                    Username = _userContext.UserName
                });

                if (loginServices.Success && loginServices.Value?.Length > 0)
                {
                    customerCertifiedServicesResponse.Body.HasPec = loginServices.Value.Contains(ServiceReferences.LoginService.ServicesEnum.ArubaPec);
                    customerCertifiedServicesResponse.Body.HasDigitalSignature = loginServices.Value.Contains(ServiceReferences.LoginService.ServicesEnum.DigitalSignatureKit);
                    customerCertifiedServicesResponse.Body.HasFatturazionePa = loginServices.Value.Contains(ServiceReferences.LoginService.ServicesEnum.FatturazionePa);
                }
            }
            catch (Exception e)
            {
                customerCertifiedServicesResponse.SetMessageCode(MessageCodesCustomer.ERR_GET_LOGIN_SERVICES_FAILED);
                customerCertifiedServicesResponse.ExceptionMessage = e.ToString();
                customerCertifiedServicesResponse.Success = false;
            }
        }

        internal void CustomerHasSpid(ApiResponse<CustomerCertifiedServices> customerCertifiedServicesResponse)
        {
            try
            {
                customerCertifiedServicesResponse.Body.HasSpid = GetCustomerSpid(customerId: _userContext.IDAnagraficaTechnorail.Value, includeDeleted: false);
            }
            catch (Exception e)
            {
                customerCertifiedServicesResponse.SetMessageCode(MessageCodesCustomer.ERR_GETSPIDSERVICES_FAILED);
                customerCertifiedServicesResponse.ExceptionMessage = e.ToString();
                customerCertifiedServicesResponse.Success = false;
            }
        }

        //Danilo
        internal bool GetCustomerSpid(int customerId, bool includeDeleted)
        {
            var deliveryReadModel = new DELIVERY_ReadModelInterface(_userContext);
            var spidServiceCustomer = deliveryReadModel.GetSpidServicesByCustomer(customerId, includeDeleted).ToList();

            return spidServiceCustomer.Any();
        }

        internal void CustomerHasPecPlus(ApiResponse<CustomerCertifiedServices> customerCertifiedServicesResponse)
        {
            try
            {
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(_userContext);
                var intestatarioServiziPec = technoCustReadModelInterface.GetDatiIntestatarioServizi(nomeTabServizio: "ArubaPecCaselle", iDAnagrafica: _userContext.IDAnagraficaTechnorail);
                customerCertifiedServicesResponse.Body.HasPecPlus = intestatarioServiziPec.Any(x => x.FlagDocumentazioneValidata);
                var servizioValidato = intestatarioServiziPec.Where(x => x.FlagDocumentazioneValidata).OrderByDescending(x => x.LastUpdate).FirstOrDefault();
                if (servizioValidato != null)
                    customerCertifiedServicesResponse.Body.IdTipoFlussoRiconoscimento = servizioValidato.IdTipoFlussoRiconoscimento;
            }
            catch (Exception e)
            {
                customerCertifiedServicesResponse.SetMessageCode(MessageCodesCustomer.ERR_DATIINTESTATARIOSERVIZI_FAILED);
                customerCertifiedServicesResponse.ExceptionMessage = e.ToString();
                customerCertifiedServicesResponse.Success = false;
            }
        }

        internal void CustomerHasPecAAA(ApiResponse<CustomerCertifiedServices> customerCertifiedServicesResponse)
        {
            try
            {
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(_userContext);
                customerCertifiedServicesResponse.Body.HasPecAAA = technoCustReadModelInterface.HasCustomerPecAAA(_userContext.IDAnagraficaTechnorail.Value);
            }
            catch (Exception e)
            {
                customerCertifiedServicesResponse.SetMessageCode(MessageCodesCustomer.ERR_DATIINTESTATARIOSERVIZI_FAILED);
                customerCertifiedServicesResponse.ExceptionMessage = e.ToString();
                customerCertifiedServicesResponse.Success = false;
            }
        }

        internal void CustomerHasSubConservationService(ApiResponse<CustomerCertifiedServices> customerCertifiedServicesResponse)
        {
            try
            {
                var technoCustReadModelInterface = new DELIVERY_ReadModelInterface(_userContext);
                var intestatarioSubConservationServices = technoCustReadModelInterface.GetSubConservationServicesForCustomer(_userContext.IDAnagraficaTechnorail.Value);
                customerCertifiedServicesResponse.Body.HasSubConservationService = intestatarioSubConservationServices.ToList().Count() > 0;
            }
            catch (Exception e)
            {
                customerCertifiedServicesResponse.SetMessageCode(MessageCodesCustomer.ERR_DATIINTESTATARIOSERVIZI_FAILED);
                customerCertifiedServicesResponse.ExceptionMessage = e.ToString();
                customerCertifiedServicesResponse.Success = false;
            }
        }

        internal DTO.SetInvoicingDataRequest PrepareSetCustomerInvoiceData(int idAnagrafica, ReadModel.CUST.ServiceInfo servicesInfo)
        {
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(_userContext);
            var anagrafica = technoCustReadModelInterface.GetCustomerByID(idAnagrafica);
            var apiRequest = _helper.GetApiRequest();
            string _login = anagrafica.UserName;
            List<InvoiceDataService> invoiceDataServices = new List<InvoiceDataService>();
            var invoiceDataService = new InvoiceDataService
            {
                IdService = servicesInfo.Id,
                ServiceType =
                          (DTO.Enums.InvoiceServiceType)Enum.Parse(typeof(DTO.Enums.InvoiceServiceType), servicesInfo.Name),
                ServiceDescription = Enum.Parse(typeof(DTO.Enums.InvoiceServiceType), servicesInfo.Name).ToString(),
            };
            invoiceDataServices.Add(invoiceDataService);
            return new DTO.SetInvoicingDataRequest()
            {
                IDCompany = _userContext.CompanyID,
                AppName = apiRequest.AppName,
                ClientIP = apiRequest.ClientIP,
                Operator = _userContext.UserName,
                Login = _login,
                CustomerType = (DTO.Enums.InvoiceCustomerType?)anagrafica.SubjectLegalTypeID,
                InvoiceData = MapInvoicingData(_login, anagrafica, invoiceDataService),
                Services = invoiceDataServices
            };
        }

        internal DTO.InvoiceData MapInvoicingData(string login, Aruba.Business.ReadModel.CustomerResult anagrafica, InvoiceDataService invoiceDataService)
        {
            DTO.InvoiceData result = null;

            if (anagrafica != null)
            {
                var customerInvoiceIdentity = GetCustomerInvoiceIdentity((ReadModel.enums.InvoiceServiceType)Enum.Parse(typeof(ReadModel.enums.InvoiceServiceType), invoiceDataService.ServiceDescription), invoiceDataService.IdService);
                result = new DTO.InvoiceData
                {
                    Address = anagrafica.Address,
                    Cell = anagrafica.MobilePhoneNumber.ToString(),
                    City = anagrafica.Commune,
                    CustomerType = (DTO.Enums.InvoiceCustomerType)anagrafica.SubjectLegalTypeID,
                    Email = anagrafica.Email,
                    Fax = anagrafica.FaxNumber.ToString(),
                    Firstname = string.IsNullOrEmpty(anagrafica.CustomerFirstName) ? customerInvoiceIdentity.Firstname : anagrafica.CustomerFirstName,
                    FiscalCode = anagrafica.FiscalCode,
                    Login = login,
                    LoginType = 1,// Aruba
                    Phone = anagrafica.PhoneNumber.ToString(),
                    PostalCode = anagrafica.ZipCode,
                    Province = anagrafica.ProvinceCode,
                    State = anagrafica.StateCode,
                    Surname = anagrafica.CustomerLastName,
                    VatCode = anagrafica.VatNumber1,
                    BusinessName = string.IsNullOrEmpty(anagrafica.CustomerBusinessName) ? customerInvoiceIdentity.BusinessName : anagrafica.CustomerBusinessName,
                    SdiCode = customerInvoiceIdentity.SdiCode,
                    InvoicePec = customerInvoiceIdentity.InvoicePec
                };
            }

            return result;
        }

        internal ReadModel.CustomerInvoiceIdentity GetCustomerInvoiceIdentity(ReadModel.enums.InvoiceServiceType serviceType, int? serviceId = null)
        {
            var result = new ReadModel.CustomerInvoiceIdentity();
            var apiRequest = _helper.GetApiRequest();
            try
            {
                var readModel = new INVOICE_ReadModelInterface(_userContext);
                var login = _userContext.UserName;
                var companyId = _userContext.CompanyID;
                result = readModel.GetCustomerInvoiceIdentity(login, companyId, serviceType, serviceId);
            }
            catch (Exception)
            {
            }

            return result;
        }
        internal ApiResponse<List<ReadModel.CUST.ServiceInfo>> GetCustomerAreaServiceIdListByIdLogin(List<int?> idLogins)
        {
            var response = new ApiResponse<List<ReadModel.CUST.ServiceInfo>>();

            List<ReadModel.CUST.ServiceInfo> result = new List<ReadModel.CUST.ServiceInfo>();
            try
            {
                var idLoginsString = string.Join(",", idLogins);
                var readModelTechno = new TECHNO_CUST_ReadModelInterface(_userContext);
                result = readModelTechno.GetCustomerAreaServiceIdListByIdLogin(idLoginsString);
                var readModelDelivery = new DELIVERY_ReadModelInterface(_userContext);
                result.AddRange(readModelDelivery.GetCustomerAreaServiceIdListByIdLogin(idLoginsString));
                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesCustomer.ERR_GET_CUSTOMER_AREA_SERVICEID_LIST_BY_IDLOGIN);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        /// <summary>
        /// Metodo per validare un cliente come individuo
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomer"></param>
        internal void ValidateIndividualCustomer(DTO.ModifiedCustomer customer, CustomerInfo originalCustomer)
        {
            ValidatNameSurnameCertifiedServices(customer, originalCustomer.ContactData.FirstName, originalCustomer.ContactData.LastName);
            ValidateCertified(customer, originalCustomer.ContactData.FiscalCode, originalCustomer.ContactData.VatNumber1);
        }

        /// <summary>
        /// Metodo per validare un cliente come libero professionista
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomer"></param>
        internal void ValidateFreelanceCustomer(DTO.ModifiedCustomer customer, CustomerInfo originalCustomer)
        {
            ValidatNameSurnameCertifiedServices(customer, originalCustomer.ContactData.FirstName, originalCustomer.ContactData.LastName);
            ValidateVatNumber(customer, originalCustomer.ContactData.VatNumber1);
            ValidateCertified(customer, originalCustomer.ContactData.FiscalCode, originalCustomer.ContactData.VatNumber1);
        }

        /// <summary>
        /// Metodo per validare un cliente come ditta individuale
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomer"></param>
        internal void ValidateIndividualBusinessCustomer(DTO.ModifiedCustomer customer, CustomerInfo originalCustomer)
        {
            if (customer.ContactData.FirstName == null && originalCustomer.ContactData.FirstName == string.Empty)
                customer.ContactData.FirstName = string.Empty;
            if (customer.ContactData.FirstName != originalCustomer.ContactData.FirstName)
            {
                if (originalCustomer.ContactData.SubjectLegalTypeID != (int)DTO.Enums.SubjectLegalType.Company_Business
                    && customer.ContactData.LegalTypeID != (int)DTO.Enums.SubjectLegalType.IndividualBusiness)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FIRST_NAME_INVALID);
                }
                else
                {
                    return;
                }
            }
            if (originalCustomer.ContactData.SubjectLegalTypeID != (int)DTO.Enums.SubjectLegalType.Company_Business
                && customer.ContactData.LegalTypeID != (int)DTO.Enums.SubjectLegalType.IndividualBusiness
                && string.IsNullOrEmpty(customer.ContactData.FirstName))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FIRST_NAME_INVALID);
            }

            if (originalCustomer.ContactData.SubjectLegalTypeID != (int)DTO.Enums.SubjectLegalType.Company_Business
               && customer.ContactData.LegalTypeID != (int)DTO.Enums.SubjectLegalType.IndividualBusiness
               && string.IsNullOrEmpty(customer.ContactData.LastName))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_LAST_NAME_INVALID);

            ValidatNameSurnameCertifiedServices(customer, originalCustomer.ContactData.FirstName, originalCustomer.ContactData.LastName);
            ValidateBusinesseOther(customer, originalCustomer);
        }

        /// <summary>
        /// Metodo per validare un cliente come azienda o altro
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomer"></param>
        internal void ValidateBusinessOrOtherCustomer(DTO.ModifiedCustomer customer, CustomerInfo originalCustomer)
        {
            ValidateBusinesseOther(customer, originalCustomer);
        }

        /// <summary>
        /// metodo per controllare se la ragione sociale e' stata cambiata
        /// </summary>
        /// <param name="originalBusinessName"> la ragione sociale salvata sul db</param>
        /// <param name="newBusinessName"> la nuova ragione sociale</param>
        /// <returns></returns>
        internal string CheckBusinessName(string originalBusinessName, string newBusinessName)
        {
            if (string.IsNullOrEmpty(originalBusinessName))
            {
                return null;
            }
            else if (!string.IsNullOrEmpty(newBusinessName) && newBusinessName != originalBusinessName)
            {
                return newBusinessName;
            }
            else
            {
                return originalBusinessName;
            }

        }

        /// <summary>
        /// metodo per controllare se la forma giuridica e' stata cambiata
        /// </summary>
        /// <param name="originalSubjectLegalTypeID"> la forma giuridica salvata sul db</param>
        /// <param name="newSubjectLegalTypeID"> la nuova forma giuridica</param>
        /// <returns></returns>
        internal int? CheckSubjectLegalTypeID(int? originalSubjectLegalTypeID, int? newSubjectLegalTypeID)
        {
            if (originalSubjectLegalTypeID == null)
            {
                return originalSubjectLegalTypeID;
            }
            else if (newSubjectLegalTypeID != null && newSubjectLegalTypeID != originalSubjectLegalTypeID)
            {
                if (originalSubjectLegalTypeID == (int)DTO.Enums.SubjectLegalType.Company_Business && newSubjectLegalTypeID == (int)DTO.Enums.SubjectLegalType.IndividualBusiness)
                    return newSubjectLegalTypeID;
                else
                {
                    return originalSubjectLegalTypeID;
                }
            }
            else
            {
                return originalSubjectLegalTypeID;
            }

        }

        /// <summary>
        /// metodo per ottenere la data di validazione fiscale
        /// </summary>
        /// <param name="fiscalCode"></param>
        /// <param name="vatNumber"></param>
        /// <returns></returns>
        internal DateTime? GetDataValidazioneFiscale(string fiscalCode, string vatNumber)
        {
            try
            {
                var anagraficaService = new ServiceManager().GetAnagraficaService();
                var respDataValidazioneFiscale = anagraficaService.GetDataValidazioneFiscale(fiscalCode, vatNumber).Value;

                if (respDataValidazioneFiscale != null)
                    return respDataValidazioneFiscale.DataValidazione;
                return null;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Metodo per validare i campi comuni del cliente
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomer"></param>
        /// <param name="controller"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidateCommonFields(DTO.ModifiedCustomer customer, out CustomerInfo originalCustomer, ApiControllerBase controller)
        {
            // Ottiene le informazioni del cliente originale
            originalCustomer = GetOriginalCustomer(customer);

            // Verifica la presenza del tipo giuridico
            if (!customer.ContactData.LegalTypeID.HasValue)
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_LEGAL_TYPE_ABSENT);
            // Verifica la presenza dei campi obbligatori
            if (originalCustomer.ContactData.FirstName != customer.ContactData.FirstName && string.IsNullOrEmpty(customer.ContactData.FirstName) && customer.ContactData.LegalTypeID.Value != (int)DTO.Enums.SubjectLegalType.IndividualBusiness)
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FIRST_NAME_ABSENT);
            if (originalCustomer.ContactData.LastName != customer.ContactData.LastName && string.IsNullOrEmpty(customer.ContactData.LastName))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_LAST_NAME_ABSENT);

            if (IsFiscalCodeRequired(customer.ContactData.CountryCode) && string.IsNullOrWhiteSpace(customer.ContactData.FiscalCode))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FISCAL_CODE_ABSENT);



            // Verifica se tutti i campi comuni sono stati modificati
            if ((originalCustomer.ContactData.FiscalCode != customer.ContactData.FiscalCode) &&
                (originalCustomer.ContactData.FirstName != customer.ContactData.FirstName ||
                 originalCustomer.ContactData.LastName != customer.ContactData.LastName))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FIRSTNAME_LASTNAME_FISCALCODE_ALL_CHANGED);

            // Verifica la validità del codice fiscale
            if (originalCustomer.ContactData.FiscalCode != customer.ContactData.FiscalCode)
            {
                if (!IsFiscalCodeValid(customer.ContactData.FiscalCode,
                                       customer.ContactData.FirstName,
                                       customer.ContactData.LastName,
                                       customer.ContactData.CountryCode,
                                       customer.ContactData.LegalTypeID ?? 0, false, controller))
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FISCALCODE_INVALID);
            }
            // Verifica la validità del P.Iva
            if (originalCustomer.ContactData.VatNumber1 != customer.ContactData.VatNumber && (SubjectLegalType)customer.ContactData.LegalTypeID == SubjectLegalType.Freelance)
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_VATNUMBER_CHANGED_CHANGED);


            // Verifica la validità del  tipo giuridico
            if (originalCustomer.ContactData.SubjectLegalTypeID != customer.ContactData.LegalTypeID)
            {
                if (originalCustomer.ContactData.SubjectLegalTypeID == (int)DTO.Enums.SubjectLegalType.Company_Business ||
                customer.ContactData.LegalTypeID == (int)DTO.Enums.SubjectLegalType.IndividualBusiness)
                {
                    return;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_LEGAL_TYPE_INVALID);
                }

            }
        }

        private static SubjectLegalType[] _requiredFiscalCodeForForeignSubjectLegalType = new [] {SubjectLegalType.Individual, SubjectLegalType.No_Profit_Organization, SubjectLegalType.Other };
        private bool IsItalianUser(string countryCode) => !string.IsNullOrWhiteSpace(countryCode) && countryCode.ToUpper() == "IT";

        private bool IsFiscalCodeRequired(string countryCode) => IsItalianUser(countryCode);


        /// <summary>
        /// Metodo per validare il tipo di cliente "Individual" or "Freelance"
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalFiscalCode"></param>
        /// <param name="originalVatNumber"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidateCertified(DTO.ModifiedCustomer customer, string originalFiscalCode, string originalVatNumber)
        {
            // Esegue le validazioni specifiche per il tipo "Individual" sul Codice fiscale
            if (CustomerFiscalCodeChangedAndCertified(customer, originalFiscalCode))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FISCALCODE_CHANGED_ASSOCIATED_CERTIFIEDSERVICES);
            // Esegue le validazioni specifiche per il tipo "Individual" sulla P.Iva
            if (CustomerVatNumberChangedAndCertified(customer, originalVatNumber))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_VATNUMBER_CHANGED_ASSOCIATED_CERTIFIEDSERVICES);
        }

        /// <summary>
        /// Metodo per determinare se le informazioni del cliente sono state modificate e sono certificate
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalFiscalCode"></param>
        /// <returns></returns>
        internal bool CustomerFiscalCodeChangedAndCertified(DTO.ModifiedCustomer customer, string originalFiscalCode)
        {
            var certifiedServices = GetCustomerCertifiedServices().Body;
            return (originalFiscalCode != customer.ContactData.FiscalCode) &&
                   (certifiedServices.HasSpid ||
                    certifiedServices.HasDigitalSignature ||
                    certifiedServices.HasFatturazionePa ||
                    certifiedServices.HasPecPlus);
        }
        /// <summary>
        /// Metodo per determinare se le informazioni del cliente sono state modificate e sono certificate
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalVatNumber"></param>
        /// <returns></returns>
        internal bool CustomerVatNumberChangedAndCertified(DTO.ModifiedCustomer customer, string originalVatNumber)
        {
            var certifiedServices = GetCustomerCertifiedServices().Body;
            return (originalVatNumber != customer.ContactData.VatNumber) &&
                   (certifiedServices.HasSpid ||
                    certifiedServices.HasDigitalSignature ||
                    certifiedServices.HasFatturazionePa ||
                    certifiedServices.HasPecPlus);
        }

        /// <summary>
        /// Metodo per ottenere il cliente originale dal servizio di interfaccia
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        internal ReadModel.CustomerInfo GetOriginalCustomer(DTO.ModifiedCustomer customer)
        {
            var custInterface = new CUST_ReadModelInterface(_userContext);
            return custInterface.GetCustomer(null, customer.CustomerCode);
        }

        /// <summary>
        /// Metodo per validare il tipo di cliente "Company Business","Individual Business" e "Other"
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomer"></param>
        internal void ValidateBusinesseOther(DTO.ModifiedCustomer customer, CustomerInfo originalCustomer)
        {
            // Esegue le validazioni specifiche per il tipo "Company Business"
            ValidateFiscalCodeCertifiedServices(customer, originalCustomer.ContactData.FiscalCode, originalCustomer.ContactData.VatNumber1);
            ValidateVatNumberCertifiedServices(customer, originalCustomer.ContactData.FiscalCode, originalCustomer.ContactData.VatNumber1);
            ValidateBusinessName(customer.ContactData.BusinessName, originalCustomer.ContactData.BusinessName, customer.IsChkLegalEntity);
        }

        /// <summary>
        /// Metodo per validare il nome dell'azienda per il tipo "Company Business","Individual Business" e "Other"
        /// </summary>
        /// <param name="businessName"></param>
        /// <param name="originalBusinessName"></param>
        /// <param name="isChkLegalEntity"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidateBusinessName(string businessName, string originalBusinessName, bool isChkLegalEntity)
        {
            if (string.IsNullOrWhiteSpace(businessName))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_BUSINESS_NAME_ABSENT);

            var certifiedServices = GetCustomerCertifiedServices().Body;
            if (!isChkLegalEntity && businessName != originalBusinessName)
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_CompanyName_CHANGED_FLAG);
            if ((originalBusinessName != businessName) &&
                (certifiedServices.HasSpid || certifiedServices.HasPecAAA))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_CompanyName_CHANGED_ASSOCIATED_CERTIFIEDSERVICES);
        }

        /// <summary>
        /// Metodo per validare la Partita IVA
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalVatNumber"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidateVatNumber(DTO.ModifiedCustomer customer, string originalVatNumber)
        {
            if (customer.ContactData.VatNumber != originalVatNumber && (string.IsNullOrEmpty(customer.ContactData.VatNumber) || !IsVatNumberValid(customer.ContactData.VatNumber,
                                   customer.ContactData.CountryCode, true)))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_VATNUMBER_INVALID);
        }

        /// <summary>
        /// Metodo per validare codice fiscale e servizi certificati
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomerFiscalCode"></param>
        /// <param name="originalCustomerVatNumber"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidateFiscalCodeCertifiedServices(DTO.ModifiedCustomer customer, string originalCustomerFiscalCode, string originalCustomerVatNumber)
        {
            var certifiedServices = GetCustomerCertifiedServices().Body;
            var dataValidazioneFiscale = GetDataValidazioneFiscale(originalCustomerFiscalCode, originalCustomerVatNumber);

            if ((originalCustomerFiscalCode != customer.ContactData.FiscalCode) &&
                (certifiedServices.HasSpid ||
                 certifiedServices.HasDigitalSignature ||
                 certifiedServices.HasFatturazionePa ||
                 dataValidazioneFiscale != null))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_FISCALCODE_CHANGED_ASSOCIATED_CERTIFIEDSERVICES_VALIDATIONDATE);
        }

        /// <summary>
        /// Metodo per validare P.Iva e servizi certificati
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomerFiscalCode"></param>
        /// <param name="originalCustomeVatNumber"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidateVatNumberCertifiedServices(Business.DTO.ModifiedCustomer customer, string originalCustomerFiscalCode, string originalCustomeVatNumber)
        {
            ValidateVatNumber(customer, originalCustomeVatNumber);
            var certifiedServices = GetCustomerCertifiedServices().Body;
            var dataValidazioneFiscale = GetDataValidazioneFiscale(originalCustomerFiscalCode, originalCustomeVatNumber);

            if ((originalCustomeVatNumber != customer.ContactData.VatNumber) &&
                (certifiedServices.HasSpid ||
                 certifiedServices.HasDigitalSignature ||
                 certifiedServices.HasFatturazionePa ||
                 certifiedServices.HasPecPlus ||
                  dataValidazioneFiscale != null))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_VATNUMBER_CHANGED_ASSOCIATED_CERTIFIEDSERVICES_VALIDATIONDATE);
        }

        /// <summary>
        /// Metodo per validare Nome e servizi certificati
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="originalCustomerName"></param>
        /// <param name="originaleCustomerSurname"></param>
        /// <exception cref="WorkflowOperationException"></exception>
        internal void ValidatNameSurnameCertifiedServices(DTO.ModifiedCustomer customer, string originalCustomerName, string originaleCustomerSurname)
        {
            var certifiedServices = GetCustomerCertifiedServices().Body;
            // var dataValidazioneFiscale = GetDataValidazioneFiscale(customer.ContactData.FiscalCode, customer.ContactData.VatNumber);

            if ((originalCustomerName != customer.ContactData.FirstName || originaleCustomerSurname != customer.ContactData.LastName) &&
                (certifiedServices.HasSpid ||
                 certifiedServices.HasDigitalSignature ||
                (certifiedServices.HasPecPlus
                 && certifiedServices.IdTipoFlussoRiconoscimento.HasValue
                 && certifiedServices.IdTipoFlussoRiconoscimento == 2)))
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CCA_Name_CHANGED_ASSOCIATED_CERTIFIEDSERVICES);
        }

        /// <summary>
        /// metodo per verificare il codice ficale
        /// </summary>
        /// <param name="fiscalCode"></param>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <param name="countryCode"></param>
        /// <param name="subjectLegalType"></param>
        /// <param name="checkExistence"></param>
        /// <param name="controller"></param>
        /// <param name="noName"></param>
        /// <returns></returns>
        public bool IsFiscalCodeValid(string fiscalCode, string name, string surname, string countryCode, int subjectLegalType, bool? checkExistence, ApiControllerBase controller, bool noName = false)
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
                    NoName = string.IsNullOrWhiteSpace(name) || noName
                };
                var validator = new FiscalCodeValidator(controller);
                validator.Validate(fiscalCodeValidationData);
                return true;
            }
            catch (WorkflowOperationException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// metodo per verificare la P.Iva
        /// </summary>
        /// <param name="vatNumber"></param>
        /// <param name="countryCode"></param>
        /// <param name="checkExistence"></param>
        /// <returns></returns>
        public bool IsVatNumberValid(string vatNumber, string countryCode, bool? checkExistence)
        {
            var technorailReadModel = new TECHNO_CUST_ReadModelInterface(_userContext);
            try
            {
                if (!FiscalValidator.IsVatValid(vatNumber, countryCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_INVALID_VAT_FORMAT);

                if (checkExistence.HasValue && checkExistence.Value && technorailReadModel.ExistsVatNumber(vatNumber, countryCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_VAT_EXISTS);

                return true;
            }
            catch (WorkflowOperationException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}