using System;
using System.Configuration;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateCustomer : OperationBase<DTO.CustomerInternal, ReadModel.CustomerInfo, UpdateCustomerValidator>
    {

        private CUST_ReadModelInterface customerReadInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCustomer(DTO.CustomerInternal parameter) : base(parameter) { }

        void UpdateAnagraficaExtendedWithCustomerData(ReadModel.AnagraficaExtended anagraficaExtended, DTO.CustomerInternal customer)
        {
            var customerContactData = customer.ContactData;
            var anagrafica = anagraficaExtended.Anagrafica;
            if (anagraficaExtended.DatiAggiuntivi == null)
            {
                anagraficaExtended.DatiAggiuntivi = new ReadModel.AnagraficaDatiAggiuntivi()
                {
                    IDAnagrafica = anagrafica.IDAnagrafica
                };
            }
            var anagraficaDatiAgguntivi = anagraficaExtended.DatiAggiuntivi;

            //anagrafica.Abi = ""; // ignored
            //anagrafica.Cab // ignored
            anagrafica.Cap = customerContactData.ZipCode;
            anagrafica.Cell = customerContactData.MobilePhoneNumber.ToString();
            //anagrafica.CodCliente = Parameter.ClientCode;
            //anagrafica.CodClienteDominiAruba = Parameter.ClientCodeArubaDomains;
            //anagrafica.CodFisPi
            //anagrafica.CodiceAnagrafico = Parameter.AnagraphicCode;
            //anagrafica.CodiceFiscale = Parameter.ContactData.FiscalCode; // not editable
            //anagrafica.CodicePasspartout = Parameter.PassPartoutCode;
            //anagrafica.CognomeRs = lastName; // not editable
            anagrafica.Comune = customerContactData.City;
            //anagrafica.ContoCorrente = ""; // ignored
            anagrafica.Email = customerContactData.Email;
            anagrafica.Fax = customerContactData.FaxNumber.ToString();
            //anagrafica.FlagAzPr = (Parameter.CustomerTypeID == (int)CustomerType.IndividualBusiness || Parameter.CustomerTypeID == (int)CustomerType.Company_Business); // not editable
            //anagrafica.FlagRivenditore = Parameter.FlagReseller;
            //anagrafica.IDTipoUtenteAnagrafica = Parameter.CustomerTypeID; // not editable
            //anagrafica.Importato = Parameter.Imported;
            anagrafica.Indirizzo = customerContactData.StreetAddress;
            //anagrafica.Nome = Parameter.ContactData.FirstName; // not editable
            //anagrafica.NomeBanca = ""; // ignored
            //anagrafica.Note = Parameter.Note;
            anagrafica.NumeroDocumento = customerContactData.IdentificationDocumentNumber;
            //anagrafica.PartitaIva = Parameter.ContactData.VatNumber1; // not editable
            //anagrafica.Password = ""; // ignored
            //anagrafica.PasswordDominiAruba = ""; // ignored
            anagrafica.Provincia = customerContactData.ProvinceCode;
            //anagrafica.Realm // ???
            //anagrafica.Stato = Parameter.ContactData.CountryCode; // not editable
            anagrafica.Telefono = customerContactData.PhoneNumber.ToString();
            //anagrafica.UserName = null; // ignored
            //anagrafica.UserPass = null; // ignored

            anagraficaDatiAgguntivi.ComuneNascita = customerContactData.BirthCity;
            anagraficaDatiAgguntivi.DataNascita = customerContactData.BirthDate;
            anagraficaDatiAgguntivi.DataRilascioDocumento = customerContactData.IdentificationDocumentValidFromDate.GetValueOrDefault();
            anagraficaDatiAgguntivi.Email = customerContactData.SecondaryEmail;
            anagraficaDatiAgguntivi.EmailCertificata = customerContactData.CertifiedEmail;
            anagraficaDatiAgguntivi.EnteRilascioDocumento = customerContactData.IdentificationDocumentCertificationAuthority;
            anagraficaDatiAgguntivi.IDAnagraficaDocumenti = customerContactData.DocumentTypeID;
            anagraficaDatiAgguntivi.NumeroDocumento = customerContactData.IdentificationDocumentNumber;
            anagraficaDatiAgguntivi.ProvinciaNascita = customerContactData.BirthProvinceCode;
            anagraficaDatiAgguntivi.StatoNascita = customerContactData.BirthCountryCode;
            //anagraficaDatiAgguntivi.Sesso = customerContactData.Gender;
            anagraficaDatiAgguntivi.Skype = customerContactData.Skype;
            anagraficaDatiAgguntivi.Facebook = customerContactData.Facebook;
            anagraficaDatiAgguntivi.Twitter = customerContactData.Twitter;
            //anagraficaDatiAgguntivi.Cognome = customerContactData.LastName; // not editable


            if (!string.IsNullOrWhiteSpace(customer.CommLanguage))
            {
                anagraficaDatiAgguntivi.CommLanguage = customer.CommLanguage;
            }

            if (!string.IsNullOrWhiteSpace(customerContactData.FiscalCode))
            {
                anagrafica.CodiceFiscale = customerContactData.FiscalCode;
            }

            if (!string.IsNullOrWhiteSpace(customerContactData.VatNumber1) && anagrafica.IDTipoUtenteAnagrafica != 1)
            {
                anagrafica.PartitaIva = customerContactData.VatNumber1;
            }

            if (Parameter.UpdateNotEditableFields)
            {
                // in data 28/03/24
                // e' stato aggiunto questo workaround per gestire la casistica "Ditta individuale" che per errore durante l'acquisto si è registrato come "Azienda"

                if (customerContactData.SubjectLegalTypeID != null
                    && anagrafica.IDTipoUtenteAnagrafica != customerContactData.SubjectLegalTypeID
                    && customerContactData.SubjectLegalTypeID == (int)ReadModel.Enums.CustomerTypes.DittaIndividuale)
                {
                    anagrafica.IDTipoUtenteAnagrafica = (int)ReadModel.Enums.CustomerTypes.DittaIndividuale;
                }
                // in data 18/06/24
                // e' stato aggiunto questo workaround per gestire la casistica "Azienda" che per errore durante l'acquisto si è registrato come "Azienda" ma l'utente non la vuole cambiare
                if (customerContactData.SubjectLegalTypeID != null
                    && anagrafica.IDTipoUtenteAnagrafica != customerContactData.SubjectLegalTypeID
                    && customerContactData.SubjectLegalTypeID == (int)ReadModel.Enums.CustomerTypes.Azienda)
                {
                    anagrafica.IDTipoUtenteAnagrafica = (int)ReadModel.Enums.CustomerTypes.Azienda;
                }

                if (anagrafica.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.CustomerTypes.PersonaFisica)
                {
                    //Persona fisica
                    anagrafica.Nome = customerContactData.FirstName;
                    anagrafica.CognomeRs = customerContactData.LastName;
                }
                else if (anagrafica.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.CustomerTypes.LiberoProfessionista)
                {
                    //Libero Professionista (freelance)
                    anagrafica.Nome = customerContactData.FirstName;
                    anagrafica.CognomeRs = customerContactData.LastName;
                }
                else if (anagrafica.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.CustomerTypes.Azienda)
                {
                    //Azienda
                    anagrafica.CognomeRs = customerContactData.BusinessName;
                }
                else if (anagrafica.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.CustomerTypes.DittaIndividuale)
                {
                    //Ditta individuale
                    anagrafica.Nome = customerContactData.FirstName;
                    anagraficaDatiAgguntivi.Cognome = customerContactData.LastName;
                    anagrafica.CognomeRs = customerContactData.BusinessName;
                }
                else if (anagrafica.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.CustomerTypes.PubblicaAmministrazione)
                {
                    // pubblica amministrazione
                    anagrafica.CognomeRs = customerContactData.BusinessName;
                }
                else if (anagrafica.IDTipoUtenteAnagrafica == null)
                {
                    //Altro
                    if (anagrafica.FlagAzPr == true)
                    {
                        anagrafica.CognomeRs = customerContactData.BusinessName ?? customerContactData.LastName;
                    }
                    else
                    {
                        anagrafica.Nome = customerContactData.FirstName;
                        anagrafica.CognomeRs = customerContactData.LastName;
                    }
                }
            }

        }

        public override void Run()
        {
            try
            {
                var serviceManager = new ServiceManager();
                var anagraficaService = serviceManager.GetAnagraficaService();
                var technoCustomerReadInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                customerReadInterface = new CUST_ReadModelInterface(UserContext);
                var leglReadModelInterface = new LEGL_ReadModelInterface(UserContext);

                var customerId = customerReadInterface.GetCustomerIdByCode(Parameter.CustomerCode);

                var anagraficaResult = customerReadInterface.GetAnagraficaExtendedByIDAnagrafica(customerId);
                if (anagraficaResult != null)
                {
                    if (anagraficaResult.DatiAggiuntivi == null)
                        anagraficaResult.DatiAggiuntivi = CustomerOperations.CreateFakeCustomerAdditionalData();

                    int? anagraficaId;
                    if (!Parameter.IsInternalProcedure)
                    {
                        anagraficaId = technoCustomerReadInterface.GetAnagrficaIDByLogin(ContextUserName);
                        if (!anagraficaId.HasValue)
                        {
                            throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_LOGIN_NOT_EXIST.AddPar(ContextUserName));
                        }
                    }
                    else
                    {
                        anagraficaId = Convert.ToInt32(Parameter.CustomerCode);
                    }

                    if (anagraficaId.Value == Convert.ToInt32(Parameter.CustomerCode)) //oldarch, so the code contains the ID as string.
                    {
                        CustomerCommonOperations.ClearCustomerUnusedFields(Parameter);
                        CustomerCommonOperations.UpdateLocationCodesAndNames(customerReadInterface, Parameter);
                        CustomerCommonOperations.ClearGdprContracts(leglReadModelInterface, Parameter, UserContext.IDLoginTechnorail.HasValue ? UserContext.IDLoginTechnorail.Value : (int?)null);
                        UpdateAnagraficaExtendedWithCustomerData(anagraficaResult, Parameter);

                        var anagrafica = anagraficaResult.Anagrafica;
                        var anagraficaDatiAgguntivi = anagraficaResult.DatiAggiuntivi;


                        var ws_AnagraficaDatiAggiuntivi = new AnagraficaDatiAggiuntivi
                        {
                            Cognome = anagraficaDatiAgguntivi.Cognome,
                            ComuneNascita = anagraficaDatiAgguntivi.ComuneNascita,
                            DataNascita = anagraficaDatiAgguntivi.DataNascita,
                            DataRilascioDocumento = anagraficaDatiAgguntivi.DataRilascioDocumento,
                            Email = anagraficaDatiAgguntivi.Email,
                            EmailCertificata = anagraficaDatiAgguntivi.EmailCertificata,
                            EnteRilascioDocumento = anagraficaDatiAgguntivi.EnteRilascioDocumento,
                            Facebook = anagraficaDatiAgguntivi.Facebook,
                            IDAnagrafica = anagraficaDatiAgguntivi.IDAnagrafica,
                            IDAnagraficaDatiAggiuntivi = anagraficaDatiAgguntivi.IDAnagraficaDatiAggiuntivi,
                            IDAnagraficaDocumenti = anagraficaDatiAgguntivi.IDAnagraficaDocumenti,
                            NumeroDocumento = anagraficaDatiAgguntivi.NumeroDocumento,
                            ProvinciaNascita = anagraficaDatiAgguntivi.ProvinciaNascita,
                            Sesso = anagraficaDatiAgguntivi.Sesso,
                            Skype = anagraficaDatiAgguntivi.Skype,
                            StatoNascita = anagraficaDatiAgguntivi.StatoNascita,
                            Twitter = anagraficaDatiAgguntivi.Twitter,
                            CommLanguage = anagraficaDatiAgguntivi.CommLanguage
                        };

                        //If all fields are null not insert Dati Aggiuntivi
                        if (CustomerCommonOperations.isNullAnagraficaDatiAggiuntivi(ws_AnagraficaDatiAggiuntivi))
                        {
                            ws_AnagraficaDatiAggiuntivi = null;
                        }


                        var resultUpdate =
                            anagraficaService.UpdateAnagraficaExtended(new UpdateAnagraficaExtendedRequest()
                            {
                                Anagrafica = new Anagrafica
                                {
                                    Abi = anagrafica.Abi,
                                    Cab = anagrafica.Cab,
                                    Cap = anagrafica.Cap,
                                    Cell = anagrafica.Cell,
                                    CodCliente = anagrafica.CodCliente,
                                    CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                                    CodFisPi = anagrafica.CodFisPi,
                                    CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                                    CodiceFiscale = anagrafica.CodiceFiscale,
                                    CodicePasspartout = anagrafica.CodicePasspartout,
                                    CognomeRs = anagrafica.CognomeRs,
                                    Comune = anagrafica.Comune,
                                    ContoCorrente = anagrafica.ContoCorrente,
                                    Email = anagrafica.Email,
                                    Fax = anagrafica.Fax,
                                    FlagAzPr = anagrafica.FlagAzPr,
                                    FlagRivenditore = anagrafica.FlagRivenditore,
                                    IDAnagrafica = anagrafica.IDAnagrafica,
                                    IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                                    Importato = anagrafica.Importato,
                                    Indirizzo = anagrafica.Indirizzo,
                                    Nome = anagrafica.Nome,
                                    NomeBanca = anagrafica.NomeBanca,
                                    Note = anagrafica.Note,
                                    NumeroDocumento = anagrafica.NumeroDocumento,
                                    PartitaIva = anagrafica.PartitaIva,
                                    Password = anagrafica.Password,
                                    PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                                    Provincia = anagrafica.Provincia,
                                    Realm = anagrafica.Realm,
                                    Stato = anagrafica.Stato,
                                    Telefono = anagrafica.Telefono,
                                    TipoDocumento = anagrafica.TipoDocumento,
                                    UserName = anagrafica.UserName,
                                    UserPass = anagrafica.UserPass
                                },
                                AnagraficaDatiAggiuntivi = ws_AnagraficaDatiAggiuntivi,
                                IpRequest = ClientIP,
                                AppRequest = Parameter.RequestAppName,
                                DeviceRequest = Parameter.RequestDevice,
                                LoginRequest = UserContext.UserName
                            });

                        if (resultUpdate.Success)
                        {
                            var mappedCustomer = new ReadModel.CustomerInfo();
                            customerReadInterface.MapAnagraficaExtendedToCustomerInfo(new ReadModel.AnagraficaExtended()
                            {
                                Anagrafica = anagrafica,
                                DatiAggiuntivi = anagraficaDatiAgguntivi
                            }, mappedCustomer);

                            var parameterContactData = Parameter.ContactData;
                            Result = new ReadModel.CustomerInfo()
                            {
                                CustomerCode = Parameter.CustomerCode,
                                CompanyCode = Parameter.CompanyCode,
                                //CustomerTypeID = Parameter.CustomerTypeID,
                                ContactData = new ReadModel.CustomerInfoContactData()
                                {
                                    CityCode = mappedCustomer.ContactData.CityCode,
                                    BirthCityCode = mappedCustomer.ContactData.BirthCityCode,
                                    AnagraphicCode = mappedCustomer.ContactData.AnagraphicCode,
                                    BirthProvince = mappedCustomer.ContactData.BirthProvince,
                                    ClientCode = mappedCustomer.ContactData.ClientCode,
                                    ClientCodeArubaDomains = mappedCustomer.ContactData.ClientCodeArubaDomains,
                                    FlagReseller = mappedCustomer.ContactData.FlagReseller,
                                    IdentityType = mappedCustomer.ContactData.IdentityType,
                                    Imported = mappedCustomer.ContactData.Imported,
                                    InstanceNumber = mappedCustomer.ContactData.InstanceNumber,
                                    Notes = mappedCustomer.ContactData.Notes,
                                    PassPartoutCode = mappedCustomer.ContactData.PassPartoutCode,

                                    FirstName = mappedCustomer.ContactData.FirstName,
                                    SubjectLegalTypeID = mappedCustomer.ContactData.SubjectLegalTypeID,
                                    LastName = mappedCustomer.ContactData.LastName,
                                    BirthCity = parameterContactData.BirthCity,
                                    BirthCountryCode = parameterContactData.BirthCountryCode,
                                    BirthDate = parameterContactData.BirthDate,
                                    BirthProvinceCode = parameterContactData.BirthProvinceCode,
                                    BusinessName = mappedCustomer.ContactData.BusinessName,
                                    CertifiedEmail = parameterContactData.CertifiedEmail,
                                    City = parameterContactData.City,
                                    CountryCode = parameterContactData.CountryCode,
                                    DocumentTypeID = parameterContactData.DocumentTypeID,
                                    Email = parameterContactData.Email,
                                    FaxNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = parameterContactData.FaxNumber.Prefix, Number = parameterContactData.FaxNumber.Number },
                                    FiscalCode = mappedCustomer.ContactData.FiscalCode,
                                    Gender = parameterContactData.Gender,
                                    IdentificationDocumentCertificationAuthority = parameterContactData.IdentificationDocumentCertificationAuthority,
                                    IdentificationDocumentNumber = parameterContactData.IdentificationDocumentNumber,
                                    IdentificationDocumentValidFromDate = parameterContactData.IdentificationDocumentValidFromDate,
                                    MobilePhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = parameterContactData.MobilePhoneNumber.Prefix, Number = parameterContactData.MobilePhoneNumber.Number },
                                    PhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = parameterContactData.PhoneNumber.Prefix, Number = parameterContactData.PhoneNumber.Number },
                                    ProvinceCode = parameterContactData.ProvinceCode,
                                    SecondaryEmail = parameterContactData.SecondaryEmail,
                                    StreetAddress = parameterContactData.StreetAddress,
                                    StreetNumber = parameterContactData.StreetNumber,
                                    VatNumber1 = mappedCustomer.ContactData.VatNumber1,
                                    VatNumber2 = mappedCustomer.ContactData.VatNumber2,
                                    ZipCode = parameterContactData.ZipCode,
                                    Facebook = parameterContactData.Facebook,
                                    Skype = parameterContactData.Skype,
                                    Twitter = parameterContactData.Twitter,
                                },
                                CommLanguage = anagraficaDatiAgguntivi.CommLanguage
                            };
                            CustomerOperations.ClearFakeCustomerAdditionalData(Result.ContactData);
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_UPDATE_FAILED)
                            {
                                SystemException = new Exception("Anagrafica.asmx UpdateAnagraficaExtended() - " + resultUpdate.ResultCode + ": " + resultUpdate.ResultMessage)
                            };
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_USERNAME_NOT_CORRESPOND.AddPar(Parameter.CustomerCode, ContextUserName));
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_ID_NOT_EXIST.AddPar(Parameter.CustomerCode));
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_UPDATE_FAILED)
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
    }
}
