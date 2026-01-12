using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.ServiceReferences.CerberoService;
using System;
using System.Collections.Generic;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateCustomer : OperationBase<DTO.CustomerInternal, ReadModel.RegisterCustomerInfo, RegisterCustomerValidator>
    {
        private CUST_ReadModelInterface customerReadInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateCustomer(DTO.CustomerInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var serviceManager = new ServiceManager();
                var anagraficaService = serviceManager.GetAnagraficaService();
                customerReadInterface = new CUST_ReadModelInterface(UserContext);  
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var leglReadModelInterface = new LEGL_ReadModelInterface(UserContext);

                CustomerCommonOperations.ClearCustomerUnusedFields(Parameter);
                CustomerCommonOperations.UpdateLocationCodesAndNames(customerReadInterface, Parameter);
                CustomerCommonOperations.ClearGdprContracts(leglReadModelInterface, Parameter);

                DatiAnagrafici customerAnagrafica = CreateAnagraficaObject(Parameter);
                AnagraficaDatiAggiuntivi customerAdditionalData = CreateAnagraficaAdditionalData(Parameter);

                DatiAnagrafici legalRepresentativeAnagrafica = null;
                AnagraficaDatiAggiuntivi legalRepresentativeAdditionalData = null;
                if (Parameter.LegaleRepresentative != null &&
                    (Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                        Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                    ))
                {
                    var legalRepresentativeTempCustomer = new DTO.CustomerInternal()
                    {
                        //CustomerTypeID = 1,
                        ContactData = Parameter.LegaleRepresentative
                    };
                    CustomerCommonOperations.UpdateLocationCodesAndNames(customerReadInterface, legalRepresentativeTempCustomer);
                    legalRepresentativeAnagrafica = CreateLegalRepresentativeAnagraficaObject(legalRepresentativeTempCustomer);
                    legalRepresentativeAdditionalData = CreateAnagraficaAdditionalData(legalRepresentativeTempCustomer);
                }                               
                    
                var result = anagraficaService.InsertAnagraficaExtendedAuth(new InsertAnagraficaExtendedAuthRequest()
                {
                    CerberoUsr = ConfigurationManager.AppSettings["CerberoUserName"],
                    CerberoKey = ConfigurationManager.AppSettings["CerberoUserPassword"],
                    DatiAnagrafici = customerAnagrafica,
                    AnagraficaDatiAggiuntivi = customerAdditionalData,
                    LegalRepresentative = legalRepresentativeAnagrafica,
                    LegalRepresentativeAdditionalData = legalRepresentativeAdditionalData,
                    IpRequest = ClientIP,
                    SendMail = false, //Now mail send from Here
                    ValidatePIVAstranger = false,
                    AppRequest = Parameter.RequestAppName,
                    DeviceRequest = Parameter.RequestDevice,
                    LoginRequest = UserContext.UserName,                    
                });                                

                if (result.Success)
                {
                    var credentials = result.Value;                    
                    var parameterContactData = Parameter.ContactData;
                    var companyID = UserContext.CompanyID;
                    string ssoToken = null;
                    
                    // we call Cerbero here instead of another operation (step) to avoid all the mess 
                    // with creating new DTO (and mappings for it) only to transport password from first workflow step to second

                    try
                    {
                        var cerberoService = serviceManager.GetCerberoService();
                        var tokenReqest = new CreateUserSsoTokenRequest()
                        {
                            UserName = credentials.Login,
                            Password = credentials.Password,
                            IPRequest = ClientIP
                        };
                        var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);

                        var resultToken = new ResponseOfCreateUserSsoTokenResponse();
                        var retryCount = 0;
                        var MaxRetry = ConfigurationManager.AppSettings.Get("registration_CreateUserSsoToken_MaxRetry").ToInt(5);
                        var WaitRetry = ConfigurationManager.AppSettings.Get("registration_CreateUserSsoToken_WaitRetry").ToInt(1000);
                        do
                        {
                            try
                            {
                                resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, companyID);
                                if (resultToken.ResponseResult.Success)
                                {
                                    break;
                                }
                            }
                            catch (Exception)
                            {
                                //retry
                            }
                            retryCount++;
                            System.Threading.Thread.Sleep(WaitRetry);
                        } while (retryCount < MaxRetry);


                        if (resultToken.ResponseResult.Success)
                        {
                            var userAuthSsoToken = new DTO.UserAuthSsoToken();
                            userAuthSsoToken.CompanyCode = Parameter.CompanyCode;
                            userAuthSsoToken.Login = credentials.Login;
                            userAuthSsoToken.CerberoToken = resultToken.ResponseData.userSsoToken;                            
                            ssoToken = userAuthSsoToken.FormatSsoToken();

                            //Call to cerbero to set the user secret answer
                            try
                            {                               
                                if(Parameter.SecretAnswer != null && UserContext.CompanyCerberoCompanyId.HasValue)
                                {
                                    SetUserSecretAnswerRequest setUserSecretAnswerRequest = new SetUserSecretAnswerRequest()
                                    {
                                        IPRequest = ClientIP,
                                        Password = resultToken.ResponseData.userSsoToken,
                                        SecretAnswer = Parameter.SecretAnswer.SecretAnswer,
                                        UserName = credentials.Login,
                                        SecretQuestionID = Parameter.SecretAnswer.SecretQuestionID,
                                    };

                                    var response = cerberoService.SetUserSecretAnswer(setUserSecretAnswerRequest, UserContext.CompanyCerberoCompanyId.Value);
                                }                                
                            }
                            catch
                            {
                                //leave secret answer null if call to Cerbero fails
                            }

                        }
                    }
                    catch (Exception)
                    {
                        // leave ssoToken null if call to Cerbero fails
                    }
                    
                    var customerAdded = new ReadModel.CustomerInfo()
                    {
                        //Login = credentials.Login,
                        Usernames = new List<string>() { credentials.Login },
                        SsoToken = ssoToken,
                        CustomerCode = credentials.IdAnagrafica.ToString(),
                        //CustomerTypeID = Parameter.CustomerTypeID,
                        CompanyCode = Parameter.CompanyCode,
                        ContactData = CreateCustomerInfoContactDataFromDto(Parameter.ContactData),                        
                    };

                    if (legalRepresentativeAnagrafica != null)
                    {
                        customerAdded.LegaleRepresentative = CreateCustomerInfoContactDataFromDto(Parameter.LegaleRepresentative);
                    }
                    
                    var idLogin = technoCustReadModelInterface.GetLoginFromAnagrafica(credentials.Login);

                    var regiteredCustomerAdded = new ReadModel.RegisterCustomerInfo()
                    {
                        CustomerInfo = customerAdded,
                        FreeOrderId = result.Value.IdOrdineFree,
                        CryptedPassword = new SecureString(credentials.Password),
                        IdLogin = idLogin ?? 0
                    };

                    Result = regiteredCustomerAdded;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_CREATE_FAILED)
                    {
                        SystemException = new Exception("Anagrafica.asmx InsertAnagraficaExtendedAuth - " + result.ResultCode + ": " + result.ResultMessage + ": " + result.ExceptionInfo.ToStringEx())
                    };
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_CREATE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != null)
            {

            }
        }

        ReadModel.CustomerInfoContactData CreateCustomerInfoContactDataFromDto(DTO.CustomerContactData contact)
        {
            return new ReadModel.CustomerInfoContactData
            {
                SubjectLegalTypeID = contact.SubjectLegalTypeID,
                BirthCityCode = contact.BirthCityCode,
                BirthProvince = contact.BirthProvince,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                BirthCity = contact.BirthCity,
                BirthCountryCode = contact.BirthCountryCode,
                BirthDate = contact.BirthDate,
                BirthProvinceCode = contact.BirthProvinceCode,
                BusinessName = contact.BusinessName,
                CertifiedEmail = contact.CertifiedEmail,
                DocumentTypeID = contact.DocumentTypeID,
                Email = contact.Email,
                FaxNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.FaxNumber.Prefix, Number = contact.FaxNumber.Number },
                FiscalCode = contact.FiscalCode,
                Gender = contact.Gender,
                IdentificationDocumentCertificationAuthority = contact.IdentificationDocumentCertificationAuthority,
                IdentificationDocumentNumber = contact.IdentificationDocumentNumber,
                IdentificationDocumentValidFromDate = contact.IdentificationDocumentValidFromDate,
                MobilePhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.MobilePhoneNumber.Prefix, Number = contact.MobilePhoneNumber.Number },
                PhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.PhoneNumber.Prefix, Number = contact.PhoneNumber.Number },
                ProvinceCode = contact.ProvinceCode,
                Province = "",
                City = contact.City,
                CityCode = contact.CityCode,
                CountryCode = contact.CountryCode,
                SecondaryEmail = contact.SecondaryEmail,
                StreetAddress = contact.StreetAddress,
                StreetNumber = contact.StreetNumber,
                VatNumber1 = contact.VatNumber1,
                VatNumber2 = contact.VatNumber2,
                ZipCode = contact.ZipCode,
                Facebook = contact.Facebook,
                Skype = contact.Skype,
                Twitter = contact.Twitter
            };
        }

        DatiAnagrafici CreateAnagraficaObject(DTO.CustomerInternal customer)
        {
            var contactData = customer.ContactData;

            var isAzienda = true;
            if (customer.ContactData.SubjectLegalTypeID != null)
            {
                isAzienda = ((SubjectLegalType)customer.ContactData.SubjectLegalTypeID).IsAzienda();
            }

            var datiAnagrafici = new DatiAnagrafici
            {
                CAP = contactData.ZipCode,
                Cell = contactData.MobilePhoneNumber.ToString(),
                CodComuneNascita_CHK = contactData.BirthCityCode,
                CodFiscale = contactData.FiscalCode,
                Cognome_RagSoc = GetLastName(customer),
                Comune = contactData.City,
                DataNascita_CHK = contactData.BirthDate,
                EMail = contactData.Email,
                EmailPassword = customer.CreateNewMailbox ? GetEmailPassword(customer.NewMailbox.Password) : "", 
                EmailSecondaria = contactData.SecondaryEmail,
                FAX = contactData.FaxNumber.ToString(),
                IDTipoUtenteAnagrafica = customer.ContactData.SubjectLegalTypeID == 0 ? null : customer.ContactData.SubjectLegalTypeID,
                Indirizzo = contactData.StreetAddress,
                IsAzienda = isAzienda,
                IsItaliano = CustomerCommonOperations.IsItaliano(contactData.CountryCode),
                //IsStranieroResidenteInItalia = (contactData.CountryCode == "Italy" || contactData.CountryCode == "Italia" || contactData.CountryCode == "IT")
                //    && !(contactData.BirthCountryCode == "Italy" || contactData.BirthCountryCode == "Italia" || contactData.BirthCountryCode == "IT"),
                IsStranieroResidenteInItalia = false,
                Nome = (customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Company_Business &&
                        customer.ContactData.SubjectLegalTypeID != (int)SubjectLegalType.Other) ? contactData.FirstName : null,
                PIVA = !string.IsNullOrWhiteSpace(contactData.VatNumber1) && !string.IsNullOrWhiteSpace(contactData.CountryCode) ? VatNumberHelper.GetArubaNormalizedVatNumber(contactData.CountryCode, contactData.VatNumber1) : contactData.VatNumber1,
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
                datiAnagrafici.CodComuneNascita_CHK = CustomerCommonOperations.FindContryCodeEx(customerReadInterface, contactData.BirthCountryCode);
            }

            return datiAnagrafici;
        }

        private string GetEmailPassword(SecureString secureString)
        {
            if (secureString != null && !string.IsNullOrWhiteSpace(secureString.GetClearTextValue()))
            {
                var authReadModelInterface = new AUTH_ReadModelInterface(UserContext);
                string hashedPwd = authReadModelInterface.GetHashPwdFromCerbero(ClientIP, secureString.GetClearTextValue());
                return hashedPwd;
            }
            else
            {
                return string.Empty;
            }

        }

        DatiAnagrafici CreateLegalRepresentativeAnagraficaObject(DTO.CustomerInternal legalRepresentative)
        {
            var legalRepresentativeAnagrafica = CreateAnagraficaObject(legalRepresentative);
            legalRepresentativeAnagrafica.PIVA = "";
            legalRepresentativeAnagrafica.IsAzienda = false;
            legalRepresentativeAnagrafica.IDTipoUtenteAnagrafica = 1;
            return legalRepresentativeAnagrafica;
        }

        AnagraficaDatiAggiuntivi CreateAnagraficaAdditionalData(DTO.CustomerInternal customer)
        {
            
            var contactData = customer.ContactData;
            var anagraficaDatiAggiuntivi = new AnagraficaDatiAggiuntivi
            {
                DataNascita = contactData.BirthDate,
                Email = contactData.SecondaryEmail,
                EmailCertificata = contactData.CertifiedEmail,
                ComuneNascita = contactData.BirthCity,
                // HACK to make document insertion work
                EnteRilascioDocumento = contactData.DocumentTypeID == 0 ? "" : contactData.IdentificationDocumentCertificationAuthority + "",
                IDAnagraficaDocumenti = contactData.DocumentTypeID,
                NumeroDocumento = contactData.DocumentTypeID == 0 ? "" : contactData.IdentificationDocumentNumber + "",
                DataRilascioDocumento = contactData.DocumentTypeID == 0 ? new DateTime(1800, 1, 1) : contactData.IdentificationDocumentValidFromDate.GetValueOrDefault(),
                ProvinciaNascita = contactData.BirthProvinceCode,
                StatoNascita = contactData.BirthCountryCode,
                Sesso = contactData.Gender,
                Skype = contactData.Skype,
                Facebook = contactData.Facebook,
                Twitter = contactData.Twitter,
                CommLanguage= customer.CommLanguage,
                FlagPivaNonDisponibile = customer.IsVatNumberNotAvailable,
                FlagEsenteIva = customer.IsFreeVat
            };
            if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness)
            {
                anagraficaDatiAggiuntivi.Cognome = contactData.LastName;
            }

            //If all fields are null not insert Dati Aggiuntivi  
            if (CustomerCommonOperations.isNullAnagraficaDatiAggiuntivi(anagraficaDatiAggiuntivi))
           {
                return null;

            }else{
                return anagraficaDatiAggiuntivi;
            }

        }

        string GetLastName(DTO.CustomerInternal customer)
        {
            var contactData = customer.ContactData;
            string lastName = contactData.BusinessName;
            if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Freelance ||
                customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Individual)
            {
                lastName = contactData.LastName;
            }
            return lastName;
        }
    }
}
