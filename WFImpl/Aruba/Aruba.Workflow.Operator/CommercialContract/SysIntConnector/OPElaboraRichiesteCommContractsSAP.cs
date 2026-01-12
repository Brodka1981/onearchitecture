using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using System;
using System.Collections.Generic;
using System.Linq;
using CC = Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;



namespace Aruba.Workflow.Operator
{
    public class OPElaboraRichiesteCommContractsSAP : OperationBase<DTO.WFElaboraRichiesteCommContractsSAP_Request, ReadModel.WFElaboraRichiesteCommContractsSAP_Response, NullWorkflowOperationValidator<DTO.WFElaboraRichiesteCommContractsSAP_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPElaboraRichiesteCommContractsSAP(DTO.WFElaboraRichiesteCommContractsSAP_Request parameter) : base(parameter)
        {
        }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
        private DTO.CommercialContractFromSAPDefaultValues SAPDefaultValues = new DTO.CommercialContractFromSAPDefaultValues();
        private static CommercialContractSAPStatiRichieste richiestaAperta = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste richiestaChiusa = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste richiestaFallita = new CommercialContractSAPStatiRichieste();
        private static CommContractSAPSequenzaOperazioni sequenzaInserimento = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaModifica = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaDisdetta = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaEstensione = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaSubentro = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaEvasione = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaOperazioni = new CommContractSAPSequenzaOperazioni();
        static OPElaboraRichiesteCommContractsSAP()
        {
            richiestaAperta = SAPHelpers.GetStatoRichiestaAperta();
            richiestaChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            richiestaFallita = SAPHelpers.GetStatoRichiestaFallita();
            sequenzaOperazioni = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.NonDefinita);
            sequenzaInserimento = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.Inserimento);
            sequenzaModifica = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.Modifica);
            sequenzaDisdetta = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.Disdetta);
            sequenzaEstensione = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.Estensione);
            sequenzaSubentro = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.Subentro);
            sequenzaEvasione = SAPHelpers.GetSequenzaOperazioni(CommercialContractFromSAPModalita.Evasione);
        }

        public override void Run()
        {
            int? maxDataToProcess = Parameter.MaxRequestToProcess;
            Result = new ReadModel.WFElaboraRichiesteCommContractsSAP_Response();

            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            SAPDefaultValues = Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractController.GetCommercialContractSAPDefaultValues(UserContext);
            MessageCode processingResult;
            try
            {
                /* GetCommContractSAPRichieste*/
                List<ReadModel.CommContractSAPRichiesteData> dataToProcess = GetDataToProcess(maxDataToProcess);
                processingResult = ProcessData(dataToProcess, maxDataToProcess);
            }
            catch (Exception ex)
            {
                processingResult = CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }
        private List<ReadModel.CommContractSAPRichiesteData> GetDataToProcess(int? maxDataToProcess)
        {
            var dataToProcess = new List<ReadModel.CommContractSAPRichiesteData>();
            dataToProcess = readModelInterface.GetCommercialContractSAPRichieste(idStatiRichiesta: richiestaAperta.IDStatoRichiesta.ToString(), limit: maxDataToProcess);
            if (maxDataToProcess.GetValueOrDefault(0) > 0)
            {
                return dataToProcess.Take(maxDataToProcess.Value).ToList();
            }
            else
            {
                return dataToProcess;
            }
        }

        private MessageCode ProcessData(List<CommContractSAPRichiesteData> unprocessedData, int? maxDataToProcess)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? unprocessedData.Count : (maxDataToProcess.Value > unprocessedData.Count ? unprocessedData.Count : maxDataToProcess.Value);
            WFElaboraRichiesteCommContractsSAP_Response_DataProcessed dataProcessingResult = new WFElaboraRichiesteCommContractsSAP_Response_DataProcessed();

            foreach (ReadModel.CommContractSAPRichiesteData data in unprocessedData)
            {
                dataProcessingResult = initOperationResult(data);

                try
                {
                    CommercialContractFromSAPModalita metodoSAP = (CommercialContractFromSAPModalita)Enum.Parse(typeof(CommercialContractFromSAPModalita), data.Operazione, true);
                    // Verifico il Metodo e richiamo l'operation corrispondente
                    ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed result = new ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed();

                    CommContractSAPOperazione sequenza = new CommContractSAPOperazione();
                   
                    if (getSequenzaElaborazione(metodoSAP, ref sequenzaOperazioni))
                    {
                        sequenza = new CommContractSAPOperazione
                        {
                        IDSequenza = data.IDSequenza.GetValueOrDefault(sequenzaOperazioni.Operazioni[0].IDSequenza-1),
                        NomeSequenza = data.NomeSequenza
                        };

                        getSequenza(ref sequenza, ref sequenzaOperazioni);
                        
                        result = checkMaxTentativi(data, sequenza);
                        if (result.Success)
                        {
                            result = gestisciFlusso(data, ref sequenza);
                        }
                        dataProcessingResult = setOperationResult(data, result);

                    }
                    else
                    {
                        dataProcessingResult.Success = false;
                        dataProcessingResult.Error = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_OPERAZIONE_NOT_EXIST.Message;
                    }
                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                }
                Result.DataProcessed.Add(dataProcessingResult);
            }
            if (Result.DataProcessed.Count == limitDatToCheck && Result.DataProcessed.All(richieste => !richieste.Success) && Result.DataProcessed.Count != 0)
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_BLOCKING;
            }

            if (Result.DataProcessed.Any(richieste => !richieste.Success) && Result.DataProcessed.Count != 0)
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_INCOMPLETE;
            }

            return null;
        }

        private bool getSequenzaElaborazione(CommercialContractFromSAPModalita metodoSAP, ref CommContractSAPSequenzaOperazioni sequenzaOperazioni)
        {
            bool result = false;
            switch (metodoSAP)
            {
                case CommercialContractFromSAPModalita.Inserimento:
                    result = true;
                    sequenzaOperazioni = sequenzaInserimento;
                    break;
                case CommercialContractFromSAPModalita.Modifica:
                    result = true;
                    sequenzaOperazioni = sequenzaModifica;
                    break;
                case CommercialContractFromSAPModalita.Disdetta:
                    result = true;
                    sequenzaOperazioni = sequenzaDisdetta;
                    break;
                case CommercialContractFromSAPModalita.Estensione:
                    result = true;
                    sequenzaOperazioni = sequenzaEstensione;
                    break;
                case CommercialContractFromSAPModalita.Subentro:
                    result = true;
                    sequenzaOperazioni = sequenzaSubentro;
                    break;
                case CommercialContractFromSAPModalita.Evasione:
                    result = true;
                    sequenzaOperazioni = sequenzaEvasione;
                    break;
                default:
                    // error
                    result = false;
                    break;
            }
            return result;
        }

        private WFElaboraRichiesteCommContractsSAP_DataProcessed checkMaxTentativi(CommContractSAPRichiesteData data, CommContractSAPOperazione sequenza)
        {
            var resultStep = initResult(data, sequenza);

            if (data.IDSequenza.HasValue && data.MaxTentativi <= data.NumeroTentativiEseguiti && !data.Eseguita)
            {
                // ho superato il numero massimo di tentativi posso solo chiudere l'elaborazione della richiesta
                resultStep = setResult(data, sequenza, false, richiestaChiusa.StatoRichiesta, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_DO_OPERATION_MAXATTEMPTSEXCEEDED.Message);
                technoCommModelInterface.UpdateCommContractsSAPRichieste(idRichiesta: data.IDRichiesta, idStatoRichiesta: richiestaFallita.IDStatoRichiesta, erroreRichiesta: resultStep.ErrorDescription);
            }
            else
            {
                resultStep = setResult(data, sequenza, true, richiestaAperta.StatoRichiesta, null, string.Empty);
            }
            return resultStep;
        }
        private void getSequenza(ref CommContractSAPOperazione argSequenza, ref CommContractSAPSequenzaOperazioni argSequenzaOperazioni)
        {
            if (string.IsNullOrWhiteSpace(argSequenza.NomeSequenza))
            {
                int idxSeq = argSequenza.IDSequenza;
                if (idxSeq > 0 && idxSeq < argSequenzaOperazioni.TotaleOperazioni)
                {
                    argSequenza = argSequenzaOperazioni.Operazioni.Where(x => x.IDSequenza == idxSeq).FirstOrDefault();
                }
            }
            else
            {
                string nomeSequenza = argSequenza.NomeSequenza;
                argSequenza = argSequenzaOperazioni.Operazioni.Where(x => x.NomeSequenza== nomeSequenza).FirstOrDefault();
            }

        }
        private void getSequenza(ref CommContractSAPOperazione argSequenza, ref CommContractSAPSequenzaOperazioni argSequenzaOperazioni, int idxSeq)
        {
            if (idxSeq >= 0 && idxSeq < argSequenzaOperazioni.TotaleOperazioni)
            {
                argSequenza = argSequenzaOperazioni.Operazioni[idxSeq];
            }
        }
        private void getSequenza(bool? seqSuccessiva, ref CommContractSAPOperazione argSequenzaRes, ref CommContractSAPOperazione argSequenza, ref CommContractSAPSequenzaOperazioni argSequenzaOperazioni)
        {
            int idSequenzaAttuale = argSequenza.IDSequenza;
            string nomeSequenzaAttuale = argSequenza.NomeSequenza;

            if (string.IsNullOrWhiteSpace(argSequenza.NomeSequenza))
            {
                int idxSeq = sequenzaOperazioni.Operazioni.FindIndex(x => x.IDSequenza == idSequenzaAttuale) + (seqSuccessiva.GetValueOrDefault(false) ? +1 : -1);
                getSequenza(ref argSequenzaRes, ref argSequenzaOperazioni, idxSeq);

            }
            else
            {
                int idxSeq = sequenzaOperazioni.Operazioni.FindIndex(x => x.NomeSequenza == nomeSequenzaAttuale) + (seqSuccessiva.GetValueOrDefault(false) ? +1 : -1);
                getSequenza(ref argSequenzaRes, ref argSequenzaOperazioni, idxSeq);
            }
        }
        private ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed initResult(CommContractSAPRichiesteData data, CommContractSAPOperazione sequenza)
        {
            var result = new ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed()
            {
                IDRichiesta = data.IDRichiesta,
                IDOperazione = data.IDOperazione,
                CodiceOperazione = data.CodiceOperazione,
                Operazione = data.Operazione,
                IDContratto = data.IDContratto,
                StatoRichiesta = data.StatoRichiesta,
                IDSequenza = sequenza.IDSequenza,
                NomeSequenza = sequenza.NomeSequenza,
                Success = false,
                ErrorCode = null,
                ErrorDescription = null
            };
            return result;
        }
        private ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed setResult(CommContractSAPRichiesteData data, CommContractSAPOperazione sequenza, bool isOperationOk, string statoRichiesta, int? errorCode, string errorDescription)
        {
            var result = new ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed()
            {
                IDRichiesta = data.IDRichiesta,
                IDOperazione = data.IDOperazione,
                CodiceOperazione = data.CodiceOperazione,
                Operazione = data.Operazione,
                StatoRichiesta = statoRichiesta,
                IDSequenza = sequenza.IDSequenza,
                NomeSequenza = sequenza.NomeSequenza,
                Success = isOperationOk,
                ErrorCode = isOperationOk ? null : errorCode,
                ErrorDescription = isOperationOk ? null : errorDescription
            };
            return result;
        }
        private MessageBrokerResponse ValidateRequest(string parametriRichiesta, int idRichiesta)
        {
            
            DTO.CommercialContractFromSAP_Request contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
            MessageBrokerResponse response = new MessageBrokerResponse();
          
            var validator = new CommercialContractSAPValidator(UserContext);
            var validationResult = validator.Validate(contract, idRichiesta);
            if (validationResult.Count > 0)
            {
                response.Success = false;
                response.Error = new WorkflowOperationException(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED);
                response.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContractFromSAP>(new ReadModel.CommercialContractFromSAP { validationResult = validationResult });
                return response;
            }
            else
            {
                response.Success = true;
                response.ResultValue = parametriRichiesta;
                return response;
            }
        }

        private MessageBrokerResponse InsertContract(string parametriRichiesta)
        {
            DTO.CommercialContract contract =SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContract>(parametriRichiesta);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFInsertCommercialContract", contract, false);
        }

        private MessageBrokerResponse UpdateContract(string parametriRichiesta, CommercialContractSAPSequenzaEsecuzione dettagliSequenzaPrecedente, DTO.ServicesActivity servicesActivity)
        {
         // se vengo dalla insert 
         // altrimenti dai parametri di richiesta
            ReadModel.CommercialContract oldContract = new ReadModel.CommercialContract();
            DTO.CommercialContractFromSAP_Request contract = new DTO.CommercialContractFromSAP_Request();
            int idContratto = 0;
            DTO.CommercialContractUpdate contractToUpdate = new DTO.CommercialContractUpdate();
            int idPrimasequenza = sequenzaOperazioni.Operazioni[0].IDSequenza;
            if (dettagliSequenzaPrecedente.IDEsecuzione > 0 && dettagliSequenzaPrecedente.IDSequenza!=idPrimasequenza)
            {
                //vengo dall'insert quindi recupero i dati dalla sequenza precedente
                oldContract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(parametriRichiesta);
                idContratto = oldContract.ContractId;              
                oldContract = readModelInterface.GetCommercialContract(idContratto);
                contractToUpdate = SAPDataMappingHelper.GetParsedData<ReadModel.CommercialContract, DTO.CommercialContractUpdate>(JsonSerializer.ObjectToString<ReadModel.CommercialContract>(oldContract));
                // edit billing note before update
                contractToUpdate.BillingNote = string.IsNullOrWhiteSpace(contractToUpdate.BillingNote) ? oldContract?.BillingNote ?? null : contractToUpdate?.BillingNote ?? null;
            }
            else
            {
                // vengo dalla modifica diretta
                //devo verificare il tipo di attivita
                contract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                idContratto = contract.idContratto.GetValueOrDefault(0);

                if (servicesActivity.isToUpdate || !servicesActivity.isToEvade)
                {
                    contractToUpdate = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractUpdate>(parametriRichiesta);
                }
                else
                {
                    /* è solo evasione rileggo il contratto per controllare che non sia la prima attivazione */
                    oldContract = readModelInterface.GetCommercialContract(idContratto);

                    if (!oldContract.ContractExpirationDate.HasValue && !oldContract.ContractEffectiveDate.HasValue)
                    {
                        DTO.CommercialContractUpdate newContract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractUpdate>(parametriRichiesta);

                        contractToUpdate = SAPDataMappingHelper.GetParsedData<ReadModel.CommercialContract, DTO.CommercialContractUpdate>(JsonSerializer.ObjectToString<ReadModel.CommercialContract>(oldContract));
                        contractToUpdate.ContractExpirationDate = newContract.ContractExpirationDate;
                        contractToUpdate.ForceNewVersion = false;
                    }
                    else
                        return new MessageBrokerResponse { Success = true, ResultValue = parametriRichiesta };
                }
                // edit billing note before update
                contractToUpdate.BillingNote = string.IsNullOrWhiteSpace(contractToUpdate.BillingNote) ? oldContract?.BillingNote ?? null : contractToUpdate?.BillingNote ?? null;
            }
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFUpdateCommercialContractSAP", contractToUpdate, false);
        }

        private MessageBrokerResponse InvoiceContract(string parametriRichiesta, DTO.ServicesActivity servicesActivity)
        {
            ReadModel.CommercialContract oldContract = new ReadModel.CommercialContract();
            ReadModel.CommercialContract contract = new ReadModel.CommercialContract();
            int idContratto = 0;
            int versionId = 0;
           
            DTO.CommercialContractUpdate contractToUpdate = new DTO.CommercialContractUpdate();
            //vengo dall'update quindi recupero i dati dalla sequenza precedente

            contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(parametriRichiesta);
            idContratto = contract.ContractId;
            versionId = contract.ContractVersionId.GetValueOrDefault();
            oldContract = readModelInterface.GetCommercialContract(idContratto, versionId);
            // se sono qui provengo dall'insert o dall'update 
            bool isContractUpdated = (servicesActivity.isToUpdate || !servicesActivity.isToEvade) ? true : false;



            if (oldContract.IsInvoicingDepartmentOK || !isContractUpdated)
            {
                //non devo fare l'operazione per questa revisione 
                var wfResult = new MessageBrokerResponse
                {
                Success=true,
                ResultValue= JsonSerializer.ObjectToString<ReadModel.CommercialContract>(new ReadModel.CommercialContract { ContractId = idContratto, ContractVersionId = versionId })
                };
                return wfResult;
                   

            }
            else
            {
                
                contractToUpdate = SAPDataMappingHelper.GetParsedData<ReadModel.CommercialContract, DTO.CommercialContractUpdate>(JsonSerializer.ObjectToString<ReadModel.CommercialContract>(oldContract));
                // se il contratto è in bozza dovrò rifare la convalida
                contractToUpdate.IsDraft = oldContract.IsDraft;

                return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractInvoicingSAP", contractToUpdate, false);
            }
        }

        private MessageBrokerResponse InsertServiceItemToEvade(string parametriRichiesta, DTO.ServicesActivity servicesActivity)
        {
            DTO.CommercialContractInsertServiceItemToEvadeSAPRequest contractServiceItemToEvade = new DTO.CommercialContractInsertServiceItemToEvadeSAPRequest();

            if (servicesActivity.isToUpdate)
            {
                contractServiceItemToEvade = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractInsertServiceItemToEvadeSAPRequest>(parametriRichiesta);
            }
            else
            {
                /* è solo evasione */
                return new MessageBrokerResponse { Success = true, ResultValue =JsonSerializer.ObjectToString<bool>(true)};
            }
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractInsertServiceItemToEvadeSAP", contractServiceItemToEvade, false);

        }
        private MessageBrokerResponse DeleteServiceItemToEvade(string parametriRichiesta,  DTO.ServicesActivity servicesActivity)
        {
            DTO.CommercialContractInsertServiceItemToEvadeSAPRequest contractServiceItemToEvade = new DTO.CommercialContractInsertServiceItemToEvadeSAPRequest();
            DTO.CommercialContractFromSAP_Request contract = new DTO.CommercialContractFromSAP_Request();
            DTO.TransationResult tr = new DTO.TransationResult();
            
            try
            {
                if (!servicesActivity.isToEvade)
                {
                    //non devo fare l'operazione per questa revisione 
                    return new MessageBrokerResponse { Success = true, ResultValue = JsonSerializer.ObjectToString<bool>(true) };
                }
                
                contract= SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                
                tr = technoCommModelInterface.CommContractsSAPDeleteServiceItemToEvade(idContratto:contract.idContratto.GetValueOrDefault(0),evadedItems:true);
                if (tr.ReturnValue >= 0)
                {
                    return new MessageBrokerResponse { Success = true, ResultValue = JsonSerializer.ObjectToString<bool>(true) };
                }
                else
                {
                    // se c'è un errore interrompo
                    return new MessageBrokerResponse
                    {
                        Success = false,
                        ResultValue = JsonSerializer.ObjectToString<bool>(false),
                        Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_DELETESERVICEITEMTOEVADE_FAILED, new SAPHelpers.CustomException(tr.DescErrore, tr.ReturnValue))

                    };
                }
                
            }
            catch (Exception ex)
            {

                return new MessageBrokerResponse
                {
                    Success = false,
                    ResultValue = JsonSerializer.ObjectToString<bool>(false),
                    Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_DELETESERVICEITEMTOEVADE_FAILED, ex)
                };

            }
        }

       
        private MessageBrokerResponse SetContractDate(string parametriRichiesta)
        {
            DTO.CommercialContractFromSAP_Request contract = new DTO.CommercialContractFromSAP_Request();

            DTO.WFCommContractsSAPFixContractDate_Request contractToFix = new DTO.WFCommContractsSAPFixContractDate_Request();
            // prendo comunque i dati dai parametri iniziali 
            contract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
            contractToFix = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.WFCommContractsSAPFixContractDate_Request>(parametriRichiesta);

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommContractsSAPFixContractDate", contractToFix, false);
        }

        /*private MessageBrokerResponse SetContractDate(string parametriRichiesta, CommercialContractSAPSequenzaEsecuzione dettagliSequenzaPrecedente, DTO.ServicesActivity servicesActivity)
        {
           
            ReadModel.CommercialContract oldContract = new ReadModel.CommercialContract();

            DTO.CommercialContractFromSAP_Request contract = new DTO.CommercialContractFromSAP_Request();
            int idContratto = 0;
            DTO.CommercialContractUpdate contractToUpdate = new DTO.CommercialContractUpdate();
            //int idPrimasequenza = sequenzaOperazioni.Operazioni[0].IDSequenza;
          
            //solo per la prima Evasione - in questo caso non posso forzare l'update perchè creerebbe una nuova revisione

            DTO.TransationResult tr = new DTO.TransationResult();
            bool skypOperation = false;

            try
            {
                //devo verificare il tipo di attivita 
                contract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                idContratto = contract.idContratto.GetValueOrDefault(0);

                if (!servicesActivity.isToEvade || servicesActivity.isToUpdate)
                {
                    skypOperation = true;
                }
                else
                {
        */
                    /* rileggo il contratto per controllare che non sia la prima attivazione */
          /*          oldContract = readModelInterface.GetCommercialContract(idContratto);

                    if (!oldContract.ContractExpirationDate.HasValue && !oldContract.ContractEffectiveDate.HasValue)
                    {
                        var ccHelper = new CC.CommercialContractHelpers();
                        DTO.CommercialContractUpdate newContract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractUpdate>(parametriRichiesta);
                        //verifico se la da scadenza è cambiata per valorizzare ForcedActivationDate
                        if (oldContract.ForcedActivationDate.HasValue) newContract.ForcedActivationDate = oldContract.ForcedActivationDate.Value;

                        DateTime ForcedActivationDate = newContract.ContractExpirationDate.Value.AddMonths(-(int)newContract.ContractDurationMonth);
        */            
        /* questo controllo per ora non ha senso ma servirà per gi casi diversi dalla prima evasione */
          /*              if (ForcedActivationDate != newContract.ForcedActivationDate.GetValueOrDefault() && ForcedActivationDate!= oldContract.ContractEffectiveDate.GetValueOrDefault())
                        {
                            newContract.ForcedActivationDate = ForcedActivationDate;
                        }

                        DateTime? newExpirationDate = newContract.ForcedActivationDate.HasValue || oldContract.ForcedActivationDate.HasValue ? newContract.ContractExpirationDate.Value : ccHelper.GetNewExpirationDate(newContract);
                        contractToUpdate = SAPDataMappingHelper.GetParsedData<ReadModel.CommercialContract, DTO.CommercialContractUpdate>(JsonSerializer.ObjectToString<ReadModel.CommercialContract>(oldContract));
                        contractToUpdate.ContractDurationMonth = newContract.ContractDurationMonth;
                        contractToUpdate.ForcedActivationDate = newContract.ForcedActivationDate;
                        contractToUpdate.ContractExpirationDate = newContract.ContractExpirationDate;
                        contractToUpdate.ForceNewVersion = false;

                    }
                    else
                    {
                        skypOperation = true;
                    }
                    if (skypOperation)
                    {
                        //non devo fare l'operazione per questa revisione 
                        return new MessageBrokerResponse { Success = true, ResultValue = parametriRichiesta };
                    }
                    tr = technoCommModelInterface.CommContractSAPFixContractDate(idContratto: contract.idContratto.GetValueOrDefault(0), idVersione: contractToUpdate.ContractVersionId,
                     contractDurationMonth: contractToUpdate.ContractDurationMonth, contractExpirationDate: contractToUpdate.ContractExpirationDate, forcedActivationDate: contractToUpdate.ForcedActivationDate, forceNewVersion: contractToUpdate.ForceNewVersion, modifiedBy: UserContext.UserName, modifiedOn: DateTime.UtcNow);
                    if (tr.ReturnValue >= 0)
                    {
                        return new MessageBrokerResponse { Success = true, ResultValue = parametriRichiesta };
                    }
                    else
                    {
                        // se c'è un errore interrompo
                        return new MessageBrokerResponse
                        {
                            Success = false,
                            ResultValue = parametriRichiesta,
                            Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_FAILED, new SAPHelpers.CustomException(tr.DescErrore, tr.ReturnValue))

                        };
                    }


                }
                return new MessageBrokerResponse { Success = true, ResultValue = parametriRichiesta };



            }
            catch (Exception ex)
            {

                return new MessageBrokerResponse
                {
                    Success = false,
                    ResultValue = parametriRichiesta,
                    Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_DELETESERVICEITEMTOEVADE_FAILED, ex)
                };

            }
        }*/
        private MessageBrokerResponse EvadeContract(string parametriRichiesta, CommercialContractSAPSequenzaEsecuzione dettagliSequenzaPrecedente, DTO.ServicesActivity servicesActivity,CommercialContractFromSAPModalita metodoSAP)
        {
            MessageBrokerResponse wfResponse = new MessageBrokerResponse();
            List<DTO.CommercialContractEvasion> contractToEvadeList = new List<DTO.CommercialContractEvasion>();
            int contaEvasioni = 0;
            // se vengo dalla modifica 
            // altrimenti dai parametri di richiesta
            ReadModel.CommercialContract oldContract = new ReadModel.CommercialContract();
            DTO.CommercialContractFromSAP_Request contract = new DTO.CommercialContractFromSAP_Request();
            int idContratto = 0;
            int idPrimasequenza = sequenzaOperazioni.Operazioni[0].IDSequenza;

            if (!servicesActivity.isToEvade)
            {
                //non devo fare l'operazione per questa revisione 
                var wfResult = new MessageBrokerResponse
                {
                    Success = true,
                    ResultValue = JsonSerializer.ObjectToString<bool>(true)
                };
                return wfResult;
            }
            else
            {

                //Contratto in arrivo dalla richiesta
                var parsedContract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                
                if (dettagliSequenzaPrecedente.IDEsecuzione > 0 && dettagliSequenzaPrecedente.IDSequenza != idPrimasequenza && metodoSAP != CommercialContractFromSAPModalita.Evasione)
                {
                    //vengo dalla modifica quindi recupero i dati dalla sequenza precedente
                    oldContract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(parametriRichiesta);
                    idContratto = oldContract.ContractId;             
                }
                else
                {   // vengo dalla evasione diretta
                    contract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                    idContratto = contract.idContratto.GetValueOrDefault(0);
                }
                oldContract = readModelInterface.GetCommercialContract(idContratto);
                /* raggruppare le evasioni per data*/
                contractToEvadeList = SAPDataMappingHelper.GetParsedDataEvasion(oldContract, servicesActivity);
                if (contractToEvadeList.Count > 0)
                foreach (var contractToEvade in contractToEvadeList)
                {
                    wfResponse = ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractEvasion", contractToEvade, false);
                    if (wfResponse.Success)
                        contaEvasioni++;
                    else
                        break;
                }
                if (contaEvasioni < contractToEvadeList.Count)
                {
                    wfResponse.Success = false;
                    // verificare gli errori di ritorno
                }
                else
                {
                    wfResponse.Success = true;
                }

                //we evade past contract version to realign the contract
                var allContractEvasion = readModelInterface.GetCommercialContractEvasionVersions(idContratto);
                foreach (var pastContract in allContractEvasion)
                {
                    //we only have to evade past contract version and only if the main evasion is successfull
                    if (wfResponse.Success)
                    {
                        DTO.CommercialContractEvasion pastContractEvasion = new DTO.CommercialContractEvasion();
                        pastContractEvasion.ContractId = idContratto;
                        pastContractEvasion.EvasionDate = DateTime.Now;
                        pastContractEvasion.VersionId = pastContract.VersionId;
                        pastContractEvasion.ServiceItemsToEvade = new List<DTO.ServiceItemToEvade>();
                        var pastevasionData = readModelInterface.GetCommercialContractEvasionData(parsedContract.codiceContratto, (int)pastContract.VersionId);
                        foreach (var evasionService in pastevasionData)
                        {
                            var serviceToEvade = parsedContract.serviziContratto.Where(x => x.posizioneSAP == evasionService.IDPosizioneSAP).FirstOrDefault();
                            if (serviceToEvade != null)
                            {
                                foreach (var evasionServiceItem in evasionService.Items)
                                {
                                    var itemToEvade = serviceToEvade.items.Where(x => x.posizioneSAP == evasionServiceItem.IDPosizioneSAP && x.tipoAttivita == "A").FirstOrDefault();
                                    if (itemToEvade != null && evasionServiceItem.CanEvadeItem)
                                    {
                                        pastContractEvasion.ServiceItemsToEvade.Add(new DTO.ServiceItemToEvade()
                                        { ServiceId = evasionService.ServiceId, ServiceItemId = evasionServiceItem.ServiceItemId });
            }
                                }
                            }
                        }

                        if (pastContractEvasion.ServiceItemsToEvade.Count > 0)
                        {
                            var validator = new Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractEvasionValidator(UserContext);
                            var validationResult = validator.ValidateEvasion(pastContractEvasion);

                            if (validationResult.IsSuccess)
                            {
                                var workflowResponse = ExecuteWorkflow<DTO.CommercialContractEvasion>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractEvasion", pastContractEvasion, false);
                            }
                            else
                            {
                                wfResponse.Success = false;
                                // verificare gli errori di ritorno
                            }
                        }
                    }
                }
            }
            return wfResponse;
        }

        private MessageBrokerResponse UpdateStatusContract(string parametriRichiesta)
        {
            DTO.ChangeContractStatusRequest contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.ChangeContractStatusRequest>(parametriRichiesta);

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFUpdateCommercialContractStatus", contract, false);
        }
        private MessageBrokerResponse RenewOrder(string parametriRichiesta)
        {
            DTO.CommercialContractToProcess contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractToProcess>(parametriRichiesta);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSaveOrderCommercialContract", contract, false);
        }
        private MessageBrokerResponse RenewContract(string parametriRichiesta)
        {
            DTO.ContractRenewPar contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.ContractRenewPar>(parametriRichiesta);

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractRenew", contract, false);
        }
        private MessageBrokerResponse InsertContractMigration(string parametriRichiesta)
        {
            //WFInsertContractMigrationSAP
            MessageBrokerResponse response = new MessageBrokerResponse();
            DTO.InsertCommercialContractMigrationSAPRequest contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.InsertCommercialContractMigrationSAPRequest>(parametriRichiesta);
            response= ExecuteWorkflow("Aruba.WorkFlow.Operator", "Aruba.Workflow.Operator.WFInsertContractMigrationSAP", contract, false);
            if (response.Success)
            {
                response.ResultValue = parametriRichiesta;
            }          
            return response;
        }
        private MessageBrokerResponse MigrateContract(string parametriRichiesta)
        {
            //WFMigrateContract
            //DTO.MigrateCommercialContractRequest, ReadModel.CommercialContractNullWorkflowResult, 
            MessageBrokerResponse response = new MessageBrokerResponse();

            DTO.MigrateCommercialContractRequest contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.MigrateCommercialContractRequest>(parametriRichiesta);
            response = ExecuteWorkflow("Aruba.WorkFlow.Operator", "Aruba.Workflow.Operator.WFMigrateContract", contract, false);
            if (response.Success)
            {
                DTO.CommercialContractFromSAP_Request request  = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                ReadModel.CommercialContract resultContract  = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(response.ResultValue, null, null, null);
                request.migratedContractId = resultContract.ContractId;
                response.ResultValue = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            }
            return response;
        }

        private MessageBrokerResponse DeleteContractMigrationCorrelationData(string parametriRichiesta)
        {

            //WFCommercialContractDeleteSubentriPosizioniSAP
            DTO.CommercialContractDeleteSubentriPosizioniSAP contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractDeleteSubentriPosizioniSAP>(parametriRichiesta);
            return ExecuteWorkflow("Aruba.WorkFlow.Operator", "Aruba.Workflow.Operator.WFCommercialContractDeleteSubentriPosizioniSAP", contract, false);
        }
        private WFElaboraRichiesteCommContractsSAP_Response_DataProcessed setOperationResult(CommContractSAPRichiesteData data, WFElaboraRichiesteCommContractsSAP_DataProcessed operationResult)
            {
                var dataResult = new ReadModel.WFElaboraRichiesteCommContractsSAP_Response_DataProcessed
                {
                    IDRichiesta = data.IDRichiesta,
                    IDOperazione = data.IDOperazione,
                    CodiceOperazione = data.CodiceOperazione,
                    Operazione = data.Operazione,
                    IDContratto = operationResult.IDContratto,
                    CodiceContratto = data.CodiceContratto,
                    StatoRichiesta = operationResult.StatoRichiesta,
                    IDSequenza = operationResult.IDSequenza,
                    NomeSequenza = operationResult.NomeSequenza,
                    Success = operationResult.Success,
                    Error = operationResult.ErrorDescription
                };
            //Error = !result.Success ? string.Format("{0} - {1}", result.Error.Message, result.Error.SystemException.ToStringEx()) : string.Empty,

            return dataResult;
            }
        private WFElaboraRichiesteCommContractsSAP_Response_DataProcessed initOperationResult(CommContractSAPRichiesteData data)
        {
            var dataResult = new ReadModel.WFElaboraRichiesteCommContractsSAP_Response_DataProcessed
            {
                IDRichiesta = data.IDRichiesta,
                IDOperazione = data.IDOperazione,
                CodiceOperazione = data.CodiceOperazione,
                Operazione = data.Operazione,
                IDContratto = data.IDContratto,
                CodiceContratto = data.CodiceContratto,
                StatoRichiesta = data.StatoRichiesta,
                IDSequenza = data.IDSequenza,
                NomeSequenza = data.NomeSequenza,
                Success = false
            };
            return dataResult;
        }

        private ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed gestisciFlusso(CommContractSAPRichiesteData data, ref CommContractSAPOperazione sequenza)
        {

            var resultStep = initResult(data, sequenza);
            string parametriRichiesta = data.ParametriRichiesta;
            bool flussoInizializzato = false;
            bool sequenzaInizializzata = false;
            int idSequenzaIniziale = sequenza.IDSequenza;
            string nomeSequenzaIniziale = sequenza.NomeSequenza;
            int idPrimaSequenza = sequenzaOperazioni.Operazioni[0].IDSequenza;
            int idUltimaSequenza = sequenzaOperazioni.Operazioni[sequenzaOperazioni.TotaleOperazioni-1].IDSequenza;
            try
            {
                DTO.ServicesActivity servicesActivity =SAPHelpers.SetServicesActivity(parametriRichiesta);

                if (idSequenzaIniziale < idPrimaSequenza) // il processo non è iniziato 
                {
                    idSequenzaIniziale = idPrimaSequenza;
                    sequenza.IDSequenza = idPrimaSequenza;
                    sequenza.NomeSequenza = "";
                    getSequenza(ref sequenza, ref sequenzaOperazioni);
                    resultStep = inizializzaSequenza(data, sequenza);
                    if (resultStep.Success)
                    {
                        flussoInizializzato = true;                     
                    }
                }
                else
                {
                    // se è iniziato ma è chiusa  passo a quella successiva 
                   
                    if (data.Eseguita)
                    {
                        var sequenzasuccessiva = sequenza;
                        getSequenza(true,ref sequenzasuccessiva, ref sequenza, ref sequenzaOperazioni);
                        idSequenzaIniziale = sequenzasuccessiva.IDSequenza;
                        resultStep = inizializzaSequenza(data, sequenzasuccessiva);
                        if (resultStep.Success)
                        {
                            flussoInizializzato = true;
                        }
                    }
                    else
                    {
                        flussoInizializzato = true; 
                    }
                    
                }
                if (flussoInizializzato)
                {
                    // ciclo dalla sequenza.IDSequenza in cui sono fino alla fine delle operazioni
                    foreach(CommContractSAPOperazione sequenzaIterata in sequenzaOperazioni.Operazioni.Where(x => x.IDSequenza>=idSequenzaIniziale))
                    {
                        

                        sequenzaInizializzata = false;
                        sequenza = sequenzaIterata;
                        
                        int idSequenza = sequenza.IDSequenza;

                        if (idSequenza > idSequenzaIniziale) // devo inizializzare la sequenza successiva
                        {
                            resultStep = inizializzaSequenza(data, sequenza);
                            if (resultStep.Success)
                            {
                                sequenzaInizializzata = true;
                            }
                        }
                        else
                        { /* è stata inizializzata fuori dal ciclo  o nella elaborazione precedente */
                            sequenzaInizializzata = true;
                        }
                        if (sequenzaInizializzata) // eseguo l'operazione
                            resultStep = elaboraFlusso(data, servicesActivity, ref sequenza);
                        //devo controllare che sia ok prima di procedere con l'operazione successiva
                        if (!resultStep.Success)
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, sequenza, false, richiestaChiusa.StatoRichiesta, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED, ex).Message);
            }
            return resultStep;
        }
        private ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed elaboraFlusso(CommContractSAPRichiesteData data, DTO.ServicesActivity servicesActivity, ref CommContractSAPOperazione sequenza)
        {
            var resultStep = initResult(data, sequenza);
            
            DTO.CommercialContractFromSAP_Request paramData = new DTO.CommercialContractFromSAP_Request();// da rivedere in base al wf da elaborare
            string parametriRichiesta = null;
            string richiestaOriginale = data.ParametriRichiesta;
            bool esisteFlusso = false;
            bool sequenzaEseguita = false;
            int erroreWFCodice = 0;
            string erroreWFMessaggio = string.Empty;
            string erroreWFFixContractDate = string.Empty;
            string parametriRisposta = string.Empty;
            int idEsecuzione = 0;
            string codiceContratto = data.CodiceContratto;
            int idContratto = data.IDContratto;
            int idVersione = data.IDVersione;
            CommercialContractFromSAPModalita metodoSAP = (CommercialContractFromSAPModalita)Enum.Parse(typeof(CommercialContractFromSAPModalita), data.Operazione, true);

            CommContractSAPOperazione sequenzaPrecedente = initSequenza();
            ReadModel.CommercialContractSAPSequenzaEsecuzione dettagliSequenza = new ReadModel.CommercialContractSAPSequenzaEsecuzione();
            ReadModel.CommercialContractSAPSequenzaEsecuzione dettagliSequenzaPrecedente = new ReadModel.CommercialContractSAPSequenzaEsecuzione();
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
           
       
            try
            {
                getSequenza(false,ref sequenzaPrecedente, ref sequenza, ref sequenzaOperazioni);
                dettagliSequenza = readModelInterface.GetCommercialContractSAPSequenzaEsecuzione(data.IDRichiesta, sequenza.IDSequenza);
                ReadModel.CommercialContract contract = new ReadModel.CommercialContract();
                CommercialContractFromSAP resultValidation = new CommercialContractFromSAP();
                if (dettagliSequenza.IDEsecuzione > 0)
                {
                    idEsecuzione = dettagliSequenza.IDEsecuzione;
                    // esiste la sequenza precedente sono in fase intermedia o nella fase finale  --> leggo i parametri dalla fase precedente
                    dettagliSequenzaPrecedente = readModelInterface.GetCommercialContractSAPSequenzaEsecuzione(data.IDRichiesta, sequenzaPrecedente.IDSequenza);
                    // se non esiste la sequenza precedente sono in fase 1  --> leggo i parametri dalla  richiesta iniziale
                    parametriRichiesta = dettagliSequenzaPrecedente.IDEsecuzione > 0 ? dettagliSequenzaPrecedente.ParametriRisposta : richiestaOriginale;

                    // elaboro il WF di riferimento 
                    switch (sequenza.NomeSequenza)
                    {
                        case "CommercialContractSAPValidator":
                            wfResult = ValidateRequest(parametriRichiesta,data.IDRichiesta);
                            esisteFlusso = true;
                            /* 
                             * Success = false -> ResultValue = ReadModel.CommercialContractFromSAP { validationResult = validationResult }
                             * Success = true  -> ResultValue = parametriRichiesta (DTO.CommercialContractFromSAP_Request)
                             */
                            if (wfResult.Success)
                            {
                                /*
                                 * NB in caso di Subentro il CodiceContratto va cercato all'interno dei ServiziContratto 
                                 */
                                if(metodoSAP.Equals(CommercialContractFromSAPModalita.Subentro))
                                {
                                    DTO.CommercialContractFromSAP_Request tempcontract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                                    codiceContratto = SAPDataMappingHelper.getListaContrattiDiRiferimento(tempcontract.serviziContratto).FirstOrDefault();
                                }
                                contract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                idVersione = contract !=null ? contract.ContractVersionId.GetValueOrDefault(1) : 1;

                            }
                            else
                            {
                                resultValidation = SAPDataMappingHelper.GetParsedValidationResult<ReadModel.CommercialContractFromSAP>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                resultValidation.idRichiesta = data.IDRichiesta;
                            }

                            break;
                        case "WFInsertCommercialContract":
                            
                            wfResult = InsertContract(parametriRichiesta);
                            esisteFlusso = true;
                           
                            if (wfResult.Success)
                            {
                                contract =  SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue,idContratto, idVersione, codiceContratto);
                                idVersione = contract != null ? contract.ContractVersionId.GetValueOrDefault(1) : 1;
                                idContratto = contract != null ? contract.ContractId : data.IDContratto;
                            }
                            break;
                        case "WFUpdateCommercialContractSAP":
                            
                            wfResult = UpdateContract(parametriRichiesta,dettagliSequenzaPrecedente,servicesActivity);
                            esisteFlusso = true;
                       
                            if (wfResult.Success)
                            {                            
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);

                            }
                            break;
                        case "WFCommercialContractInvoicingSAP":
                            if (dettagliSequenzaPrecedente.IDEsecuzione > 0)
                            {
                                wfResult = InvoiceContract(parametriRichiesta, servicesActivity);
                                esisteFlusso = true;
                            }                         
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                            }
                            break;
                        case "WFCommercialContractInsertServiceItemToEvadeSAP":
                            wfResult = InsertServiceItemToEvade(richiestaOriginale, servicesActivity);

                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);

                            }
                            break;
                        case "WFCommContractsSAPFixContractDate":
                            wfResult = SetContractDate(richiestaOriginale);
                            esisteFlusso = true;
                            var wfResultValue = JsonSerializer.StringToObject<ReadModel.WFCommContractsSAPFixContractDate_Response>(wfResult.ResultValue.ToString());
                            if(wfResultValue!=null)
                            {
                                if (wfResultValue.DataProcessed.Any(x => x.ContractId == idContratto))
                                    {
                                    wfResultValue.DataProcessed.Where(x => x.ContractId == idContratto).ToList().ForEach(x =>
                                    {
                                        wfResult.Success = x.Success;
                                        erroreWFFixContractDate = x.Error;
                                    });
                                }
                            }
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<WFCommContractsSAPFixContractDate_Response>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                            }
                            break;
                        case "WFContractEvasion":
                            // aggiungere il controllo sulla provenienza
                            if (dettagliSequenzaPrecedente.IDEsecuzione > 0)
                            {
                                if (metodoSAP == CommercialContractFromSAPModalita.Evasione)
                                    parametriRichiesta = richiestaOriginale;

                                wfResult = EvadeContract(parametriRichiesta, dettagliSequenzaPrecedente, servicesActivity,metodoSAP);
                                esisteFlusso = true; 
                            }
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                            }
                            break;
                        case "WFCommercialContractDeleteServiceItemToEvadeSAP":

                            if (dettagliSequenzaPrecedente.IDEsecuzione > 0)
                            {
                                wfResult = DeleteServiceItemToEvade(richiestaOriginale, servicesActivity);
                                esisteFlusso = true;
                            }
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }

                            break;
                        case "WFUpdateCommercialContractStatus":
                            wfResult = UpdateStatusContract(parametriRichiesta);
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                 contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;
                        case "WFSaveOrderCommercialContract":
                            wfResult = RenewOrder(parametriRichiesta);
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContractOrdersResult>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                //, 
                            }
                            break;
                        /*case "WFContractRenew": 
                            wfResult = RenewContract(parametriRichiesta);
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                 contract = SAPDataMappingHelper.GetParsedResult<ReadModel.ContractRenewResult>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;
                        */
                        case "WFInsertContractMigrationSAP":
                            wfResult = InsertContractMigration(parametriRichiesta);
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {//da rivedere
                                DTO.CommercialContractFromSAP_Request tempcontract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                                codiceContratto = SAPDataMappingHelper.getListaContrattiDiRiferimento(tempcontract.serviziContratto).FirstOrDefault();
                                contract = SAPDataMappingHelper.GetParsedResult<DTO.CommercialContractFromSAP_Request>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;
                        case "WFMigrateContract":
                            wfResult = MigrateContract(parametriRichiesta);
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;
                        case "WFCommercialContractDeleteSubentriPosizioniSAP":
                            wfResult = DeleteContractMigrationCorrelationData(parametriRichiesta);
                            esisteFlusso = true;
                            if(wfResult.Success)
                            {//da rivedere 
                                DTO.CommercialContractFromSAP_Request request = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
                                var migratedContractId = request.migratedContractId != null ? request.migratedContractId : idContratto;
                                contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, migratedContractId, idVersione, codiceContratto);
                            }
                            break;
                        default:
                            break;
                    };
                     
                    if (esisteFlusso)
                    {
                        // salvo i parametri di risposta per la fase successiva
                       
                        sequenzaEseguita = wfResult.Success;
                        erroreWFCodice = !wfResult.Success ? wfResult.Error.HResult : 0;
                        erroreWFMessaggio = !wfResult.Success ? CC.ExceptionHelper.GetMessage(wfResult.Error) : string.Empty;

                        if ( sequenza.NomeSequenza.Equals("WFCommContractsSAPFixContractDate") && !String.IsNullOrWhiteSpace(erroreWFFixContractDate) && !wfResult.Success)
                        {
                            erroreWFMessaggio = string.Format("[Message]: {0}, [SetContractDateError]: {1}", wfResult.Error.Message, erroreWFFixContractDate);
                        }

                        if (sequenzaEseguita)
                        {
                            if (contract != null)
                            {
                                idContratto = contract.ContractId;
                                idVersione = contract.ContractVersionId.GetValueOrDefault(1);
                                codiceContratto = contract.ContractCode;

                            } 
                            data.IDContratto = idContratto;
                            data.IDVersione = idVersione;
                            parametriRisposta = wfResult.ResultValue;
                            resultStep = consolidaSequenza(data, ref sequenza, parametriRisposta, sequenzaEseguita, dettagliSequenza.NumeroTentativi + 1, string.Empty);
                        }
                        else
                        {
                           
                            if (resultValidation.idRichiesta.GetValueOrDefault(0) == data.IDRichiesta)
                            {
                                // per la validazione devo gestire l'eccezione del Result
                                erroreWFMessaggio = string.Format("[Message]: {0}, [ValidationResult]: {1}", wfResult.Error.Message, JsonSerializer.ObjectToString(resultValidation.validationResult)); 
                                parametriRisposta = wfResult.ResultValue;
                                resultStep = setResult(data, sequenza, sequenzaEseguita, data.StatoRichiesta, erroreWFCodice, erroreWFMessaggio);

                                consolidaSequenza(data, ref sequenza, parametriRisposta, sequenzaEseguita, dettagliSequenza.NumeroTentativi + 1, erroreWFMessaggio);                     
                            }
                            else
                            {
                            
                                resultStep = setResult(data, sequenza, sequenzaEseguita, data.StatoRichiesta, erroreWFCodice, erroreWFMessaggio);
                                aggiornaTentativi(data, sequenza, erroreWFMessaggio);
                            }
                        }

                    }
                    else
                    {
                        //non ho chiamato nessun Wf
                        //
                        erroreWFCodice = -1;
                        erroreWFMessaggio = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTEXECUTED.AddPar(sequenza.NomeSequenza).Message;
                        resultStep = setResult(data, sequenza, sequenzaEseguita, data.StatoRichiesta, erroreWFCodice, erroreWFMessaggio);
                        aggiornaTentativi(data, sequenza, erroreWFMessaggio);

                    }
                    // Sono in fase finale --> chiudo anche l'elaborazione
                    if (resultStep.Success && sequenzaEseguita && (sequenza.IDSequenza == sequenzaOperazioni.Operazioni[sequenzaOperazioni.TotaleOperazioni-1].IDSequenza))
                    {
                        technoCommModelInterface.UpdateCommContractsSAPRichieste(idRichiesta: data.IDRichiesta, idStatoRichiesta: richiestaChiusa.IDStatoRichiesta, idContratto:idContratto, idVersione: idVersione);
                        resultStep.StatoRichiesta= richiestaChiusa.StatoRichiesta;
                    }
                    else
                    {
                        /* aggiorno il codice contratto e la versione per la creazione dopo la creazione */
                        if(resultStep.Success && sequenzaEseguita && metodoSAP==CommercialContractFromSAPModalita.Inserimento &&  sequenza.IDSequenza==sequenzaInserimento.Operazioni[1].IDSequenza)
                            technoCommModelInterface.UpdateCommContractsSAPRichieste(idRichiesta: data.IDRichiesta, idContratto:data.IDContratto, idVersione:data.IDVersione);
                    }
                    /* verificare se chiudere qui la sequenza per numero tentativi superati */
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, sequenza, false, data.StatoRichiesta, ex.HResult, CC.ExceptionHelper.GetMessage(ex));
                aggiornaTentativi(data, sequenza, string.IsNullOrWhiteSpace(erroreWFMessaggio)? "Message : " + ex.Message + "Stacktrace: " + ex.StackTrace : erroreWFMessaggio);
            }

            return resultStep;
         }

        private CommContractSAPOperazione initSequenza( )
        {
            CommContractSAPOperazione argSequenza = new CommContractSAPOperazione
            {
                IDSequenza = -1,
                NomeSequenza = String.Empty
            };

            return argSequenza;
        }

        private WFElaboraRichiesteCommContractsSAP_DataProcessed inizializzaSequenza(CommContractSAPRichiesteData data, CommContractSAPOperazione sequenza)
        {
        
            var resultStep = initResult(data, sequenza);
            ReadModel.CommercialContractSAPSequenzaEsecuzione dettagliSequenza = new ReadModel.CommercialContractSAPSequenzaEsecuzione();
            string parametriRisposta = string.Empty;
            int idEsecuzione = 0;
            try
            {
                dettagliSequenza = readModelInterface.GetCommercialContractSAPSequenzaEsecuzione(data.IDRichiesta,sequenza.IDSequenza);

                if (dettagliSequenza.IDEsecuzione <= 0)
                {
                    idEsecuzione = technoCommModelInterface.InsertCommContractsSAPSequenzaEsecuzione(data.IDRichiesta, sequenza.IDSequenza, sequenza.NomeSequenza, parametriRisposta);
                    if (idEsecuzione > 0)
                    {
                        resultStep.Success = true;
                    }
                    else
                    {
                       //Errore inizializzazione Sequenza operazioni
                        resultStep = setResult(data, sequenza, false, data.StatoRichiesta, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED.Message);

                    }
                }
                else
                {
                    resultStep.Success = true;
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, sequenza, false, data.StatoRichiesta, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED, ex).Message);

                aggiornaTentativi(data, sequenza, ex.Message);
            }

            return resultStep;

        }
        private ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed aggiornaTentativi(CommContractSAPRichiesteData data, CommContractSAPOperazione sequenza, string messaggioElaborazione)
        {
            // devo passare il numero di tentativi
            var resultStep = initResult(data, sequenza);
            try
            {
                technoCommModelInterface.SetCommContractsSAPTentativiEsecuzione(data.IDRichiesta,sequenza.IDSequenza, sequenza.NomeSequenza, messaggioElaborazione);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, sequenza, false, data.StatoRichiesta, ex.HResult, ex.Message);
            }

            return resultStep;
        }
        private ReadModel.WFElaboraRichiesteCommContractsSAP_DataProcessed consolidaSequenza(CommContractSAPRichiesteData data, ref CommContractSAPOperazione sequenza, string parametriRisposta, bool eseguita, int numeroTentativi, string messaggioElaborazione)
        {
            var resultStep = initResult(data, sequenza);
            try
            {
                technoCommModelInterface.UpdateCommContractsSAPSequenzaEsecuzione(data.IDRichiesta, sequenza.IDSequenza, eseguita == true ? 1 : 0, numeroTentativi, sequenza.NomeSequenza, parametriRisposta, messaggioElaborazione);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, sequenza, false, data.StatoRichiesta, ex.HResult, ex.Message);
            }

            return resultStep;
        }
       
        public override void Reverse()
        {
          
        }
    }
}
