using System;
using System.Configuration;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using System.Linq;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateCustomerBirthData : OperationBase<DTO.CustomerContactDataBirth, bool, NullWorkflowOperationValidator<DTO.CustomerContactDataBirth>>
    {

        private CUST_ReadModelInterface customerReadInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCustomerBirthData(DTO.CustomerContactDataBirth parameter) : base(parameter) { }

        public override void Run()
        {
            Result = false;

            try
            {
                var serviceManager = new ServiceManager();
                var anagraficaService = serviceManager.GetAnagraficaService();
                customerReadInterface = new CUST_ReadModelInterface(UserContext);
                var customerId = customerReadInterface.GetCustomerIdByCode(Parameter.CustomerCode);

                var anagraficaResult = customerReadInterface.GetAnagraficaExtendedByIDAnagrafica(customerId);
                if (anagraficaResult != null)
                {

                    ReadModel.AnagraficaDatiAggiuntivi anagraficaDatiAggiuntivi;

                    //Switch DatiAggiuntivi for Company or Customer
                    if (CUST_ReadModelInterface.GetSubjectLegalTypeID(anagraficaResult.Anagrafica, anagraficaResult.DatiAggiuntivi) == (int)SubjectLegalType.Company_Business ||
                        CUST_ReadModelInterface.GetSubjectLegalTypeID(anagraficaResult.Anagrafica, anagraficaResult.DatiAggiuntivi) == (int)SubjectLegalType.Other)
                    {
                        anagraficaResult = customerReadInterface.GetLegalRepresentativeAnagraficaExtendedByCompanyIDAnagrafica(customerId);

                        if (anagraficaResult == null)
                        {
                            throw new WorkflowOperationException(MessageCodesCustomer.ERR_COMPANY_LEGL_RAPP_NOT_FOUND);
                        }
                    }

                    //If not DatiAggiuntivi was found i create a new one with fake data (not null fields)
                    if (anagraficaResult.DatiAggiuntivi == null)
                    {
                        anagraficaDatiAggiuntivi = CustomerOperations.CreateFakeCustomerAdditionalData();
                    }
                    else
                    {
                        anagraficaDatiAggiuntivi = anagraficaResult.DatiAggiuntivi;
                    }

                    //Check if data must be modified
                    CheckIfDataMustBeModified(anagraficaDatiAggiuntivi);

                    //Get Description if necessary
                    GetCodesDescriptionIfNecessaryAndCheck(Parameter);

                    //Map new data
                    anagraficaDatiAggiuntivi.IDAnagrafica = anagraficaResult.Anagrafica.IDAnagrafica;
                    anagraficaDatiAggiuntivi.DataNascita = Parameter.BirthDate;
                    anagraficaDatiAggiuntivi.ComuneNascita = Parameter.BirthCity;
                    anagraficaDatiAggiuntivi.ProvinciaNascita = Parameter.BirthProvince;
                    anagraficaDatiAggiuntivi.StatoNascita = Parameter.BirthCountry;

                    //Make the update
                    var resultUpdate =
                        anagraficaService.UpdateAnagraficaDatiAggiuntivi(new UpdateAnagraficaDatiAggiuntiviRequest()
                        {
                            AnagraficaDatiAggiuntivi = new AnagraficaDatiAggiuntivi
                            {
                                Cognome = anagraficaDatiAggiuntivi.Cognome,
                                ComuneNascita = anagraficaDatiAggiuntivi.ComuneNascita,
                                DataNascita = anagraficaDatiAggiuntivi.DataNascita,
                                DataRilascioDocumento = anagraficaDatiAggiuntivi.DataRilascioDocumento,
                                Email = anagraficaDatiAggiuntivi.Email,
                                EmailCertificata = anagraficaDatiAggiuntivi.EmailCertificata,
                                EnteRilascioDocumento = anagraficaDatiAggiuntivi.EnteRilascioDocumento,
                                Facebook = anagraficaDatiAggiuntivi.Facebook,
                                IDAnagrafica = anagraficaDatiAggiuntivi.IDAnagrafica,
                                IDAnagraficaDatiAggiuntivi = anagraficaDatiAggiuntivi.IDAnagraficaDatiAggiuntivi,
                                IDAnagraficaDocumenti = anagraficaDatiAggiuntivi.IDAnagraficaDocumenti,
                                NumeroDocumento = anagraficaDatiAggiuntivi.NumeroDocumento,
                                ProvinciaNascita = anagraficaDatiAggiuntivi.ProvinciaNascita,
                                Sesso = anagraficaDatiAggiuntivi.Sesso,
                                Skype = anagraficaDatiAggiuntivi.Skype,
                                StatoNascita = anagraficaDatiAggiuntivi.StatoNascita,
                                Twitter = anagraficaDatiAggiuntivi.Twitter
                            },
                            IpRequest = ClientIP
                        });

                    if (resultUpdate.Success)
                    {
                        Result = true;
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

        private void CheckIfDataMustBeModified(ReadModel.AnagraficaDatiAggiuntivi anagraficaDatiAggiuntivi)
        {
            if (anagraficaDatiAggiuntivi.DataNascita != null &&
               !string.IsNullOrEmpty(anagraficaDatiAggiuntivi.ComuneNascita) &&
               !string.IsNullOrEmpty(anagraficaDatiAggiuntivi.ProvinciaNascita) &&
               !string.IsNullOrEmpty(anagraficaDatiAggiuntivi.StatoNascita))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_EXTENDEDDATABIRTH_UPDATE_NOT_ALLOWED);
            }
        }

        private void GetCodesDescriptionIfNecessaryAndCheck(DTO.CustomerContactDataBirth data)
        {
            if (string.IsNullOrEmpty(data.BirthCity) && !string.IsNullOrEmpty(data.BirthCityCode))
            {
                var birthCity = customerReadInterface.GetCityByCode(data.BirthCityCode);
                if (birthCity != null && !string.IsNullOrEmpty(birthCity.NameEnglish))
                {
                    data.BirthCity = birthCity.NameEnglish;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_BIRTHCITYCODE_NOT_EXISTS.AddPar(data.BirthCityCode));
                }
            }
            else if (string.IsNullOrEmpty(data.BirthCity))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_BIRTHCITY_NOT_VALUED);
            }


            if (string.IsNullOrEmpty(data.BirthCountry) && !string.IsNullOrEmpty(data.BirthCountryCode))
            {
                var birthCountry = customerReadInterface.GetCountries(data.BirthCountryCode, false);
                if (birthCountry.Any())
                {
                    data.BirthCountry = birthCountry.FirstOrDefault().NameEnglish;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_BIRTHCOUNTRYCODE_NOT_EXISTS.AddPar(data.BirthCountryCode));
                }
            }
            else if (string.IsNullOrEmpty(data.BirthCountry))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_BIRTHCOUNTRY_NOT_VALUED);
            }

            if (string.IsNullOrEmpty(data.BirthProvince))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_BIRTHPROVINCE_NOT_VALUED);
            }

            if (data.BirthDate == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_BIRTHDATE_NOT_VALUED);
            }

        }

        public override void Reverse()
        {

        }
    }
}
