using Aruba.Business.DTO.Enums;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    internal class CustomerValidatorHelper
    {
        private ApiControllerBase Controller;

        public CustomerValidatorHelper(ApiControllerBase controller)
        {
            Controller = controller;
        }

        public void ExistsVatNumber(string vatNumber, string countryCode)
        {
            if (!string.IsNullOrWhiteSpace(vatNumber))
            {
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
                if (technoCustreadModelInterface.ExistsVatNumber(vatNumber, countryCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS);
            }
        }

        public DatiAnagrafici MapCustomerToDatiAnagrafici(DTO.CustomerInternal customer)
        {
            var contactData = customer.ContactData;
            var customerTypeID = customer.ContactData.SubjectLegalTypeID;
            string lastName = contactData.BusinessName;
            if (customerTypeID == (int)SubjectLegalType.Freelance || customerTypeID == (int)SubjectLegalType.Individual)
            {
                lastName = contactData.LastName;
            }
            var datiAnagrafici = new DatiAnagrafici()
            {
                CAP = contactData.ZipCode,
                Cell = contactData.MobilePhoneNumber.ToString(),
                CodComuneNascita_CHK = contactData.BirthCityCode,
                CodFiscale = contactData.FiscalCode,
                Cognome_RagSoc = lastName,
                Comune = contactData.City,
                DataNascita_CHK = contactData.BirthDate,
                EMail = contactData.Email,
                EmailPassword = "", // ignored
                EmailSecondaria = contactData.SecondaryEmail,
                FAX = contactData.FaxNumber.ToString(),
                IDTipoUtenteAnagrafica = customerTypeID,
                Indirizzo = contactData.StreetAddress,
                IsAzienda = customerTypeID != (int)SubjectLegalType.Individual,
                IsItaliano = (contactData.CountryCode == "Italy" || contactData.CountryCode == "Italia" || contactData.CountryCode == "IT"),
                //IsStranieroResidenteInItalia = (contactData.CoutryCode == "Italy" || contactData.CoutryCode == "Italia" || contactData.CoutryCode == "IT")
                //    && !(contactData.BirthCountryCode == "Italy" || contactData.BirthCountryCode == "Italia" || contactData.BirthCountryCode == "IT"),
                IsStranieroResidenteInItalia = false,
                Nome = contactData.FirstName,
                PIVA = contactData.VatNumber1,
                Provincia = contactData.ProvinceCode,
                Sesso_CHK = contactData.Gender != null ? contactData.Gender.ToString() : null,
                Stato = contactData.CountryCode,
                Telefono = contactData.PhoneNumber.ToString(),
                UserName = null,
                UserPwd = null
            };

            if ((contactData.CountryCode == "Italy" || contactData.CountryCode == "Italia" || contactData.CountryCode == "IT")
                && !(contactData.BirthCountryCode == "Italy" || contactData.BirthCountryCode == "Italia" || contactData.BirthCountryCode == "IT"))
            {
                datiAnagrafici.CodComuneNascita_CHK = FindContryCodeEx(contactData.BirthCountryCode);
            }

            return datiAnagrafici;
        }

        public AnagraficaDatiAggiuntivi MapCustomerToAdditionalData(DTO.CustomerContactData contactData, int? customerTypeID)
        {
            var anagraficaDatiAggiuntivi = new AnagraficaDatiAggiuntivi
            {
                DataNascita = contactData.BirthDate,
                DataRilascioDocumento = contactData.IdentificationDocumentValidFromDate.GetValueOrDefault(),
                Email = contactData.SecondaryEmail,
                EmailCertificata = contactData.CertifiedEmail,
                EnteRilascioDocumento = contactData.IdentificationDocumentCertificationAuthority,
                IDAnagraficaDocumenti = contactData.DocumentTypeID,
                NumeroDocumento = contactData.IdentificationDocumentNumber,
                StatoNascita = contactData.BirthCountryCode,
                Sesso = contactData.Gender,
                Skype = contactData.Skype,
                Facebook = contactData.Facebook,
                Twitter = contactData.Twitter,
                ComuneNascita = contactData.BirthCity,
                ProvinciaNascita = contactData.BirthProvince
            };
            if (customerTypeID == (int)SubjectLegalType.IndividualBusiness)
            {
                anagraficaDatiAggiuntivi.Cognome = contactData.LastName;
            }

            return anagraficaDatiAggiuntivi;
        }

        public DatiAnagrafici MapAnagraficaServiceToDatiAnagrafici(
            ServiceReferences.AnagraficaService.Anagrafica anagrafica)
        {
            return new DatiAnagrafici
            {
                CAP = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodFiscale = anagrafica.CodiceFiscale,
                Cognome_RagSoc = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                EMail = anagrafica.Email,
                EmailPassword = anagrafica.Password,
                FAX = anagrafica.Fax,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                PIVA = anagrafica.PartitaIva,
                Provincia = anagrafica.Provincia,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Telefono,
                UserName = anagrafica.UserName,
                UserPwd = anagrafica.UserPass
            };
        }

        public DatiAnagrafici MapAnagraficaServiceToDatiAnagrafici(
            DTO.Anagrafica anagrafica)
        {
            return new DatiAnagrafici
            {
                CAP = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodFiscale = anagrafica.CodiceFiscale,
                Cognome_RagSoc = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                EMail = anagrafica.Email,
                EmailPassword = anagrafica.Password,
                FAX = anagrafica.Fax,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                PIVA = anagrafica.PartitaIva,
                Provincia = anagrafica.Provincia,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Telefono,
                UserName = anagrafica.UserName,
                UserPwd = anagrafica.UserPass,
                IsAzienda = anagrafica.FlagAzPr ?? false
            };
        }

        public void CheckDataOldArch(DatiAnagrafici anagrafica, bool ignoreFiscalCodeAndVatNumberValidation, bool ignoreFiscalCodeAndVatNumberExistsValidation)
        {
            try
            {
                var serviceManager = new ServiceManager();
                var service = serviceManager.GetAnagraficaService();
                var response = service.CheckDataExtended(anagrafica, false, ignoreFiscalCodeAndVatNumberValidation, ignoreFiscalCodeAndVatNumberExistsValidation);
                if (!response.isValid)
                {
                    // Every time this code runs a kitten dies, but there's no other way
                    if (response.message.Contains(ConfigurationManager.AppSettings["FiscalCodeMessage"]))
                    {
                        if (anagrafica.IsItaliano)
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS);
                        else
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_DOCUMENTNUMBER_ALREADY_EXISTS);
                    }
                    else if (response.message.Contains(ConfigurationManager.AppSettings["VatNumberMessage"]))
                    {
                        if (anagrafica.IsItaliano)
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS);
                        else
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS);
                    }
                    else
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_NOT_VALID.AddPar(response.message, String.Join(", ", response.campiNonValidi)));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckContractsPutCustomer(DTO.CustomerInternal body)
        {
            if (body.GdprParameters != null && body.GdprParameters.GdprContractsRequestParameters != null)
            {
                //if((int)body.GdprParameters.GdprContractsRequestParameters.SubjectLegalType != body.ContactData.SubjectLegalTypeID)
                //{
                //    throw new WorkflowOperationException(MessageCodesOrder.VLD_INVALID_CONTRACT_SIGNATURES);
                //}

                LEGL_ReadModelInterface _leglReadModel;
                _leglReadModel = new LEGL_ReadModelInterface(Controller.UserContext);
                var requestParams = body.GdprParameters.GdprContractsRequestParameters;
                var gdprContracts = _leglReadModel.GetGdprLegalContractsForCustomer(requestParams.LanguageIsoCode, requestParams.ServiceCode, Controller.UserContext.IDLoginTechnorail.Value, body.CustomerCode);

                CheckContracts(body.GdprParameters, gdprContracts);
            }
        }

        public void CheckContractsPostCustomer(DTO.CustomerInternal body)
        {
            if (body.GdprParameters == null ||
                body.GdprParameters.GdprContractsRequestParameters == null ||
                (int)body.GdprParameters.GdprContractsRequestParameters.SubjectLegalType != body.ContactData.SubjectLegalTypeID)
            {
                throw new WorkflowOperationException(MessageCodesOrder.VLD_INVALID_CONTRACT_SIGNATURES);
            }

            LEGL_ReadModelInterface _leglReadModel;
            _leglReadModel = new LEGL_ReadModelInterface(Controller.UserContext);
            var requestParams = body.GdprParameters.GdprContractsRequestParameters;
            var gdprContracts = _leglReadModel.GetGdprLegalContracts(requestParams.LanguageIsoCode, requestParams.ServiceCode, requestParams.SubjectLegalType, requestParams.CountryCode);

            CheckContracts(body.GdprParameters, gdprContracts);
        }

        public void CheckContracts(DTO.GdprParameters parameters, List<ReadModel.GdprContractSignature> gdprContracts)
        {
            foreach (var gdprContract in gdprContracts)
            {
                if (!parameters.GdprContractSignatures.Any(c => c.ContractId == gdprContract.ContractId &&
                                                                         c.ContractTypeCode == gdprContract.ContractTypeCode &&
                                                         (!gdprContract.IsMandatory || (gdprContract.IsMandatory && c.IsSigned))))
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_SIGNATURE_CONTRACT_MISSING);
                }
            }
        }

        public void CheckBlackList(DTO.CustomerInternal body)
        {
            var readModel = new CUST_ReadModelInterface(Controller.UserContext);

            if (body.ContactData != null)
            {
                //Check Phone
                if (body.ContactData.PhoneNumber != null && !string.IsNullOrWhiteSpace(body.ContactData.PhoneNumber.Number))
                {
                    var phoneNumber = string.Format("{0} {1}", body.ContactData.PhoneNumber.Prefix, body.ContactData.PhoneNumber.Number);
                    var result = readModel.GetBlacklistCheckItem(phoneNumber, 1);
                    if (!result.Allowed)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_PHONENUMBER_IN_BLACKLIST.AddPar(phoneNumber));
                    }
                }

                //Check Mobile Phone
                if (body.ContactData.MobilePhoneNumber != null && !string.IsNullOrWhiteSpace(body.ContactData.MobilePhoneNumber.Number))
                {
                    var mobilePhoneNumber = string.Format("{0} {1}", body.ContactData.MobilePhoneNumber.Prefix, body.ContactData.MobilePhoneNumber.Number);
                    var result = readModel.GetBlacklistCheckItem(mobilePhoneNumber, 1);
                    if (!result.Allowed)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_MOBILEPHONENUMBER_IN_BLACKLIST.AddPar(mobilePhoneNumber));
                    }
                }

                //Check Fax
                if (body.ContactData.FaxNumber != null && !string.IsNullOrWhiteSpace(body.ContactData.FaxNumber.Number))
                {
                    var faxNumber = string.Format("{0} {1}", body.ContactData.FaxNumber.Prefix, body.ContactData.FaxNumber.Number);
                    var result = readModel.GetBlacklistCheckItem(faxNumber, 1);
                    if (!result.Allowed)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_FAXNUMBER_IN_BLACKLIST.AddPar(faxNumber));
                    }
                }

                //Check Email
                if (body.ContactData.Email != null)
                {
                    var email = body.ContactData.Email;
                    var result = readModel.GetBlacklistCheckItem(email, 2);
                    if (!result.Allowed)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_IN_BLACKLIST.AddPar(email));
                    }
                }
            }
        }

        public void IsCustomerExisting(int? subjectLegalTypeID, string brandCode, string fiscalCode, string VAT, string countryCode, string customerCode)
        {
            try
            {
                var readModel = new CUST_ReadModelInterface(Controller.UserContext);
                var result = readModel.IsCustomerExisting(subjectLegalTypeID, brandCode, fiscalCode, VAT, countryCode, customerCode);

                if (result)
                {
                    switch (subjectLegalTypeID)
                    {
                        case (int)SubjectLegalType.Individual:
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS);
                        case (int)SubjectLegalType.Freelance:
                        case (int)SubjectLegalType.Company_Business:
                        case (int)SubjectLegalType.Other:
                        case (int)SubjectLegalType.IndividualBusiness:
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS);
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckDataNewArch(DTO.CustomerInternal customer, bool ignoreFiscalCodeAndVatNumberValidation)
        {
            try
            {
                if (!ignoreFiscalCodeAndVatNumberValidation)
                {
                    var apiRequest = Controller.Helper.GetApiRequest();
                    IsCustomerExisting(customer.ContactData.SubjectLegalTypeID, customer.BrandCode, customer.ContactData.FiscalCode, customer.ContactData.VatNumber1, customer.ContactData.CountryCode, customer.CustomerCode);
                }

                // Every time this code runs a kitten dies, but there's no other way
                //if (response.message.Contains(ConfigurationManager.AppSettings["FiscalCodeMessage"]))
                //{
                //    if (anagrafica.IsItaliano)
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS);
                //    else
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_DOCUMENTNUMBER_ALREADY_EXISTS);
                //}
                //else if (response.message.Contains(ConfigurationManager.AppSettings["VatNumberMessage"]))
                //{
                //    if (anagrafica.IsItaliano)
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS);
                //    else
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS);
                //}
                //else
                //    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_NOT_VALID.AddPar(response.message, String.Join(", ", response.campiNonValidi)));
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckData(DTO.ImportedCustomerInternal customer, bool ignoreFiscalCodeAndVatNumberValidation)
        {
            try
            {
                if (!ignoreFiscalCodeAndVatNumberValidation)
                {
                    var apiRequest = Controller.Helper.GetApiRequest();
                    var readModel = new CUST_ReadModelInterface(Controller.UserContext);
                    var result = readModel.IsCustomerExisting(customer.ContactData.SubjectLegalTypeID, customer.BrandCode, customer.ContactData.FiscalCode, customer.ContactData.VatNumber1, customer.ContactData.CountryCode, customer.CustomerCode);

                    if (result)
                    {
                        switch (customer.ContactData.SubjectLegalTypeID)
                        {
                            case (int)SubjectLegalType.Individual:
                                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS);

                            case (int)SubjectLegalType.Freelance:
                            case (int)SubjectLegalType.Company_Business:
                            case (int)SubjectLegalType.Other:
                            case (int)SubjectLegalType.IndividualBusiness:
                                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS);
                        }
                    }
                }

                // Every time this code runs a kitten dies, but there's no other way
                //if (response.message.Contains(ConfigurationManager.AppSettings["FiscalCodeMessage"]))
                //{
                //    if (anagrafica.IsItaliano)
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS);
                //    else
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_DOCUMENTNUMBER_ALREADY_EXISTS);
                //}
                //else if (response.message.Contains(ConfigurationManager.AppSettings["VatNumberMessage"]))
                //{
                //    if (anagrafica.IsItaliano)
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS);
                //    else
                //        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS);
                //}
                //else
                //    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_NOT_VALID.AddPar(response.message, String.Join(", ", response.campiNonValidi)));
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void OverwriteCustomerNonEditableData(DTO.CustomerInternal customer, ReadModel.AnagraficaExtended anagraficaExtended)
        {
            var oldAnagrafica = anagraficaExtended.Anagrafica;
            var oldDatiAggiuntivi = anagraficaExtended.DatiAggiuntivi;

            if (oldDatiAggiuntivi == null)
                oldDatiAggiuntivi = CustomerOperations.CreateFakeCustomerAdditionalData();

            customer.ContactData.CountryCode = oldAnagrafica.Stato;

            if (!customer.UpdateNotEditableFields && !string.IsNullOrWhiteSpace(oldAnagrafica.CodiceFiscale) && oldAnagrafica.Stato == "IT")
            {
                customer.ContactData.FiscalCode = oldAnagrafica.CodiceFiscale;
            }

            //customer.ContactData.FiscalCode = oldAnagrafica.CodiceFiscale;
            //customer.ContactData.VatNumber1 = oldAnagrafica.PartitaIva;
            customer.ContactData.BirthCity = oldDatiAggiuntivi.ComuneNascita;
            customer.ContactData.BirthCityCode = FindCityCode(oldDatiAggiuntivi.ComuneNascita);
            customer.ContactData.BirthCountryCode = oldDatiAggiuntivi.StatoNascita;
            customer.ContactData.BirthDate = oldDatiAggiuntivi.DataNascita;
            customer.ContactData.BirthProvinceCode = oldDatiAggiuntivi.ProvinciaNascita;
        }

        public void SetDatiAnagrificiNonEditableData(DatiAnagrafici datiAnagrifici, ReadModel.AnagraficaExtended anagraficaExtended)
        {
            var oldAnagrafica = anagraficaExtended.Anagrafica;
            var oldDatiAggiuntivi = anagraficaExtended.DatiAggiuntivi;

            //datiAnagrifici.CodFiscale = oldAnagrafica.CodiceFiscale;

            if (!string.IsNullOrWhiteSpace(oldAnagrafica.CodiceFiscale) && oldAnagrafica.Stato == "IT")
            {
                datiAnagrifici.CodFiscale = oldAnagrafica.CodiceFiscale;
            }

            datiAnagrifici.Cognome_RagSoc = oldAnagrafica.CognomeRs;
            datiAnagrifici.Nome = oldAnagrafica.Nome;
            datiAnagrifici.PIVA = oldAnagrafica.PartitaIva;
            //datiAnagrifici.IDTipoUtenteAnagrafica = oldAnagrafica.IDTipoUtenteAnagrafica;
            //if (oldAnagrafica.IDTipoUtenteAnagrafica != null)
            //{
            //    datiAnagrifici.IsAzienda = ((SubjectLegalType)oldAnagrafica.IDTipoUtenteAnagrafica).IsAzienda();
            //}
            //else
            //{
            //    datiAnagrifici.IsAzienda = true;
            //}
        }

        public string FindCityCode(string city)
        {
            var apiRequest = Controller.Helper.GetApiRequest();
            var readModel = new CUST_ReadModelInterface(Controller.UserContext);
            var cityItem = readModel.GetCityByName(city);
            if (cityItem != null)
                return cityItem.Code;
            else
                return city;
        }

        public string FindContryCodeEx(string countryCode)
        {
            var apiRequest = Controller.Helper.GetApiRequest();
            var readModel = new CUST_ReadModelInterface(Controller.UserContext);
            return readModel.GetCountries(countryCode, false).Select(x => x.ITFCCode).FirstOrDefault();
        }

        public void CheckPutData(DTO.CustomerInternal customer, out int? customerTypeID)
        {
            try
            {
                var readModel = new CUST_ReadModelInterface(Controller.UserContext);
                // OLD ARCH!!!
                var customerId = customer.CustomerCode.ToInt(); //readModel.GetCustomerIdByCode(customer.CustomerCode);

                var oldAnagraficaExtended = readModel.GetAnagraficaExtendedByIDAnagrafica(customerId);
                if (oldAnagraficaExtended == null)
                {
                    throw new InvalidOperationException(String.Format("Cannot retrieve customer data for customer with ID: {0}", customerId));
                }

                // HACK
                // Set previous values
                OverwriteCustomerNonEditableData(customer, oldAnagraficaExtended);

                var anagrafica = MapCustomerToDatiAnagrafici(customer);
                SetDatiAnagrificiNonEditableData(anagrafica, oldAnagraficaExtended);

                // part of HACK
                customerTypeID = anagrafica.IDTipoUtenteAnagrafica;

                CheckDataOldArch(anagrafica, true, true);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckPostDataOldArch(DTO.CustomerInternal customer)
        {
            var anagrafica = MapCustomerToDatiAnagrafici(customer);
            var additionaData = MapCustomerToAdditionalData(customer.ContactData, customer.ContactData.SubjectLegalTypeID);

            try
            {
                //Check if customer have flag FreeVat value and if he can have
                if (customer.IsFreeVat.HasValue)
                {
                    var custReadModelInterface = new CUST_ReadModelInterface(Controller.UserContext);
                    var isInEU = custReadModelInterface.IsCountryInEU(customer.ContactData.CountryCode);
                    if ((isInEU.HasValue && !isInEU.Value) || customer.ContactData.CountryCode == "IT")
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_CANT_HAVE_FREEVAT_FLAG.AddPar(isInEU.Value, customer.ContactData.CountryCode));
                    }
                }


                CheckFiscalCodeOldArch(anagrafica, customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ? additionaData.Cognome : null);
                if (
                    (
                        customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                        customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                    )
                    && customer.LegaleRepresentative != null)
                {
                    var legalRepresentativeCustomer = new DTO.CustomerInternal()
                    {
                        //CustomerTypeID = 1,
                        ContactData = customer.LegaleRepresentative
                    };
                    var legalRepresentativeAnagrafica = MapCustomerToDatiAnagrafici(legalRepresentativeCustomer);
                    CheckFiscalCodeOldArch(legalRepresentativeAnagrafica);
                    // We allow the fiscal code to exist already
                    CheckDataOldArch(legalRepresentativeAnagrafica, true, true);
                }
                CheckDataOldArch(anagrafica, true, false);

                //Check VatNumber and log if not valid not blocking validation
                //if (!string.IsNullOrWhiteSpace(customer.ContactData.CoutryCode) && !string.IsNullOrWhiteSpace(customer.ContactData.VatNumber1))
                //{
                //    var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
                //    var technoCustModelInterface = new TECHNO_CUST_ModelInterface(Controller.UserContext);

                //    technoCustReadModelInterface.ValidateVatNumberVIES(customer.ContactData.CoutryCode, customer.ContactData.VatNumber1);
                //}
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckPostDataNewArch(DTO.CustomerInternal customer)
        {
            try
            {
                CheckFiscalCodeNewArch(customer);
                if (
                        (
                            customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                            customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                         )
                    && customer.LegaleRepresentative != null)
                {
                    var legalRepresentativeCustomer = new DTO.CustomerInternal()
                    {
                        //CustomerTypeID = 1,
                        ContactData = customer.LegaleRepresentative
                    };

                    CheckFiscalCodeNewArch(legalRepresentativeCustomer);
                    // We allow the fiscal code to exist already
                    CheckDataNewArch(legalRepresentativeCustomer, true);
                }
                CheckDataNewArch(customer, false);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckPostData(DTO.ImportedCustomerInternal customer)
        {
            try
            {
                //Controllo formato Username
                CheckImportedUsernameFormat(customer);

                //Controllo esistenza username
                CheckImportedUserExistence(customer);

                CheckFiscalCode(customer);
                if (
                        (
                            customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                            customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                        )
                        && customer.LegaleRepresentative != null)
                {
                    var legalRepresentativeCustomer = new DTO.ImportedCustomerInternal()
                    {
                        //CustomerTypeID = 1,
                        ContactData = customer.LegaleRepresentative
                    };

                    CheckFiscalCode(legalRepresentativeCustomer);
                    // We allow the fiscal code to exist already
                    CheckData(legalRepresentativeCustomer, true);
                }
                CheckData(customer, false);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckPutDataNewArch(DTO.CustomerInternal customer)
        {
            try
            {
                if (
                        (
                            customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                            customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                         )
                  && customer.LegaleRepresentative != null)
                {
                    var legalRepresentativeCustomer = new DTO.CustomerInternal()
                    {
                        //CustomerTypeID = 1,
                        ContactData = customer.LegaleRepresentative
                    };

                    CheckFiscalCodeNewArch(legalRepresentativeCustomer);
                    // We allow the fiscal code to exist already
                    CheckDataNewArch(legalRepresentativeCustomer, true);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }

        public void CheckFiscalCodeOldArch(DatiAnagrafici anagrafica, string lastNameOverride = null)
        {
            //if (!anagrafica.IsAzienda ||
            //    (anagrafica.IsAzienda == true
            //        && !string.IsNullOrEmpty(anagrafica.CodFiscale)
            //        && anagrafica.CodFiscale.Length == 16
            //        && !string.IsNullOrEmpty(anagrafica.Nome)))
            //{
            //    if (anagrafica.IsItaliano)
            //    {
            //        string cfCalcolato = CalcCodiceFiscale(lastNameOverride ?? anagrafica.Cognome_RagSoc, anagrafica.Nome, anagrafica.Sesso_CHK, anagrafica.DataNascita_CHK.Value, anagrafica.CodComuneNascita_CHK).ToUpper();
            //        if (cfCalcolato != anagrafica.CodFiscale)
            //        {
            //            //Controllo x OMOCODIA
            //            string cfOmoCodico = ConvertAllCodiceFiscaleXOmocodia(anagrafica.CodFiscale);

            //            if (cfCalcolato != cfOmoCodico)
            //            {
            //                ////check for incorrect birth data
            //                //if ((cfCalcolato.Substring(6, 5) != anagrafica.CodFiscale.Substring(6, 5)) || (cfCalcolato.Substring(12, 4) != anagrafica.CodFiscale.Substring(12, 4)))
            //                //    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_INVALID_BIRTH_DATA);

            //                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_FISCALCODE_NOT_VALID, "Fiscal code calculated: " + cfCalcolato + " controlled:" + anagrafica.CodFiscale);

            //            }
            //        }

            //    }
            //}
        }

        public void CheckFiscalCodeNewArch(DTO.CustomerInternal customer)
        {
            if (customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Company_Business &&
                customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Other)
            {
                if (customer.ContactData.BirthCountryCode == "IT")
                {
                    string cfCalcolato = CalcCodiceFiscale(customer.ContactData.LastName, customer.ContactData.FirstName, customer.ContactData.Gender.ToString(), customer.ContactData.BirthDate, customer.ContactData.BirthCityCode).ToUpper();
                    if (cfCalcolato != customer.ContactData.FiscalCode)
                    {
                        //Controllo x OMOCODIA
                        string cfOmoCodico = ConvertAllCodiceFiscaleXOmocodia(customer.ContactData.FiscalCode);

                        if (cfCalcolato != cfOmoCodico)
                        {
                            ////check for incorrect birth data
                            //if ((cfCalcolato.Substring(6, 5) != anagrafica.CodFiscale.Substring(6, 5)) || (cfCalcolato.Substring(12, 4) != anagrafica.CodFiscale.Substring(12, 4)))
                            //    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_INVALID_BIRTH_DATA);

                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_FISCALCODE_NOT_VALID, "Fiscal code calculated: " + cfCalcolato + " controlled:" + customer.ContactData.FiscalCode);
                        }
                    }
                }
            }
        }

        public void CheckFiscalCode(DTO.ImportedCustomerInternal importedCustomer)
        {
            if (importedCustomer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Company_Business &&
                importedCustomer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Other
                )
            {
                if (importedCustomer.ContactData.CountryCode == "IT")
                {
                    string cfCalcolato = CalcCodiceFiscale(importedCustomer.ContactData.LastName, importedCustomer.ContactData.FirstName, importedCustomer.ContactData.Gender.ToString(), importedCustomer.ContactData.BirthDate, importedCustomer.ContactData.BirthCityCode).ToUpper();
                    if (cfCalcolato != importedCustomer.ContactData.FiscalCode)
                    {
                        //Controllo x OMOCODIA
                        string cfOmoCodico = ConvertAllCodiceFiscaleXOmocodia(importedCustomer.ContactData.FiscalCode);

                        if (cfCalcolato != cfOmoCodico)
                        {
                            ////check for incorrect birth data
                            //if ((cfCalcolato.Substring(6, 5) != anagrafica.CodFiscale.Substring(6, 5)) || (cfCalcolato.Substring(12, 4) != anagrafica.CodFiscale.Substring(12, 4)))
                            //    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_INVALID_BIRTH_DATA);

                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_FISCALCODE_NOT_VALID, "Fiscal code calculated: " + cfCalcolato + " controlled:" + importedCustomer.ContactData.FiscalCode);
                        }
                    }
                }
            }
        }

        public void CheckImportedUsernameFormat(DTO.ImportedCustomerInternal importedCustomer)
        {
            switch (Controller.UserContext.CompanyID)
            {
                case 4:
                    var reg = new Regex(@"^[Nn][0-9]{5}");
                    if (!reg.IsMatch(importedCustomer.ExternalUsername) || importedCustomer.ExternalUsername.Length != 6)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_IMPORTED_USERNAME_NOT_VALID.AddPar(importedCustomer.ExternalUsername));
                    }
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANYID_NOT_VALID);
            }
        }

        public void CheckImportedUserExistence(DTO.ImportedCustomerInternal importedCustomer)
        {
            var model = new AUTH_ReadModelInterface(Controller.UserContext);

            if (model.IsUserExisting(importedCustomer.ExternalUsername))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_IMPORTED_ALREADY_EXISTING.AddPar(importedCustomer.ExternalUsername));
            }
        }

        /// <summary>
        /// Calcolo del codice fiscale
        /// </summary>
        /// <param name="cognome">Cognome</param>
        /// <param name="nome">Nome</param>
        /// <param name="sesso">Sesso (M o F)</param>
        /// <param name="dataNascita">Data di nascita</param>
        /// <param name="comuneNascita">Comune di nascita (codice)</param>
        /// <returns></returns>
        public string CalcCodiceFiscale(string cognome, string nome, string sesso, DateTime dataNascita, string comuneNascita)
        {
            string strMeseNasc = dataNascita.Month.ToString();
            string strGiornoNasc = dataNascita.Day.ToString();
            string strAnnoNasc = dataNascita.Year.ToString();

            if (strGiornoNasc.Length == 1)
                strGiornoNasc = "0" + strGiornoNasc;

            string strCodFis = CUST_ReadModelInterface.GetNameSurnameFiscalCodePart(nome, cognome);

            //
            //Anno di nascita (78)
            //

            strCodFis += strAnnoNasc.Substring(strAnnoNasc.Length - 2, 2);

            //
            //Mese di nascita(9)
            //

            strCodFis += ("ABCDEHLMPRST").Substring(Int32.Parse(strMeseNasc) - 1, 1);

            //
            //Giorno di nascita(0A)
            //
            if (sesso.ToUpper() == "F")
                strCodFis += (Int32.Parse(strGiornoNasc) + 40);
            else
                strCodFis += strGiornoNasc;

            //
            //Località di nascita (BCDE)
            //
            strCodFis += comuneNascita;

            //
            //Ultima lettera (F)
            //

            int tempNum = 0;
            int i = 0;
            int appo = 0;

            while (true)
            {
                char c = strCodFis[i];
                //I DISPARI
                appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
                if (i >= 15 || i > strCodFis.Length)
                    break;

                c = strCodFis[i];

                //I PARI
                appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
            }

            tempNum %= 26;
            strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);

            return strCodFis;
        }

        public bool IsFiscalCodeFromallyValid(string fiscalCode)
        {
            if (string.IsNullOrWhiteSpace(fiscalCode))
                return false;
            return Regex.IsMatch(fiscalCode, "^[A-Za-z]{6}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{3}[A -Za-z]{1}$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Converte il CodiceFiscale se Onocodico nel codice fiscale 'Originale'
        /// </summary>
        /// <param name="codiceFiscale">Se il CF è [xxxyyy99z00a123z] sono la sottostringa "99,00,123"</param>
        /// <returns>restituisce il vero CodiceFiscale</returns>
        public string ConvertAllCodiceFiscaleXOmocodia(string codiceFiscale)
        {
            if (!Regex.IsMatch(codiceFiscale, "^[A-Za-z]{6}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{3}[A -Za-z]{1}$", RegexOptions.IgnoreCase))
                return codiceFiscale;     //NON è Omocodiaco
            else
            {
                //PUO ESSERE OMOCODIACO:

                //Per prima cosa controllo se l'ultima cifra e corretta rispetto alle altre
                string strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                int tempNum = 0;
                int i = 0;
                int appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion Mi calcolo l'ultima cifra in base al codice fiscale ricreato

                if (strCodFis != codiceFiscale)
                    return codiceFiscale;

                //Le cifre sono sostituite da caratteri (a partire da quello più a destra) secondo la Tabella B
                //Ci sono arrivati codici fiscale da parte dei clienti per cui non era l'ultima lettera quella piu a destra quella cambiata
                Dictionary<string, string> tabellaB = new Dictionary<string, string>();
                #region inizializza Tabella B
                tabellaB.Add("L", "0");
                tabellaB.Add("M", "1");
                tabellaB.Add("N", "2");
                tabellaB.Add("P", "3");
                tabellaB.Add("Q", "4");
                tabellaB.Add("R", "5");
                tabellaB.Add("S", "6");
                tabellaB.Add("T", "7");
                tabellaB.Add("U", "8");
                tabellaB.Add("V", "9");
                #endregion inizializza Tabella B

                //Devo prendere i caratteri in posizione 6, 7, 9, 10, 12, 13 e 14
                List<int> Posomocodici = new List<int>();
                #region inizializza Tabella Pos omocodici
                Posomocodici.Add(6);
                Posomocodici.Add(7);
                Posomocodici.Add(9);
                Posomocodici.Add(10);
                Posomocodici.Add(12);
                Posomocodici.Add(13);
                Posomocodici.Add(14);
                #endregion inizializza Tabella Pos omocodici

                foreach (int Pos in Posomocodici)
                {
                    string carattere = codiceFiscale.Substring(Pos, 1);
                    if (tabellaB.ContainsKey(carattere))
                        codiceFiscale = codiceFiscale.Substring(0, Pos) + tabellaB[carattere] + codiceFiscale.Substring(Pos + 1);
                }
                strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                tempNum = 0;
                i = 0;
                appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion Mi calcolo l'ultima cifra in base al codice fiscale ricreato

                return strCodFis;
            }
        }
    }

    #region validator methods

    public class PutCustomerValidatorOldArch : ApiControllerValidatorBase<DTO.CustomerInternal>
    {
        public PutCustomerValidatorOldArch(ApiControllerBase controller)
            : base(controller)
        { }

        public int? CustomerTypeID { get; private set; }

        public override void Validate(DTO.CustomerInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CONTACT_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ContactData.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_REQUIRED);
            if (string.IsNullOrEmpty(body.CustomerCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_ID_REQUIRED);

            // HACK
            int? customerTypeID;
            var ctrl = new CustomerValidatorHelper(Controller);
            ctrl.CheckPutData(body, out customerTypeID);
            ctrl.CheckContractsPutCustomer(body);
            CustomerTypeID = customerTypeID;
        }
    }

    public class PutCustomerValidatorNewArch : ApiControllerValidatorBase<DTO.CustomerInternal>
    {
        public PutCustomerValidatorNewArch(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.CustomerInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CONTACT_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ContactData.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_REQUIRED);
            if (string.IsNullOrEmpty(body.CustomerCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_ID_REQUIRED);

            new CustomerValidatorHelper(Controller).CheckPostDataNewArch(body);
        }
    }

    public class PutCustomerValidatorCore : ApiControllerValidatorBase<DTO.CustomerInternal>
    {
        public PutCustomerValidatorCore(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.CustomerInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CONTACT_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ContactData.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_REQUIRED);
            if (string.IsNullOrEmpty(body.CustomerCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_ID_REQUIRED);

            var ctrl = new CustomerValidatorHelper(Controller);
            var anagrafica = ctrl.MapCustomerToDatiAnagrafici(body);
            ctrl.CheckDataOldArch(anagrafica, true, true);
            ctrl.CheckContractsPutCustomer(body);
        }
    }

    public class PostCustomerValidatorOldArch : ApiControllerValidatorBase<DTO.CustomerInternal>
    {
        public PostCustomerValidatorOldArch(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.CustomerInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CONTACT_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ContactData.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_REQUIRED);

            var ctrl = new CustomerValidatorHelper(Controller);
            ctrl.CheckPostDataOldArch(body);
            ctrl.CheckContractsPostCustomer(body);
            ctrl.CheckBlackList(body);
        }
    }

    public class PostCustomerValidatorNewArch : ApiControllerValidatorBase<DTO.CustomerInternal>
    {
        public PostCustomerValidatorNewArch(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.CustomerInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CONTACT_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ContactData.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_REQUIRED);
            if (body.BrandCode != null)
            {
                var apiRequest = Controller.Helper.GetApiRequest();
                var readModel = new COMM_ReadModelInterface(Controller.UserContext);
                if (!readModel.IsCompanyAndBrandMatching(body.CompanyCode, body.BrandCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_INVALID_BRAND);
            }

            var ctrl = new CustomerValidatorHelper(Controller);
            ctrl.CheckPostDataNewArch(body);
            ctrl.CheckContractsPostCustomer(body);
        }
    }

    public class PostSimpleCustomerValidatorPhonNumber : ApiControllerValidatorBase<DTO.SimpleCustomer>
    {
        public PostSimpleCustomerValidatorPhonNumber(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.SimpleCustomer body)
        {
            ValidateMobilePhoneNumber(body);

            ValidateMandatoryParameters(body);

        }

        private static void ValidateMandatoryParameters(DTO.SimpleCustomer body)
        {
            if (string.IsNullOrEmpty(body.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_ISREQUIRED);

            if (string.IsNullOrEmpty(body.Password))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_PASSWORD_DATA_ISREQUIRED);
        }

        private static void ValidateMobilePhoneNumber(DTO.SimpleCustomer body)
        {
            bool hasPrefix = body.MobilePhoneNumber.Trim()[0] == '+';

            if (body.MobilePhoneNumber.Trim().Where(x => !char.IsNumber(x) && !x.Equals('+')).Any())
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MOBILEPHONE_NUMBER_NOTDIGIT);
            }

            string digitsOnly = new String(body.MobilePhoneNumber.Trim().Where(x => char.IsNumber(x)).ToArray());

            if (digitsOnly.Length < 10 || (!hasPrefix && digitsOnly.Length > 10))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MOBILEPHONE_NUMBER_INCORRECT);
            }

            //TODO: Aggiungere controllo esistenza prefisso (numeri rimanenti levando gli ultimi 10)
            if (hasPrefix)
            {
                digitsOnly = digitsOnly.Substring(digitsOnly.Length - 10);
            }

            //Regex di controllo validità numero (nessun controllo riguardo al prefisso)
            if (!Regex.IsMatch(digitsOnly, @"\(?\d{3}\)?-? *\d{3}-? *-?\d{4}") || digitsOnly.Length < 10)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MOBILEPHONE_NUMBER_INCORRECT);
            }
        }
    }




    public class PostImportedCustomerValidator : ApiControllerValidatorBase<DTO.ImportedCustomerInternal>
    {
        public PostImportedCustomerValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ImportedCustomerInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CONTACT_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ExternalUsername))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_IMPORTED_USERNAME_REQUIRED);
            if (string.IsNullOrEmpty(body.ContactData.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_REQUIRED);
            if (body.BrandCode != null)
            {
                var apiRequest = Controller.Helper.GetApiRequest();
                var readModel = new COMM_ReadModelInterface(Controller.UserContext);
                if (!readModel.IsCompanyAndBrandMatching(body.CompanyCode, body.BrandCode))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_INVALID_BRAND);
            }

            new CustomerValidatorHelper(Controller).CheckPostData(body);
        }
    }

    public class PostCustomerHintsRequestValidator : ApiControllerValidatorBase<DTO.CustomerHintsInput>
    {
        public PostCustomerHintsRequestValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the specified body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(DTO.CustomerHintsInput body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_DATA_REQUIRED);

            #region check: at least one input field set up
            // check at least one input field set up
            if (string.IsNullOrEmpty(body.EMail) && string.IsNullOrEmpty(body.FiscalCode) && string.IsNullOrEmpty(body.VatNumber))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED.AddPar(body.EMail).AddPar(body.FiscalCode).AddPar(body.VatNumber));
            }
            #endregion check: at least one input field set up

            #region check: at most one input field set up
            // check at most one input field set up, otherwise error
            string[] inputList = { body.EMail, body.FiscalCode, body.VatNumber };
            if (inputList.Count(i => !string.IsNullOrEmpty(i)) > 1)
            {
                var messageCodesCustomer = MessageCodesCustomer.VLD_CUSTOMER_TOO_MANY_INPUT_DATA;
                messageCodesCustomer.MessageParameters = inputList.Where(i => !string.IsNullOrEmpty(i)).ToList();
                throw new WorkflowOperationException(messageCodesCustomer);
            }

            #endregion check: at most one input field set up
        }
    }

    public class PostUsernameRemindRequestValidator : ApiControllerValidatorBase<DTO.UsernameRemindRequest>
    {
        public PostUsernameRemindRequestValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.UsernameRemindRequest body)
        {
            // TODO? look if there is a customer

            // Check that the token is not expired
            CUST_ReadModelInterface readModel = new CUST_ReadModelInterface(Controller.UserContext);
            if (readModel.ValidateUserNameRemindToken(body.Token, 24))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_USERNAME_REMIND_TOKEN_ERROR);

            //authModel.GetUse
        }
    }

    public class PostPreferencesValidator : ApiControllerValidatorBase<DTO.CustomerPreferences>
    {
        public PostPreferencesValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the specified body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(DTO.CustomerPreferences body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_PREFERENCES_DATA_REQUIRED);

            if (string.IsNullOrEmpty(body.CustomerCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_PREFERENCES_CUSTOMER_ID_GT_ZERO);

            List<string> notAllowedPreferenceKeys;

            if (
                (notAllowedPreferenceKeys = checkAllPreferenceKeysAreAllowed(body.CustomerPreferenceValues).ToList())
                    .Any())
            {
                throw new WorkflowOperationException(
                    MessageCodesCustomer.VLD_CUSTOMER_NOT_ALLOWED_PREFERENCE_KEY.AddPar(string.Join(",",
                        notAllowedPreferenceKeys)));
            }
        }

        #endregion validator methods

        #region support methods

        /// <summary>
        /// Checks if all preference keys are allowed.
        /// </summary>
        /// <returns></returns>
        private IEnumerable<string> checkAllPreferenceKeysAreAllowed(
            IEnumerable<DTO.CustomerPreferenceValue> customerPreferenceValues)
        {
            string preferencesAllowedKeys;

            if (
                !string.IsNullOrEmpty(
                    preferencesAllowedKeys = ConfigurationManager.AppSettings.Get("PreferencesAllowedKeys")))
            {
                return customerPreferenceValues
                    .Select(x => x.Key)
                    .Except(preferencesAllowedKeys
                        .Split(',')
                        .Select(x => x.Trim()));
            }

            throw new WorkflowOperationException(
                MessageCodesCustomer.VLD_CUSTOMER_WEB_CONFIG_DOES_NOT_CONTAINT_ALLOWED_KEYS);
        }

        #endregion support methods
    }

    public class PutCustomerPriceListValidator : ApiControllerValidatorBase<DTO.CustomerPriceList>
    {
        public PutCustomerPriceListValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the specified body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(DTO.CustomerPriceList body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);

            #region
            // check at least one input field set up
            if (string.IsNullOrEmpty(body.CustomerCode) || string.IsNullOrEmpty(body.PriceListCode))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMERPRICELIST_DATA_REQUIRED.AddPar(body.CustomerCode).AddPar(body.PriceListCode));
            }
            #endregion
        }
    }

    public class PostNewLoginValidator : ApiControllerValidatorBase<DTO.CreateLogin>
    {
        public PostNewLoginValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the specified body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(DTO.CreateLogin body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_LOGIN_DATA_REQUIRED);

            if (!body.GeneratePassword && string.IsNullOrEmpty(body.Password.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_REQUIRED.AddPar(body.Password));
            }
        }
    }

    public class PutEnableNewEmailValidator : ApiControllerValidatorBase<DTO.MailboxDataExtension>
    {
        public PutEnableNewEmailValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the specified body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(DTO.MailboxDataExtension body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_REQUIRED);

            if (body.CreateMailbox)
            {
                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
                var entireMail = body.Email.ToLower().Contains("@aruba.it") ? body.Email : body.Email + "@aruba.it";

                Guid sessionId;

                if (!Guid.TryParse(Controller.Helper.GetApiRequest().SessionID, out sessionId))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MAILBOX_INCOMPLETE_DATA);
                }

                NameValueCollection queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString.Add("orig_ip", Controller.Helper.GetApiRequest().ClientIP);
                queryString.Add("session_id", sessionId.ToString());

                string _querystring = $"{entireMail}&{queryString.ToString()}";

                if (!technoCustreadModelInterface.CheckNewMailBoxAvailability(_querystring))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_EMAIL_NOT_AVAILABLE);
                }
            }

            var technoReadModel = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
            ReadModel.MailboxDataForValidation data = technoReadModel.GetMailboxDataForValidation(body.OrderId);

            if (body.CreateMode == 1)
            {
                int? paymentId = null;

                if (!data.ArticleID.HasValue)
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_ORDER_NOT_FOUND);

                var validArticleIds = new List<int> { 1, 3, 4, 5, 6, 22, 23, 24, 25, 26, 29, 32, 34, 37, 39, 40, 41, 46, 47, 49, 49, 55, 56, 414 };

                if (!data.ArticleID.HasValue || !validArticleIds.Contains(data.ArticleID.Value))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_NOT_VALID_ARTICLEID_FOR_PASSED_ORDERID);

                if (data.ArticleID == 414 || data.ArticleID == 1)
                {
                    paymentId = data.PaymentIDFromItems;
                }
                else
                {
                    paymentId = data.PaymentID;
                }

                if (!paymentId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_PAYMENT_NOT_FOUND.AddPar(body.OrderId));
                }

                if (data.ArticleID != 37 && data.ArticleID != 39 && data.RenewOrder.HasValue && data.RenewOrder.Value)
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_CANNOT_CREATE_EMAIL_FOR_RENEW_ORDER);

                if (data.HasLinkedServices.HasValue && data.HasLinkedServices.Value)
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_CANNOT_CREATE_EMAIL_FOR_ORDER_WITH_LINKED_SERVICES);
            }
            else if (body.CreateMode == 2)
            {
                if (data.EmailExists.Value)
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_ALREADY_CREATED.AddPar(body.OrderId));

                if (!data.IsFreeInternatValidOrder.Value)
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_PARAMATER_ORDER_NOT_VALID);
            }
        }
    }

    public class GetCustomerByFiscalCodeValidator : ApiControllerValidatorBase<ReadModel.GetCustomerByFiscalCodeData>
    {
        public GetCustomerByFiscalCodeValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the fact that one customer can get the anagraphic data relative to a fiscal code only if that fiscal code is coherent with the name and surname of the customer that call the action
        /// </summary>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(ReadModel.GetCustomerByFiscalCodeData data)
        {
            if (string.IsNullOrWhiteSpace(data.FiscalCode))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_FISCALCODE_NOT_VALID);
            }

            var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);

            var anagraphicData = technoCustreadModelInterface
                .GetAnagraficaDetails(Controller.UserContext.IDAnagraficaTechnorail.Value);

            if (!string.IsNullOrWhiteSpace(anagraphicData.FiscalCode))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_ALREADY_HAS_FISCALCODE);
            }

            if (!anagraphicData.CountryCode.Equals(data.CountryCode, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_NOT_EQUALS_COUNTRY_CODE);
            }

            if (anagraphicData.CountryCode.Equals("IT", StringComparison.InvariantCultureIgnoreCase))
            {
                string nameSurnameFiscalCode = CUST_ReadModelInterface.GetNameSurnameFiscalCodePart(anagraphicData.FirstName, anagraphicData.LastName);
                bool areNameSurnameCoherent = string.Equals(nameSurnameFiscalCode, data.FiscalCode.Substring(0, 6), StringComparison.InvariantCultureIgnoreCase);

                if (!areNameSurnameCoherent)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_NAME_SURNAME_NOT_COHERENT.AddPar(data.FiscalCode));
                }
            }
        }
    }

    public class GetCustomerByVatNumberValidator : ApiControllerValidatorBase<string>
    {
        public GetCustomerByVatNumberValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the fact that one customer can get the anagraphic data relative to a fiscal code only if that fiscal code is coherent with the name and surname of the customer that call the action
        /// </summary>
        /// <param name="vatNumber">The fiscal code.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(string vatNumber)
        {
            if (string.IsNullOrWhiteSpace(vatNumber))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_VATNUMBER_NOT_VALID);
            }
        }
    }

    public class PutRelocateLoginAnagraficaValidator : ApiControllerValidatorBase<DTO.RelocateLoginAnagraficaInput>
    {
        public PutRelocateLoginAnagraficaValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.RelocateLoginAnagraficaInput parameter)
        {
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
            var custreadModelInterface = new CUST_ReadModelInterface(Controller.UserContext);

            if (!technoCustReadModelInterface.CanRelocateLoginAnagrafica(parameter.IdLogin))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA);
            }

            var loginInfo = technoCustReadModelInterface.GetLoginByLoginId(parameter.IdLogin);
            var anagraphicData = custreadModelInterface.GetAnagraficaExtendedByIDAnagrafica(loginInfo.IDAnagrafica.Value);
            var newAnagraphicData = technoCustReadModelInterface.GetAnagraficaDetails(parameter.NewIdAnagrafica);

            if (anagraphicData.Anagrafica.IDTipoUtenteAnagrafica == 1)
            {
                if (anagraphicData.Anagrafica.Stato == "IT")
                {
                    //Controllo che nome e cognome dell'anagrafica vecchia siano coerenti con il codice fiscale della nuova anagrafica
                    //Praticamente ripete il controllo che fa la GetCustomerByFiscalCode
                    var nameSurnameFiscalCode = CUST_ReadModelInterface.GetNameSurnameFiscalCodePart(anagraphicData.Anagrafica.Nome, anagraphicData.Anagrafica.CognomeRs);
                    bool areNameSurnameCoherent = string.Equals(nameSurnameFiscalCode, newAnagraphicData.FiscalCode.Substring(0, 6), StringComparison.InvariantCultureIgnoreCase);

                    if (!areNameSurnameCoherent)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_FISCAL_CODE.AddPar(parameter.NewIdAnagrafica));
                    }
                }
            }
            else
            {
                if (
                    !anagraphicData.Anagrafica.CognomeRs.Equals(newAnagraphicData.BusinessName, StringComparison.InvariantCultureIgnoreCase) ||
                    !anagraphicData.Anagrafica.Stato.Equals(newAnagraphicData.CountryCode, StringComparison.InvariantCultureIgnoreCase) ||
                    ((anagraphicData.Anagrafica.IDTipoUtenteAnagrafica ?? 0) != (newAnagraphicData.SubjectLegalTypeID ?? 0))
                )
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_VAT_NUMBER.AddPar(parameter.NewIdAnagrafica));
                }
            }
        }
    }

    public class PutServiceBillingDataValidator : ApiControllerValidatorBase<DTO.ServiceBillingData>
    {
        public PutServiceBillingDataValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.ServiceBillingData body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_DATAREQUIRED);
            if (body.CustomerId <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_CUSTOMERID_NOTVALID);
            if (body.BillingDataId.HasValue && body.BillingDataId.Value <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATAID_NOTVALID);

            if (body.Surname == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("Surname"));
            if (body.Address == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("Address"));
            if (body.City == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("City"));
            if (body.ZipCode == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("ZipCode"));
            if (body.Province == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("Province"));
            if (body.Country == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("Country"));
            if (body.PhoneNumber == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("PhoneNumber"));
            if (body.Email == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.AddPar("Email"));

            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(Controller.UserContext);
            var currentBillingData = technoCommReadModelInterface.GetBillingData(body.BillingDataId, body.CustomerId);
            if (currentBillingData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATA_CUSTOMER_NOT_MATCH);
            if (!body.BillingDataId.HasValue)
                body.BillingDataId = currentBillingData.BillingDataId;

            //Check VAT if needed
            //if (!string.IsNullOrWhiteSpace(body.VatNumber))
            //{
            //    if (body.VatNumber != currentBillingData.VatNumber)
            //    {
            //        var countryCode = (!string.IsNullOrWhiteSpace(body.Country)) ? body.Country : currentBillingData.Country;
            //        new CustomerValidatorHelper(Controller).ExistsVatNumber(body.VatNumber, countryCode);
            //    }
            //}
            if (!string.IsNullOrWhiteSpace(body.VatNumber))
            {
                VatValidator vatValidator = new VatValidator();
                vatValidator.Validate(body.VatNumber, body.Country);
            }
        }
    }

    public class PutServiceOwnerDataValidator : ApiControllerValidatorBase<DTO.ServiceOwnerData>
    {
        public PutServiceOwnerDataValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.ServiceOwnerData body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_DATAREQUIRED);
            if (body.CustomerId <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_CUSTOMERID_NOTVALID);
            if (body.OwnerDataId.HasValue && body.OwnerDataId.Value <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATAID_NOTVALID);

            if (body.Surname == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("Surname"));
            if (body.Address == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("Address"));
            if (body.City == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("City"));
            if (body.ZipCode == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("ZipCode"));
            if (body.Province == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("Province"));
            if (body.Country == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("Country"));
            if (body.Nationality == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("Nationality"));
            if (body.PhoneNumber == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("PhoneNumber"));
            if (body.Email == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.AddPar("Email"));

            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(Controller.UserContext);
            var currentServiceData = technoCommReadModelInterface.GetOwnerData(body.OwnerDataId, body.CustomerId);
            if (currentServiceData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATA_CUSTOMER_NOT_MATCH);
            if (!body.OwnerDataId.HasValue)
                body.OwnerDataId = currentServiceData.OwnerDataId;

            //Check VAT if needed
            //if (!string.IsNullOrWhiteSpace(body.VatNumber))
            //{
            //    if (body.VatNumber != currentServiceData.VatNumber)
            //    {
            //        var countryCode = (!string.IsNullOrWhiteSpace(body.Country)) ? body.Country : currentServiceData.Country;
            //        new CustomerValidatorHelper(Controller).ExistsVatNumber(body.VatNumber, countryCode);
            //    }
            //}

            if (!string.IsNullOrWhiteSpace(body.VatNumber))
            {
                VatValidator vatValidator = new VatValidator();
                vatValidator.Validate(body.VatNumber, body.Country);
            }
        }
    }

    public class FiscalCodeValidator : ApiControllerValidatorBase<DTO.FiscalCodeValidationData>
    {
        public string ItCountryCode = "IT";
        private string stringaMesi = "ABCDEHLMPRST";
        private Regex regexFormalValidation = new Regex(@"^([A-Za-z]{6}[0-9LMNPQRSTUVlmnpqrstuv]{2}[A-Za-z]{1}[0-9LMNPQRSTUVlmnpqrstuv]{2}[A-Za-z]{1}[0-9LMNPQRSTUVlmnpqrstuv]{3}[A -Za-z]{1})$");

        public FiscalCodeValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.FiscalCodeValidationData body)
        {
            if (body == null || string.IsNullOrWhiteSpace(body.FiscalCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_DATA_REQUIRED);

            if (body.SubjectLegalType == SubjectLegalType.Company_Business || body.SubjectLegalType == SubjectLegalType.Other || body.SubjectLegalType == SubjectLegalType.No_Profit_Organization)
            {
                ValidateVat(body);
                if (body.CheckExistence.HasValue && body.CheckExistence.Value)
                {
                    var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
                    if (technoCustreadModelInterface.ExistsVatNumber(body.FiscalCode, body.CountryCode))
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_EXISTS);
                }
            }
            else
            {
                ValidateFiscalCode(body.FiscalCode, body.Name, body.Surname, body.CountryCode, body.NoName);
                if (body.SubjectLegalType == SubjectLegalType.Individual && body.CheckExistence.HasValue && body.CheckExistence.Value)
                {
                    var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
                    if (technoCustreadModelInterface.ExistsFiscalCode(body.FiscalCode))
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_EXISTS);
                }
            }
        }

        private void ValidateVat(DTO.FiscalCodeValidationData body)
        {
            var validationResult = Controller.ValidateParameter(body);
            if (!validationResult.Success)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
            }

            if (body.CountryCode == "IT")
            {
                string value = body.FiscalCode;

                int[] ListaPari = { 0, 2, 4, 6, 8, 1, 3, 5, 7, 9 };
                // normalizziamo la cifra
                if (value.Length < 11)
                    value = value.PadLeft(11, '0');
                if (value.StartsWith("IT"))
                    value = value.Substring(2);
                // lunghezza errata non fa neanche il controllo
                if (value.Length != 11)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_DATA_REQUIRED);
                }
                int Somma = 0;
                for (int k = 0; k < 11; k++)
                {
                    string s = value.Substring(k, 1);
                    // otteniamo contemporaneamente
                    // il valore, la posizione e testiamo se ci sono
                    // caratteri non numerici
                    int i = "0123456789".IndexOf(s);
                    if (i == -1)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
                    }
                    int x = int.Parse(s);
                    if (k % 2 == 1) // Pari perchè iniziamo da zero
                        x = ListaPari[i];
                    Somma += x;
                }
                if (!((Somma % 10 == 0) && (Somma != 0)))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
            }
        }

        private void ValidateFiscalCode(string fiscalCode, string name, string surname, string countryCode, bool noName = false)
        {
            if (!noName)
            {
                if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(countryCode))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(countryCode))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
                }

            }
            int annoSoglia = (DateTime.Now.Year - 100);

            if (countryCode == ItCountryCode)
            {
                //Validazione formale + controllo correttezza nome cognome, cin e data di nascita
                if (!FormalValidation(fiscalCode) || !CheckLastChar(fiscalCode) || TryGetAge(fiscalCode, annoSoglia) < 0)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
                }
                //Controllo nome e cognome
                else if (!CheckFiscalCodeNameSurname(fiscalCode, name, surname, noName))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_NAME_SURNAME);
                }
                //Controllo maggiore età
                else if (!CheckFiscalCodeMajorAge(fiscalCode, annoSoglia))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_NOT_MAJOR_AGE);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(fiscalCode) || fiscalCode.Length > 20)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_FISCALCODE_INVALID_FORMAT);
                }
            }
        }

        /// <summary>
        /// Calcolo del codice fiscale
        /// </summary>
        /// <param name="cognome">Cognome</param>
        /// <param name="nome">Nome</param>
        /// <param name="sesso">Sesso (M o F)</param>
        /// <param name="dataNascita">Data di nascita</param>
        /// <param name="comuneNascita">Comune di nascita (codice)</param>
        /// <returns></returns>
        private string CalcCodiceFiscale(string cognome, string nome, string sesso, DateTime dataNascita, string comuneNascita)
        {
            string strVocali = "";
            string strConsonanti = "";
            string strCodFis = "";

            string strMeseNasc = dataNascita.Month.ToString();
            string strGiornoNasc = dataNascita.Day.ToString();
            string strAnnoNasc = dataNascita.Year.ToString();

            if (strGiornoNasc.Length == 1)
                strGiornoNasc = "0" + strGiornoNasc;

            // RICAVO IL COGNOME (123)
            foreach (char c in cognome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length < 3)
            {
                if (strVocali.Length < 3)
                {
                    while (strVocali.Length < 3)
                    { strVocali += "X"; }
                }
                strConsonanti += strVocali.Substring(0, 3 - strConsonanti.Length);
            }

            if (strConsonanti.Length < 3)
                strConsonanti += ("XXX").Substring(0, 3 - strConsonanti.Length);

            strCodFis = strConsonanti.Substring(0, 3);

            //
            // RICAVO IL NOME (456)
            //
            strVocali = "";
            strConsonanti = "";
            foreach (char c in nome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length >= 4)
                strConsonanti = strConsonanti.Substring(0, 1) + strConsonanti.Substring(2, 2);
            else if (strConsonanti.Length == 3)
            {
                //strConsonanti = strConsonanti;
            }
            else if (strConsonanti.Length < 3)
            {
                //                                 ""     +    IO
                //strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                //if (strConsonanti.Length < 3)
                //    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);

                strConsonanti = ((string)(strConsonanti + strVocali));
                if (strConsonanti.Length < 3)
                {
                    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);
                }
                else
                {
                    strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                }
            }

            strCodFis += strConsonanti.Substring(0, 3);

            //
            //Anno di nascita (78)
            //

            strCodFis += strAnnoNasc.Substring(strAnnoNasc.Length - 2, 2);

            //
            //Mese di nascita(9)
            //

            strCodFis += ("ABCDEHLMPRST").Substring(Int32.Parse(strMeseNasc) - 1, 1);

            //
            //Giorno di nascita(0A)
            //
            if (sesso.ToUpper() == "F")
                strCodFis += (Int32.Parse(strGiornoNasc) + 40);
            else
                strCodFis += strGiornoNasc;

            //
            //Località di nascita (BCDE)
            //
            strCodFis += comuneNascita;

            //
            //Ultima lettera (F)
            //

            int tempNum = 0;
            int i = 0;
            int appo = 0;

            while (true)
            {
                char c = strCodFis[i];
                //I DISPARI
                appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
                if (i >= 15 || i >= strCodFis.Length)
                    break;

                c = strCodFis[i];

                //I PARI
                appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
            }

            tempNum %= 26;
            strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);

            return strCodFis;
        }

        /// <summary>
        /// Converte il CodiceFiscale se Onocodico nel codice fiscale 'Originale'
        /// </summary>
        /// <param name="codiceFiscale">Se il CF è [xxxyyy99z00a123z] sono la sottostringa "99,00,123"</param>
        /// <returns>restituisce il vero CodiceFiscale</returns>
        private string ConvertAllCodiceFiscaleXOmocodia(string codiceFiscale)
        {
            if (!Regex.IsMatch(codiceFiscale, "^[A-Za-z]{6}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{3}[A -Za-z]{1}$", RegexOptions.IgnoreCase))
                return codiceFiscale;     //NON è Omocodiaco
            else
            {
                //PUO ESSERE OMOCODIACO:

                //Per prima cosa controllo se l'ultima cifra e corretta rispetto alle altre
                string strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                int tempNum = 0;
                int i = 0;
                int appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion

                if (strCodFis != codiceFiscale)
                    return codiceFiscale;

                //Le cifre sono sostituite da caratteri (a partire da quello più a destra) secondo la Tabella B
                //Ci sono arrivati codici fiscale da parte dei clienti per cui non era l'ultima lettera quella piu a destra quella cambiata
                Dictionary<string, string> tabellaB = new Dictionary<string, string>();
                #region inizializza Tabella B
                tabellaB.Add("L", "0");
                tabellaB.Add("M", "1");
                tabellaB.Add("N", "2");
                tabellaB.Add("P", "3");
                tabellaB.Add("Q", "4");
                tabellaB.Add("R", "5");
                tabellaB.Add("S", "6");
                tabellaB.Add("T", "7");
                tabellaB.Add("U", "8");
                tabellaB.Add("V", "9");
                #endregion

                //Devo prendere i caratteri in posizione 6, 7, 9, 10, 12, 13 e 14
                List<int> Posomocodici = new List<int>();
                #region inizializza Tabella Pos omocodici
                Posomocodici.Add(6);
                Posomocodici.Add(7);
                Posomocodici.Add(9);
                Posomocodici.Add(10);
                Posomocodici.Add(12);
                Posomocodici.Add(13);
                Posomocodici.Add(14);
                #endregion

                foreach (int Pos in Posomocodici)
                {
                    string carattere = codiceFiscale.Substring(Pos, 1);
                    if (tabellaB.ContainsKey(carattere))
                        codiceFiscale = codiceFiscale.Substring(0, Pos) + tabellaB[carattere] + codiceFiscale.Substring(Pos + 1);
                }
                strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                tempNum = 0;
                i = 0;
                appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion

                return strCodFis;
            }
        }

        /// <summary>
        /// Controllo sul cin
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <returns></returns>
        private bool CheckLastChar(string codFiscale)
        {
            bool isValid = true;

            int tempNum = 0;
            int i = 0;
            int appo = 0;

            while (true)
            {
                char c = codFiscale[i];
                //I DISPARI
                appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
                if (i >= 15 || i >= codFiscale.Length)
                    break;

                c = codFiscale[i];

                //I PARI
                appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
            }

            tempNum %= 26;
            string lastChar = ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);

            if (!string.Equals(codFiscale.Last().ToString(), lastChar, StringComparison.InvariantCultureIgnoreCase))
            {
                isValid = false;

                string cfOmoCodico = ConvertAllCodiceFiscaleXOmocodia(codFiscale);
                string cfCalcolato = codFiscale.Substring(0, codFiscale.Length - 1);
                cfCalcolato += lastChar;

                if (cfCalcolato == cfOmoCodico)
                {
                    isValid = true;
                }
            }
            return isValid;
        }

        /// <summary>
        /// Controllo su nome e cognome
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <param name="cognome"></param>
        /// <param name="nome"></param>
        /// <param name="noName"></param>
        /// <returns></returns>
        private bool CheckFiscalCodeNameSurname(string codFiscale, string nome, string cognome, bool noName = false)
        {
            string strVocali = "";
            string strConsonanti = "";
            string strCodFis = "";

            if (!noName)
            {
                if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(cognome))
                    return true;
            }
            else
            {
                if (string.IsNullOrEmpty(cognome))
                    return true;
            }
            // RICAVO IL COGNOME (123)
            foreach (char c in cognome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length < 3)
            {
                if (strVocali.Length < 3)
                {
                    while (strVocali.Length < 3)
                    { strVocali += "X"; }
                }
                strConsonanti += strVocali.Substring(0, 3 - strConsonanti.Length);
            }

            if (strConsonanti.Length < 3)
                strConsonanti += ("XXX").Substring(0, 3 - strConsonanti.Length);

            strCodFis = strConsonanti.Substring(0, 3);

            if (noName)
            {
                return string.Equals(strCodFis, codFiscale.Substring(0, 3), StringComparison.InvariantCultureIgnoreCase);
            }
            //
            // RICAVO IL NOME (456)
            //
            strVocali = "";
            strConsonanti = "";
            foreach (char c in nome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length >= 4)
                strConsonanti = strConsonanti.Substring(0, 1) + strConsonanti.Substring(2, 2);
            else if (strConsonanti.Length == 3)
            {
                //strConsonanti = strConsonanti;
            }
            else if (strConsonanti.Length < 3)
            {
                //                                 ""     +    IO
                //strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                //if (strConsonanti.Length < 3)
                //    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);

                strConsonanti = ((string)(strConsonanti + strVocali));
                if (strConsonanti.Length < 3)
                {
                    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);
                }
                else
                {
                    strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                }
            }

            strCodFis += strConsonanti.Substring(0, 3);

            return string.Equals(strCodFis, codFiscale.Substring(0, 6), StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// Controllo su maggiore eta in base alla data di nascita del codice fiscale
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <param name="annoDiSoglia"></param>
        private bool CheckFiscalCodeMajorAge(string codFiscale, int annoDiSoglia)
        {
            int age = TryGetAge(codFiscale, annoDiSoglia);

            if (age < 1)
                return false;

            return age >= 18;
        }

        private int TryGetAge(string codFiscale, int annoDiSoglia)
        {
            int age = -1;

            try
            {
                string stringaDataNascita = codFiscale.Substring(6, 5);
                string carattereMese = stringaDataNascita.Substring(2, 1);

                int annoNascitaCalcolato = 1900 + Convert.ToInt32(stringaDataNascita.Substring(0, 2));
                annoNascitaCalcolato = annoNascitaCalcolato < annoDiSoglia ? 2000 + Convert.ToInt32(stringaDataNascita.Substring(0, 2)) : annoNascitaCalcolato;

                int meseNascita = stringaMesi.IndexOf(carattereMese) + 1;
                int giornoNacita = Convert.ToInt32(stringaDataNascita.Substring(3, 2));

                if (giornoNacita > 40)
                    giornoNacita -= 40;

                DateTime dataNascitaCalcolata = new DateTime(annoNascitaCalcolato, meseNascita, giornoNacita);

                age = GetAge(dataNascitaCalcolata);
            }
            catch
            {
            }

            return age;
        }

        /// <summary>
        /// Validazione formale con regular expression
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool FormalValidation(string value)
        {
            return (regexFormalValidation.Match(value)).Success;
        }

        private int GetAge(DateTime birhtDay)
        {
            DateTime now = DateTime.Today;
            int age = now.Year - birhtDay.Year;

            if (now < birhtDay.AddYears(age))
                age--;

            return age;
        }
    }

    public class PutAnagraficaValidator : ApiControllerValidatorBase<DTO.Anagrafica>
    {
        public PutAnagraficaValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.Anagrafica body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_DATAREQUIRED);
            if (body.IDAnagrafica <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_IDANAGRAFICA_REQUIRED);
            if (!body.IDTipoUtenteAnagrafica.HasValue)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_IDTIPOUTENTE_REQUIRED);
            if (body.FlagAzPr.HasValue && body.FlagAzPr.Value)
            {
                if (body.DatiAggiuntivi == null || !body.DatiAggiuntivi.FlagPivaNonDisponibile.HasValue || !body.DatiAggiuntivi.FlagPivaNonDisponibile.Value)
                {
                    if (string.IsNullOrWhiteSpace(body.PartitaIva))
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_PARTITAIVA_REQUIRED);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(body.CodiceFiscale))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_CODICEFISCALE_REQUIRED);
                if (string.IsNullOrWhiteSpace(body.Nome))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_NOME_REQUIRED);
                if (string.IsNullOrWhiteSpace(body.CognomeRs))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_COGNOMERS_REQUIRED);
            }
            if (string.IsNullOrWhiteSpace(body.Indirizzo) || string.IsNullOrWhiteSpace(body.Comune) ||
                string.IsNullOrWhiteSpace(body.Cap) || string.IsNullOrWhiteSpace(body.Provincia) ||
                string.IsNullOrWhiteSpace(body.Stato))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_INDIRIZZO_REQUIRED);
            }
            if (string.IsNullOrWhiteSpace(body.Telefono))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_TELEFONO_REQUIRED);
            if (string.IsNullOrWhiteSpace(body.Email))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_ANAGRAFICA_EMAIL_REQUIRED);

            try
            {
                var readModel = new CUST_ReadModelInterface(Controller.UserContext);
                var oldAnagraficaExtended = readModel.GetAnagraficaExtendedByIDAnagrafica(body.IDAnagrafica);

                if (oldAnagraficaExtended == null)
                    throw new InvalidOperationException(string.Format("Cannot retrieve customer data for customer with ID: {0}", body.IDAnagrafica));

                var customerHelper = new CustomerValidatorHelper(Controller);
                var datiAnagrafici = customerHelper.MapAnagraficaServiceToDatiAnagrafici(body);
                customerHelper.CheckDataOldArch(datiAnagrafici, true, true);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }
    }
}
