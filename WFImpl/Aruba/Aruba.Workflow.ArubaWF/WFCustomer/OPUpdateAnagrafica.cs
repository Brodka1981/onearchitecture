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
    public class OPUpdateAnagrafica : OperationBase<DTO.Anagrafica, ReadModel.AnagraficaExtended, NullWorkflowOperationValidator<DTO.Anagrafica>>
    {

        private CUST_ReadModelInterface customerReadInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateAnagrafica(DTO.Anagrafica parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var anagrafica = Parameter;
                var anagraficaService = new ServiceManager().GetAnagraficaService();
                customerReadInterface = new CUST_ReadModelInterface(UserContext);
                var anagraficaResult = customerReadInterface.GetAnagraficaByIDAnagrafica(anagrafica.IDAnagrafica);

                if (anagraficaResult != null)
                {
                    UpdateAnagraficaExtendedRequest request = new UpdateAnagraficaExtendedRequest();
                    request.IpRequest = ClientIP;

                    var anagraficaReq = new Anagrafica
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
                    };

                    request.Anagrafica = anagraficaReq;

                    if (anagrafica.DatiAggiuntivi != null)
                    {
                        var anagraficaDatiAggiuntiviReq = new AnagraficaDatiAggiuntivi()
                        {
                            Cognome = anagrafica.DatiAggiuntivi.Cognome,
                            CommLanguage = anagrafica.DatiAggiuntivi.CommLanguage, 
                            ComuneNascita = anagrafica.DatiAggiuntivi.ComuneNascita,
                            DataNascita = anagrafica.DatiAggiuntivi.DataNascita,
                            DataRilascioDocumento = anagrafica.DatiAggiuntivi.DataRilascioDocumento,
                            Email = anagrafica.DatiAggiuntivi.Email,
                            EmailCertificata = anagrafica.DatiAggiuntivi.EmailCertificata,
                            EnteRilascioDocumento = anagrafica.DatiAggiuntivi.EnteRilascioDocumento,
                            Facebook = anagrafica.DatiAggiuntivi.Facebook,
                            IDAnagraficaDocumenti = anagrafica.DatiAggiuntivi.IDAnagraficaDocumenti,
                            IDAnagrafica = anagrafica.IDAnagrafica,
                            NumeroDocumento = anagrafica.DatiAggiuntivi.NumeroDocumento,
                            ProvinciaNascita = anagrafica.DatiAggiuntivi.ProvinciaNascita,
                            Sesso = anagrafica.DatiAggiuntivi.Sesso,
                            Skype = anagrafica.DatiAggiuntivi.Skype,
                            StatoNascita = anagrafica.DatiAggiuntivi.StatoNascita,
                            Twitter = anagrafica.DatiAggiuntivi.Twitter,
                            FlagPivaNonDisponibile = anagrafica.DatiAggiuntivi.FlagPivaNonDisponibile,
                            FlagEsenteIva = anagrafica.DatiAggiuntivi.FlagEsenteIva
                        };

                        request.AnagraficaDatiAggiuntivi = anagraficaDatiAggiuntiviReq;
                    }

                    var resultUpdate = anagraficaService.UpdateAnagraficaExtended(request);

                    if(!resultUpdate.Success)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_PUT_ANAGRAFICA_UPDATE_FAILED)
                        {
                            SystemException = new Exception("Anagrafica.asmx UpdateAnagraficaExtended() - " + resultUpdate.ResultCode + ": " + resultUpdate.ResultMessage)
                        };
                    }

                    Result = customerReadInterface.GetAnagraficaExtendedByIDAnagrafica(anagrafica.IDAnagrafica);
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_PUT_ANAGRAFICA_NOTEXISTS.AddPar(Parameter.IDAnagrafica));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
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
        }
    }
}
