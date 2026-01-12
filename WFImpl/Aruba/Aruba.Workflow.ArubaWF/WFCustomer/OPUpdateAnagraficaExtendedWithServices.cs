using System;
using System.Configuration;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateAnagraficaExtendedWithServices : OperationBase<DTO.AnagraficaExtendedWithServices, ReadModel.UpdateAnagraficaExtendedWithServicesResult, NullWorkflowOperationValidator<DTO.AnagraficaExtendedWithServices>>
    {


        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateAnagraficaExtendedWithServices(DTO.AnagraficaExtendedWithServices parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                CUST_ReadModelInterface customerReadInterface = new CUST_ReadModelInterface(UserContext);
                var customerId = customerReadInterface.GetCustomerIdByCode(Parameter.CustomerCode);
                var anagraficaResult = customerReadInterface.GetAnagraficaExtendedByIDAnagrafica(customerId);
                UpdateAnagraficaExtendedRequest request = new UpdateAnagraficaExtendedRequest();
                request.IpRequest = ClientIP;
                request.AppRequest = ParentWorkflow.Message.AppName;

                var anagraficaReq = new Anagrafica
                {
                    Abi = anagraficaResult.Anagrafica.Abi,
                    Cab = anagraficaResult.Anagrafica.Cab,
                    Cap = anagraficaResult.Anagrafica.Cap,
                    Cell = anagraficaResult.Anagrafica.Cell,
                    CodCliente = anagraficaResult.Anagrafica.CodCliente,
                    CodClienteDominiAruba = anagraficaResult.Anagrafica.CodClienteDominiAruba,
                    CodFisPi = anagraficaResult.Anagrafica.CodFisPi,
                    CodiceAnagrafico = anagraficaResult.Anagrafica.CodiceAnagrafico,
                    CodiceFiscale = anagraficaResult.Anagrafica.CodiceFiscale,
                    CodicePasspartout = anagraficaResult.Anagrafica.CodicePasspartout,
                    CognomeRs = anagraficaResult.Anagrafica.CognomeRs,
                    Comune = anagraficaResult.Anagrafica.Comune,
                    ContoCorrente = anagraficaResult.Anagrafica.ContoCorrente,
                    Email = anagraficaResult.Anagrafica.Email,
                    Fax = anagraficaResult.Anagrafica.Fax,
                    FlagAzPr = anagraficaResult.Anagrafica.FlagAzPr,
                    FlagRivenditore = anagraficaResult.Anagrafica.FlagRivenditore,
                    IDAnagrafica = anagraficaResult.Anagrafica.IDAnagrafica,
                    IDTipoUtenteAnagrafica = anagraficaResult.Anagrafica.IDTipoUtenteAnagrafica,
                    Importato = anagraficaResult.Anagrafica.Importato,
                    Indirizzo = anagraficaResult.Anagrafica.Indirizzo,
                    Nome = anagraficaResult.Anagrafica.Nome,
                    NomeBanca = anagraficaResult.Anagrafica.NomeBanca,
                    Note = anagraficaResult.Anagrafica.Note,
                    NumeroDocumento = anagraficaResult.Anagrafica.NumeroDocumento,
                    PartitaIva = anagraficaResult.Anagrafica.PartitaIva,
                    Password = anagraficaResult.Anagrafica.Password,
                    PasswordDominiAruba = anagraficaResult.Anagrafica.PasswordDominiAruba,
                    Provincia = anagraficaResult.Anagrafica.Provincia,
                    Realm = anagraficaResult.Anagrafica.Realm,
                    Stato = anagraficaResult.Anagrafica.Stato,
                    Telefono = anagraficaResult.Anagrafica.Telefono,
                    TipoDocumento = anagraficaResult.Anagrafica.TipoDocumento,
                    UserName = anagraficaResult.Anagrafica.UserName,
                    UserPass = anagraficaResult.Anagrafica.UserPass
                };

                request.Anagrafica = anagraficaReq;

                if (anagraficaResult.DatiAggiuntivi != null)
                {
                    var anagraficaDatiAggiuntiviReq = new AnagraficaDatiAggiuntivi()
                    {
                        Cognome = anagraficaResult.DatiAggiuntivi.Cognome,
                        CommLanguage = anagraficaResult.DatiAggiuntivi.CommLanguage,
                        ComuneNascita = anagraficaResult.DatiAggiuntivi.ComuneNascita,
                        DataNascita = anagraficaResult.DatiAggiuntivi.DataNascita,
                        DataRilascioDocumento = anagraficaResult.DatiAggiuntivi.DataRilascioDocumento,
                        Email = anagraficaResult.DatiAggiuntivi.Email,
                        EmailCertificata = anagraficaResult.DatiAggiuntivi.EmailCertificata,
                        EnteRilascioDocumento = anagraficaResult.DatiAggiuntivi.EnteRilascioDocumento,
                        Facebook = anagraficaResult.DatiAggiuntivi.Facebook,
                        IDAnagraficaDocumenti = anagraficaResult.DatiAggiuntivi.IDAnagraficaDocumenti,
                        IDAnagrafica = anagraficaResult.Anagrafica.IDAnagrafica,
                        NumeroDocumento = anagraficaResult.DatiAggiuntivi.NumeroDocumento,
                        ProvinciaNascita = anagraficaResult.DatiAggiuntivi.ProvinciaNascita,
                        Sesso = anagraficaResult.DatiAggiuntivi.Sesso,
                        Skype = anagraficaResult.DatiAggiuntivi.Skype,
                        StatoNascita = anagraficaResult.DatiAggiuntivi.StatoNascita,
                        Twitter = anagraficaResult.DatiAggiuntivi.Twitter,
                        FlagPivaNonDisponibile = anagraficaResult.DatiAggiuntivi.FlagPivaNonDisponibile,
                        FlagEsenteIva = anagraficaResult.DatiAggiuntivi.FlagEsenteIva
                    };

                    request.AnagraficaDatiAggiuntivi = anagraficaDatiAggiuntiviReq;
                    request.LoginRequest = UserContext.UserName;
                }

                var anagraficaService = new ServiceManager().GetAnagraficaService();
                var resultUpdate = anagraficaService.UpdateAnagraficaExtendedWithServices(request,
                                                                                        Parameter.updateAnagrafica,
                                                                                        Parameter.oldFiscalCode,
                                                                                        Parameter.oldVATNumber,
                                                                                        Parameter.oldCustomerType,
                                                                                        Parameter.updateValidazioneFiscale
                                                                                        );

                if (!resultUpdate.Success)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_PUT_ANAGRAFICA_UPDATE_FAILED)
                    {
                        SystemException = new Exception("Anagrafica.asmx UpdateAnagraficaExtendedWithServices() - " + resultUpdate.ResultCode + ": " + resultUpdate.ResultMessage)
                    };
                }

                var listServices = new List<ReadModel.StepAnagraficaUpdate>();

                foreach (var item in resultUpdate.Value)
                {
                    listServices.Add(new ReadModel.StepAnagraficaUpdate()
                    {
                        Message = item.message,
                        Success = item.success,
                        Nome = item.nome.ToString()
                    });
                }

                var updateAnagraficaExtendedWithServicesResult = new ReadModel.UpdateAnagraficaExtendedWithServicesResult();

                updateAnagraficaExtendedWithServicesResult.StepAnagraficaUpdate = listServices;
                Result = updateAnagraficaExtendedWithServicesResult;
            }

            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_UPDATE_ANAGRAFICA_EXTENDED_WITH_SERVICES)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}
