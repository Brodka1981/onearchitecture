using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using CC = Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;



namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractSAPPrepara : OperationBase<DTO.CommercialContractSAPPreparaExportRequest, ReadModel.CommercialContractSAPPreparaExportResponse, NullWorkflowOperationValidator<DTO.CommercialContractSAPPreparaExportRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPCommercialContractSAPPrepara(DTO.CommercialContractSAPPreparaExportRequest parameter) : base(parameter)
        {
        }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;


        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
       
        private CommercialContractFromSAPDefaultValues SAPDefaultValues = new CommercialContractFromSAPDefaultValues();
        private static CommercialContractSAPStatiRichieste azioneAperta = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste azioneChiusa = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste azioneFallita = new CommercialContractSAPStatiRichieste();
        private static CommContractSAPSequenzaOperazioni sequenzaOperazioni = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaPreparazione = new CommContractSAPSequenzaOperazioni();
        private static CommContractSAPSequenzaOperazioni sequenzaNormalizzazione = new CommContractSAPSequenzaOperazioni();

        static OPCommercialContractSAPPrepara()
        {
            azioneAperta = SAPHelpers.GetStatoRichiestaAperta();
            azioneChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            azioneFallita = SAPHelpers.GetStatoRichiestaFallita();
            sequenzaOperazioni = SAPHelpers.GetSequenzaOperazioniPreparazione(CommercialContractSAPPreparaExportAzioni.NonDefinita);
            sequenzaPreparazione = SAPHelpers.GetSequenzaOperazioniPreparazione(CommercialContractSAPPreparaExportAzioni.Prepara);
            sequenzaNormalizzazione = SAPHelpers.GetSequenzaOperazioniPreparazione(CommercialContractSAPPreparaExportAzioni.Normalizza);


        }

        public override void Run()
        {
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            Result = new ReadModel.CommercialContractSAPPreparaExportResponse()
            {
                IsValid = false,
                ContractsPrepared = new List<string>(),
                ContractsToPrepare = new List<string>(),
                ContractsExported = new List<string>(),
                ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>(),
                ExportDataFile = new CommercialContractSAPExportData()
            };

            SAPDefaultValues = CommercialContractController.GetCommercialContractSAPDefaultValues(UserContext);

            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            int? maxDataToProcess = null;
            DTO.CommercialContractSAPPreparaExportRequest paramData = Parameter;
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();

            try
            {
                /* al primo giro inserisce i contratti da elaborare */
                List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = GetDataToProcess(paramData, maxDataToProcess, false);
                opResult = ProcessData(dataToProcess, maxDataToProcess, paramData);
                if (opResult.ContractProcessed.Count>0)
                {
                    if(opResult.ContractProcessed.Any(contract => !contract.Success))
                        Result.IsValid = false;
                    else
                        Result.IsValid = true;
                    if(opResult.ContractProcessed.Any(contract => contract.Success))
                    { // se esiste almeno un contratto da elaborare procedo
                        dataToProcess = GetDataToProcess(setParamForProcess(dataToProcess), maxDataToProcess, true);

                        //List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> contractsDowngradeToEvade = readModelInterface.GetCommContractsSAPServiceItemDowngradeToEvade(getCloudServices: false);

                        opResult = PrepareData(dataToProcess, maxDataToProcess);
                    }
                }
                else
                {
                    Result.IsValid = true;
                }

            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_EXCEPTION, ex))
                {
                    SystemException = ex
                };
            }

        }


        private CommercialContractSAPPreparaExportResponse PrepareData(List<CommContractsSAPExportContractsData> unprocessedData, int? maxDataToProcess)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? unprocessedData.Count : (maxDataToProcess.Value > unprocessedData.Count ? unprocessedData.Count : maxDataToProcess.Value);
            CommercialContractSAPPreparaExportResponse_DataProcessed dataProcessingResult = new CommercialContractSAPPreparaExportResponse_DataProcessed();

            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            opResult.ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>();
           
            foreach (ReadModel.CommContractsSAPExportContractsData data in unprocessedData)
            {
                dataProcessingResult = initOperationResult(data,false);

                try
                {
                    ReadModel.CommercialContractSAPPreparaExport_DataProcessed result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed();
                    result = preparaContratto(data);
                    dataProcessingResult = setOperationResult(data, result);
                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                }
                opResult.ContractProcessed.Add(dataProcessingResult);
                AddOperationResult(dataProcessingResult);
            }


            return opResult;
        }

        private CommercialContractSAPPreparaExportRequest setParamForProcess(List<CommContractsSAPExportContractsData> dataToProcess)
        {
            return new DTO.CommercialContractSAPPreparaExportRequest
            {
                IsToPrepare = true,
                IsToExport = false,
                IsToValidate = false,
                ProcessByCondition = false,
                ContractsIDToProcess = dataToProcess.Select(contract => contract.IDContratto).ToList(),
                SearchConditionToProcess = new DTO.CommercialContractSAPSearchCondition
                {
                    IDStatiPreparazione = azioneAperta.IDStatoRichiesta.ToString()
                }
            };

        }

        private List<ReadModel.CommContractsSAPExportContractsData> GetDataToProcess(DTO.CommercialContractSAPPreparaExportRequest paramData, int? maxDataToProcess,bool isToPrepare)
        {
            List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = new List<ReadModel.CommContractsSAPExportContractsData>();

            dataToProcess = SAPDataMappingHelper.GetParsedDataForPrepareExport(paramData, isToPrepare, false);
            if (maxDataToProcess.GetValueOrDefault(0) > 0)
            {
                return dataToProcess.Take(maxDataToProcess.Value).ToList();
            }
            else
            {
                return dataToProcess;
            }
        }
        private ReadModel.CommercialContractSAPPreparaExportResponse ProcessData(List<CommContractsSAPExportContractsData> unprocessedData, int? maxDataToProcess, CommercialContractSAPPreparaExportRequest paramData)
        {
            //int transactionTimeout = ConfigurationManager.AppSettings["ContractExportSAPTransactionTimeoutSec"].ToInt(60);
            //int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractsEvasionTransactionTimeoutSec"].ToInt(60);

            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? unprocessedData.Count : (maxDataToProcess.Value > unprocessedData.Count ? unprocessedData.Count : maxDataToProcess.Value);
            CommercialContractSAPPreparaExportResponse_DataProcessed dataProcessingResult = new CommercialContractSAPPreparaExportResponse_DataProcessed();
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            opResult.ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>();

            foreach (ReadModel.CommContractsSAPExportContractsData data in unprocessedData)
            {
                dataProcessingResult = initOperationResult(data, true);

                try
                {
                    ReadModel.CommercialContractSAPPreparaExport_DataProcessed result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed();

                    // using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
                   // using (var transactionPrepara = new TransactionScope())
                   // {
                        result = inizializzaPreparazione(data);

                        dataProcessingResult = setOperationResult(data,result);
                    //    transactionPrepara.Complete();
                   // }

                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString() ;
                }
                opResult.ContractProcessed.Add(dataProcessingResult);
                AddOperationResult(dataProcessingResult);
            }
            return opResult;
        }

        private void AddOperationResult(ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed result)
        {
            int indRes = Result.ContractProcessed.IndexOf(Result.ContractProcessed.Where(x => x.IDExport == result.IDExport || x.IDContratto == result.IDContratto).FirstOrDefault());
            if (indRes >= 0)
            {
                Result.ContractProcessed.RemoveAt(indRes);
            }

            Result.ContractProcessed.Add(new CommercialContractSAPPreparaExportResponse_DataProcessed
            {
                IDExport = result.IDExport,
                IDContratto = result.IDContratto,
                IDVersione = result.IDVersione,
                CodiceContratto = result.CodiceContratto,
                IDCloudComputing=result.IDCloudComputing,
                IsInitialized = result.IsInitialized,
                IsActionDone = result.IsActionDone,
                Success = result.Success,
                Error = result.Error
            });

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
                argSequenza = argSequenzaOperazioni.Operazioni.Where(x => x.NomeSequenza == nomeSequenza).FirstOrDefault();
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
        private void getActionFromList(ref CommContractSAPOperazione argSequenza, ref List<CommercialContractSAPExportContractsPrepareAction> argListaAzioni, ref CommContractSAPSequenzaOperazioni argSequenzaOperazioni, ref CommercialContractSAPExportContractsPrepareAction argDettagliAzione)
        {
            if (string.IsNullOrWhiteSpace(argSequenza.NomeSequenza))
            {
                int idxSeq = argSequenza.IDSequenza;
                if (idxSeq > 0 && idxSeq < argSequenzaOperazioni.TotaleOperazioni)
                {

                    argDettagliAzione = argListaAzioni.Where(azione => azione.IDSequenza == idxSeq).FirstOrDefault();
                }
            }
            else
            {
                string nomeSequenza = argSequenza.NomeSequenza;
                argDettagliAzione = argListaAzioni.Where(x => x.NomeSequenza == nomeSequenza).FirstOrDefault();
            }

        }
        private void getLastActionFromList(ref CommContractSAPOperazione argSequenza, ref List<CommercialContractSAPExportContractsPrepareAction> argListaAzioni, ref CommContractSAPSequenzaOperazioni argSequenzaOperazioni, ref CommercialContractSAPExportContractsPrepareAction argDettagliAzione)
        {
            argDettagliAzione = argListaAzioni.OrderByDescending(azione => azione.IDSequenza).FirstOrDefault();

        }
        /* prendo la prima azione da ripetere */
        private CommercialContractSAPPreparaExport_DataProcessed SetDetailActionFromList(CommContractsSAPExportContractsData data, ref bool argSequenzaInizializzata, ref List<CommercialContractSAPExportContractsPrepareAction> argListaAzioni, ref CommContractSAPOperazione argSequenza, ref CommContractSAPSequenzaOperazioni argSequenzaOperazioni, ref CommercialContractSAPExportContractsPrepareAction argDettagliAzione)
        { 
            var resultStep = initResult(data, true);
            try
            {
                if (!argSequenzaInizializzata) { 
                    argListaAzioni = readModelInterface.GetCommercialContractSAPExportContractsPrepareAction(idExport: data.IDExport);
                    if (argListaAzioni.Count <= 0)
                    {
                        /* la prima operazione è uguale per entrambi i casi quindi posso inserirla qui se non c'è */
                        resultStep = aggiornaAzione(data, argSequenza, azioneAperta, null, null);
                        if (resultStep.Success)
                        {
                            argListaAzioni = readModelInterface.GetCommercialContractSAPExportContractsPrepareAction(idExport: data.IDExport);
                            getActionFromList(ref argSequenza, ref argListaAzioni, ref argSequenzaOperazioni, ref argDettagliAzione);
                            argSequenzaInizializzata = true;
                        }
                    }
                    else
                    {
                        getLastActionFromList(ref argSequenza, ref argListaAzioni, ref argSequenzaOperazioni, ref argDettagliAzione);
                        if (argDettagliAzione != null)
                        {
                            argSequenzaInizializzata = true;
                            resultStep.Success = true;
                        }
                            
                    }
                }
                else
                {
                    getActionFromList(ref argSequenza, ref argListaAzioni, ref argSequenzaOperazioni, ref argDettagliAzione);
                    if (argDettagliAzione == null)
                    {

                        resultStep = aggiornaAzione(data, argSequenza, azioneAperta, null, null);
                        if (resultStep.Success)
                        {
                            argListaAzioni = readModelInterface.GetCommercialContractSAPExportContractsPrepareAction(idExport: data.IDExport);
                            getActionFromList(ref argSequenza, ref argListaAzioni, ref argSequenzaOperazioni, ref argDettagliAzione);
                        }

                    }
                    else
                    {
                        resultStep.Success = true;
                    }
                    // inserisco il reset dello stato errore 
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, true, false, azioneFallita, ex.HResult, ex.Message);
            }
            return resultStep;
        }

        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed initResult(CommContractsSAPExportContractsData data, bool isInitPhase)
        {
            var result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed()
            {
                IDExport = data.IDExport,
                IDContratto = data.IDContratto,
                IDVersione = data.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing=data.IDCloudComputing,
                IsInitialized = isInitPhase ? false : true,
                IsActionDone = false,
                IsToPrepare = true,
                IsToExport = false,
                IdStatoOperazione = data.IDStatoPreparazione.GetValueOrDefault(),
                StatoOperazione = data.StatoPreparazione,
                Success = false,
                ErrorCode = null,
                ErrorDescription = null
            };
            return result;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed setResult(CommContractsSAPExportContractsData data, bool isInitPhase, bool isOperationOk, CommercialContractSAPStatiRichieste statoAzione, int? errorCode, string errorDescription)
        {
            var result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed()
            {
                IDContratto = data.IDContratto,
                IDVersione = data.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing=data.IDCloudComputing,
                IsInitialized = isInitPhase ? isOperationOk : true,
                IsActionDone = isInitPhase ? false : isOperationOk,
                IsToPrepare = true,
                IsToExport = false,
                IdStatoOperazione = statoAzione.IDStatoRichiesta,
                StatoOperazione = statoAzione.StatoRichiesta,
                Success = isOperationOk,
                ErrorCode = isOperationOk ? null : errorCode,
                ErrorDescription = isOperationOk ? null : errorDescription
            };
            return result;
        }
      
        private MessageBrokerResponse UpdateContract(CommContractsSAPExportContractsData data, ReadModel.CommercialContract contract, bool forceNewVersion, bool isToNormalize, ref List<DTO.CommercialContractSAPService> newContractServices)
        {
            int idContratto = contract.ContractId;
            DTO.CommercialContractSAPPreparaUpdate contractToUpdate = new DTO.CommercialContractSAPPreparaUpdate();

            contractToUpdate = SAPDataMappingHelper.GetParsedDataPrepareUpdate(contract, forceNewVersion, isToNormalize, newContractServices);

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractSAPPreparaUpdate", contractToUpdate, false);
        }
        private MessageBrokerResponse InvoiceContract(ReadModel.CommercialContract contract, ref List<DTO.CommercialContractSAPService> newContractServices)
        {

            DTO.CommercialContractUpdate contractToUpdate = new DTO.CommercialContractUpdate();

            contractToUpdate = SAPDataMappingHelper.GetParsedDataPrepareInvoicing(contract, false, newContractServices);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractInvoicingSAP", contractToUpdate, false);
        }
        private MessageBrokerResponse EvadeContract(ReadModel.CommercialContract contract, ref List<DTO.CommercialContractSAPService> newContractServices)
        {
            MessageBrokerResponse wfResponse = new MessageBrokerResponse();
            List<DTO.CommercialContractEvasion> contractToEvadeList = new List<DTO.CommercialContractEvasion>();
            int contaEvasioni = 0;

            contractToEvadeList = SAPDataMappingHelper.GetParsedDataPrepareEvasion(contract, newContractServices);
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
                // gestire gli errori di ritorno 
            }
            else
            {
                wfResponse.Success = true;
            }

            return wfResponse;

        }




        private CommercialContractSAPPreparaExportResponse_DataProcessed setOperationResult(CommContractsSAPExportContractsData data, CommercialContractSAPPreparaExport_DataProcessed operationResult)
        {
            var dataResult = new ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed
            {
                IDExport = data.IDExport,
                IDContratto = data.IDContratto,
                IDVersione = operationResult.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing = data.IDCloudComputing,
                IsInitialized = operationResult.IsInitialized,
                IsActionDone = operationResult.IsActionDone,
                Success = operationResult.Success,
                Error = operationResult.ErrorDescription
            };
            return dataResult;
        }
        private CommercialContractSAPPreparaExportResponse_DataProcessed initOperationResult(CommContractsSAPExportContractsData data, bool isInitPhase)
        {
            var dataResult = new ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed
            {
                IDExport = data.IDExport,
                IDContratto = data.IDContratto,
                IDVersione = data.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IsInitialized = isInitPhase ? false : true,
                IsActionDone = false,
                Success = false
            };
            return dataResult;
        }
        private CommercialContractSAPPreparaExport_DataProcessed inizializzaPreparazione(CommContractsSAPExportContractsData data)
        {
            var resultStep = initResult(data, true);
            int idExport = 0;
            try
            {
                // Verifico se è stato preparato e richiamo l'insert per la fase successiva
                if (data.IDStatoPreparazione != azioneChiusa.IDStatoRichiesta)
                {
                    idExport = technoCommModelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, true, false, azioneAperta.IDStatoRichiesta, null);
                    if (idExport > 0)
                    {
                        resultStep.Success = true;
                    }
                    else
                    {
                        //Errore inizializzazione 
                        resultStep = setResult(data, true, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                    }
                }
                else
                {
                    idExport = data.IDExport;
                    resultStep = setResult(data, true, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_ALREADYDONE.Message);
                    resultStep.Success = true;
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, true, false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED, ex).Message);
                aggiornaDettagli(data, true, azioneFallita, ex.Message);
            }
            return resultStep;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed preparaContratto(ReadModel.CommContractsSAPExportContractsData data)
        {
            var resultStep = initResult(data, false);
            bool operazioneInizializzata = false;

            int idContratto = data.IDContratto;
            int idVersione = data.IDVersione;
            bool isToNormalize = false;
            bool isPriceToSplit = false;
            bool isQuantityToSplit = false;            
            sequenzaOperazioni = sequenzaPreparazione;
            CommContractSAPOperazione sequenza = sequenzaOperazioni.Operazioni[0];

            bool sequenzaInizializzata = false;
            int idSequenzaIniziale = 0;
            string nomeSequenzaIniziale = string.Empty;
            int idPrimaSequenza = 0;
            int idUltimaSequenza = 0;
            bool isNegotiationInProgressExpired = false;
            List<CommercialContractSAPExportContractsPrepareAction> listaAzioni = new List<CommercialContractSAPExportContractsPrepareAction>();
            CommercialContractSAPExportContractsPrepareAction dettagliAzione = new CommercialContractSAPExportContractsPrepareAction();
            List<DTO.CommercialContractSAPService> newContractServices = new List<DTO.CommercialContractSAPService>();

            try
            {
                /* leggo il contratto da elaborare */
                var contract = readModelInterface.GetCommercialContract(data.IDContratto);
                isNegotiationInProgressExpired = SAPHelpers.IsNegotiationInProgressExpired(contract);
                
                /* controllo se posso elaborare e imposto la sequenza di elaborazione corretta */
                if (contract.IsDraft)// non elaboro i contratti in bozza 
                {
                    resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_FORDRAFT.Message);
                    aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_FORDRAFT.Message);
                }
                else if (contract.HasPendingMigration) {
                    resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_HASPENDINGMIRATION.Message);
                    aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_HASPENDINGMIRATION.Message);
                }
                else if (SAPHelpers.IsAutorenewExpired(contract, true)) //Scaduto da rinnovare Errore rinnovo
                {
                    resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_FORAUTORENEWEXPIRED.Message);
                    aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_FORAUTORENEWEXPIRED.Message);

                }
                else if (checkDowngradeToEvadeOrContractExpired(contract, isNegotiationInProgressExpired))
                {
                    resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_DOWNGRADENOTEVADED.Message);
                    aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_DOWNGRADENOTEVADED.Message);
                }
                else if (SAPHelpers.IsContractPicked(contractId: contract.ContractId))
                {
                    resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_CONTRACT_JUST_PICKED.Message);
                    aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_CONTRACT_JUST_PICKED.Message);
                }
                else if (!checkIfCanSplit(contract, isNegotiationInProgressExpired))
                {
                    resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_PRICEINSERVICE.Message);
                    aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_PRICEINSERVICE.Message);
                }
                else
                {
                    resultStep = SetDetailActionFromList(data, ref sequenzaInizializzata, ref listaAzioni, ref sequenza, ref sequenzaOperazioni, ref dettagliAzione);
                    if (sequenzaInizializzata)
                    {
                        idSequenzaIniziale = dettagliAzione.IDSequenza;
                        nomeSequenzaIniziale = dettagliAzione.NomeSequenza;
                    }
                    resultStep = getCurrentVersionToPrepare(data, contract, listaAzioni, dettagliAzione, sequenzaOperazioni, ref idVersione);
                    if (resultStep.Success)
                    {
                        operazioneInizializzata = true;
                    }
                    else
                    {
                        resultStep = setResult(data, false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_NEEDRESET.Message);
                        aggiornaDettagli(data, false, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_NEEDRESET.Message);
                    }

                }
                /* posso procedere all'elaborazione */
                if (operazioneInizializzata)
                {
                    /* controllo se devo splittare quantità o importi */
                    /*
                     * casi di split:
                     * PriceOneTime e PriceMonthly nello stesso Item
                     * PriceMonthly o PriceOneTime variato item.IsPriceOnlyChange
                     * Quantità Variata (Upgrade/Downgrade) 
                     */
                    var contractRif = readModelInterface.GetCommercialContract(data.IDContratto, idVersione);
                    List<ReadModel.CommercialContractServiceEvasionDataDetail> contractEvasion = SAPHelpers.GetCommercialContractServiceItemPreviousEvasionDetail(contract.ContractCode, idVersione);

                    ReadModel.CommercialContractDetail contractDetail = readModelInterface.GetCommercialContractDetail(contract.ContractCode, idVersione);

                    List<ReadModel.CommercialContractServiceEvasionDataDetail> evasionDataDetail = new List<ReadModel.CommercialContractServiceEvasionDataDetail>();

                    var serviceToSplit = getServiceToSplit(contractEvasion,contract, isNegotiationInProgressExpired);
                    // se devo fare lo split in questo contratto
                    if (serviceToSplit.Count > 0)
                    {
                        sequenzaOperazioni = sequenzaNormalizzazione;
                        isToNormalize = true;
                        isPriceToSplit = serviceToSplit.Any(ser => ser.HasPricesInItemsDetail && ser.Items.Any(c => (c.CurrentItem.ResultMonthlyPrice.GetValueOrDefault(0) != 0 && c.CurrentItem.ResultOneTimePrice.GetValueOrDefault(0) != 0)));
                        isQuantityToSplit = serviceToSplit.Any(ser => ser.HasPricesInItemsDetail && ser.Items.Any(c => (c.LastItemEvaded.IsEvaded &&
                                                                            ((c.CurrentItem.ResultMonthlyPrice.GetValueOrDefault(0) / 
                                                                            (c.CurrentItem.ResultQuantity==0?1: c.CurrentItem.ResultQuantity) != (c.LastItemEvaded.ResultMonthlyPrice.GetValueOrDefault(0) / (c.LastItemEvaded.ResultQuantity ==0 ?1: c.LastItemEvaded.ResultQuantity)))
                                                                            || c.CurrentItem.ResultQuantity != c.LastItemEvaded.ResultQuantity))));
                    }
                    idPrimaSequenza = sequenzaOperazioni.Operazioni[0].IDSequenza;
                    idUltimaSequenza = sequenzaOperazioni.Operazioni[sequenzaOperazioni.TotaleOperazioni - 1].IDSequenza;

                    // ciclo fino alla fine delle operazioni e le salto se già eseguite
                    StatusServices statusService = setServiceContratto(data, contract, contractRif, contractEvasion, contractDetail, isPriceToSplit, isQuantityToSplit, isNegotiationInProgressExpired, ref newContractServices);

                    foreach (CommContractSAPOperazione sequenzaIterata in sequenzaOperazioni.Operazioni)
                    {
                        // contract e newcontractservice devono essere aggiornati dalla operazione precedente
                        sequenza = sequenzaIterata;
                        int idSequenza = sequenza.IDSequenza;
                        resultStep = SetDetailActionFromList(data, ref sequenzaInizializzata, ref listaAzioni, ref sequenza, ref sequenzaOperazioni, ref dettagliAzione);
                        bool canDoAction = false;
                        if (resultStep.Success && dettagliAzione != null)
                        {
                            if (!dettagliAzione.Eseguita)
                            {
                                canDoAction = true;
                            }
                            else
                            { /* ultima sequenza eseguita ma preparazione rimasta appesa */
                                if (dettagliAzione.IDSequenza == idUltimaSequenza && data.IDStatoPreparazione!= azioneChiusa.IDStatoRichiesta)
                                {
                                    canDoAction = true;
                                }
                            }
                                
                        }
                        
                        if(canDoAction)
                            resultStep = elaboraFlusso(data, ref contract, contractEvasion, contractDetail, isPriceToSplit, isQuantityToSplit, isToNormalize, isNegotiationInProgressExpired, ref sequenza, ref dettagliAzione, ref listaAzioni, ref newContractServices, ref statusService);
                        //devo controllare che sia ok prima di procedere con l'operazione successiva
                        if (!resultStep.Success)
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, true, false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_EXCEPTION, ex).Message);
            }

            return resultStep;


        }

        private List<CommercialContractServiceEvasionDataDetail> getServiceToSplit(List<CommercialContractServiceEvasionDataDetail> contractEvasion, ReadModel.CommercialContract contract, bool isNegotiationInProgressExpired)
        {
           // se il contratto ha trattativa in corso ed è scaduto non devo fare lo split
           if (isNegotiationInProgressExpired)
                return new List<CommercialContractServiceEvasionDataDetail>();

            return contractEvasion.Where(ser => ser.Items.Any(c => c.CurrentItem.ArticleId.HasValue && (!c.CurrentItem.IsEvaded || (c.CurrentItem.ResultMonthlyPrice.GetValueOrDefault(0) != 0 && c.CurrentItem.ResultOneTimePrice.GetValueOrDefault(0)!= 0)))).Select(service => new ReadModel.CommercialContractServiceEvasionDataDetail
            {
                ServiceId = service.ServiceId,
                ServiceArticleId = service.ServiceArticleId,
                ServiceCategoryId = service.ServiceCategoryId,
                ServiceSubcategoryId = service.ServiceSubcategoryId,
                ServiceType = service.ServiceType,
                Description = service.Description,
                IsAdded = service.IsAdded,
                IsUpgraded = service.IsUpgraded,
                IsDowngraded = service.IsDowngraded,
                IsDeleted = service.IsDeleted,
                QuantityChange = service.QuantityChange,
                ResultQuantity = service.ResultQuantity,
                PreviousQuantity = service.PreviousQuantity,
                EvadedQuantity = service.EvadedQuantity,
                OneTimePriceChange = service.OneTimePriceChange,
                ResultOneTimePrice = service.ResultOneTimePrice,
                PreviousOneTimePrice = service.PreviousOneTimePrice,
                MonthlyPriceChange = service.MonthlyPriceChange,
                ResultMonthlyPrice = service.ResultMonthlyPrice,
                PreviousMonthlyPrice = service.PreviousMonthlyPrice,
                ServiceIsCustom = service.ServiceIsCustom,
                Items = service.Items.Where(c => c.CurrentItem.ArticleId.HasValue && (!c.CurrentItem.IsEvaded || (c.CurrentItem.ResultMonthlyPrice.GetValueOrDefault(0) != 0 && c.CurrentItem.ResultOneTimePrice.GetValueOrDefault(0) != 0))).ToList(),
                PreviousServiceId = service.PreviousServiceId,
                HasPricesInItemsDetail = service.HasPricesInItemsDetail,
                CurrentServiceId = service.CurrentServiceId,
                IsMetadataReady = service.IsMetadataReady,
                IsPriceOnlyChange = service.IsPriceOnlyChange,
                ActivationDate = service.ActivationDate,
                IDPosizioneSAP = service.IDPosizioneSAP
            }
            ).ToList();
        }
        private bool checkDowngradeToEvadeOrContractExpired(ReadModel.CommercialContract contract,  bool isNegotiationInProgressExpired)
        {
            return  SAPHelpers.GetCommContractSAPServiceItemsDowngradeToEvade(idContratto: contract.ContractId, getCloudServiceItem: false); 
           
            //if (contractsDowngradeToEvade==null || contractsDowngradeToEvade.Count <= 0 || !contractsDowngradeToEvade.Exists(items => items.CommContractsID == contract.ContractId))
            //{
            //    // se non ci sono contratti in lista sicuramente non ha upgrade o downgrade da evadere
            //    result = false;
            //}
            //else
            //{
            //    // vado a cercare il contratto specifico e non sarà mai vuota perchè ho verificato prima l'esistenza del contratto 
            //    var itemsEvasionPending= contractsDowngradeToEvade.Where(items => items.CommContractsID == contract.ContractId).ToList();
            //    // se ho un downgrade inevaso 
            //    // o il contratto è in trattativa in corso ed è scaduto 
            //    if (itemsEvasionPending.Any(x => x.IsFullyEvaded == false && x.IsDowngraded == true && x.CommContractsServicesItemsID.HasValue)
            //        || (isNegotiationInProgressExpired && itemsEvasionPending.Any(x => x.IsFullyEvaded == false && x.CommContractsServicesItemsID.HasValue)))
            //    {
            //        result = true;
            //    }
            //}
            //return result;
        }
        private bool checkIfCanSplit(ReadModel.CommercialContract contract, bool isNegotiationInProgressExpired)
        {
            bool result = true;
            bool isPriceToSplit = false;
            bool isQuantityToSplit = false;

            List<ReadModel.CommercialContractServiceEvasionDataDetail> contractEvasion = SAPHelpers.GetCommercialContractServiceItemPreviousEvasionDetail(contract.ContractCode, contract.ContractVersionId.Value).Where(x=>!x.IsDeleted).ToList();

            var serviceToSplit = getServiceToSplit(contractEvasion,contract, isNegotiationInProgressExpired);

            if (serviceToSplit != null && serviceToSplit.Count > 0)
            {
                serviceToSplit.ForEach(x=>
                {
                    x.Items.RemoveAll(c => c.CurrentItem.IsDeleted || c.LastItemEvaded.IsDeleted);
                });

                
                isPriceToSplit = serviceToSplit.Any(ser => !ser.HasPricesInItemsDetail && ser.Items.Any(c => (c.CurrentItem.ResultMonthlyPrice.GetValueOrDefault(0) != 0 && c.CurrentItem.ResultOneTimePrice.GetValueOrDefault(0) != 0)));

                isQuantityToSplit = serviceToSplit.Any(ser => !ser.HasPricesInItemsDetail && ser.Items.Any(c => (c.LastItemEvaded.IsEvaded &&
                                                                    ((c.CurrentItem.ResultMonthlyPrice.GetValueOrDefault(0) / c.CurrentItem.ResultQuantity) != (c.LastItemEvaded.ResultMonthlyPrice.GetValueOrDefault(0) / c.LastItemEvaded.ResultQuantity)
                                                                    || c.CurrentItem.ResultQuantity != c.LastItemEvaded.ResultQuantity))));
                if (isPriceToSplit || isQuantityToSplit)
                    result = false;
            }
            return result;
        }
        private CommercialContractSAPPreparaExport_DataProcessed getCurrentVersionToPrepare(CommContractsSAPExportContractsData data, ReadModel.CommercialContract contract, List<CommercialContractSAPExportContractsPrepareAction> listaAzioni, CommercialContractSAPExportContractsPrepareAction dettagliAzione, CommContractSAPSequenzaOperazioni sequenzaOperazioni, ref int argIdVersione)
        {
            var resultStep = initResult(data, false);
            bool isAllPositionSet = false;
            string parametriRisposta = string.Empty;
            string resultSplit = string.Empty;
            /*
                     SequenzaPreparazione
                         CommContractsSAPPropagateIdPosizioneSAP = 0

                     SequenzaNormalizzazione
                         CommContractsSAPPropagateIdPosizioneSAP = 0,
                         WFUpdateCommercialContractSAP = 1,
                         WFCommercialContractInvoicingSAP = 2,
                         WFContractEvasion = 3
                 */
            /* se le posizioni sono tutte inserite proseguo
             * se c'è una bozza  l'ho inserita al giro precedente passo alla conferma contratto 
             * se se il contratto è confermato e la revisione > di quella richiesta  passo alla convalida 
             * se il contratto è convalidato e la revisione è > di quella richiesta passo all'evasione
             */
            if (listaAzioni.Exists(x=> x.IDSequenza==sequenzaOperazioni.Operazioni[0].IDSequenza && x.Eseguita))
            {
               
                /* lo step 1 è concluso */
                isAllPositionSet = contract.ContractServices.All(service => service.IdPosizioneSAP.GetValueOrDefault(0) != 0 && service.Items.All(item => item.IdPosizioneSAP.GetValueOrDefault(0) != 0 || (item.IdPosizioneSAP.GetValueOrDefault(0)==0 && (!item.ArticleId.HasValue || item.IsBaseConfig))));
                parametriRisposta= listaAzioni.Where(azione => azione.IDSequenza == sequenzaOperazioni.Operazioni[0].IDSequenza).SingleOrDefault().ParametriRisposta;
                
                var contractPrev = JsonSerializer.StringToObject<ReadModel.CommercialContract>(parametriRisposta);
                /* verifico se ho iniziato uno step successivo e tutte le posizioni SAP sono impostate */
                if (listaAzioni.Count > 1 && isAllPositionSet) {
                    /* se l'update è andato a buon fine prendo la revisione dell'elaborazione precedente */
                    if(listaAzioni.Exists(x => x.IDSequenza == sequenzaNormalizzazione.Operazioni.Where(s=> s.NomeSequenza=="WFUpdateCommercialContractSAP").SingleOrDefault().IDSequenza && x.Eseguita))
                    {
                        argIdVersione = contractPrev.ContractVersionId.Value;
                        resultStep.Success = true;
                    }
                    else if(contract.ContractVersionId != data.IDVersione)/* se la revisione precedente e quella del contratto non corrispondono devo resettare l'elaborazione */
                    {
                        resultSplit = listaAzioni.Where(azione => azione.IDSequenza == sequenzaNormalizzazione.Operazioni.Where(s => s.NomeSequenza == "WFUpdateCommercialContractSAP").SingleOrDefault().IDSequenza).SingleOrDefault().ParametriRisposta;
                        var contractSplitted = JsonSerializer.StringToObject<ReadModel.CommercialContract>(resultSplit);
                        argIdVersione = contractSplitted.ContractVersionId.Value;
                    }
                    else
                    { /* prendo la revisione precedente */
                        argIdVersione = contractPrev.ContractVersionId.Value;
                        resultStep.Success = true;
                    }
                   
                }
                else if(listaAzioni.Count > 1) /* l'operatore ha fatto una modifica devo resettare l'elaborazione  */
                {
                   argIdVersione = contract.ContractVersionId.Value;
                }
                else
                {
                    /* lo step 1 è concluso la versione è quella attuale del contratto */
                    argIdVersione = contract.ContractVersionId.Value;
                    resultStep.Success = true;
                }
            }
            else
            {
                /* lo step 1 non è concluso la versione è quella attuale del contratto */
                argIdVersione = contract.ContractVersionId.Value;
                resultStep.Success = true;
            }
            
            return resultStep;
        }

        private CommercialContractSAPPreparaExport_DataProcessed elaboraFlusso(CommContractsSAPExportContractsData data, ref ReadModel.CommercialContract contract, List<CommercialContractServiceEvasionDataDetail> contractEvasion, ReadModel.CommercialContractDetail contractDetail, bool isPriceToSplit, bool isQuantityToSplit, bool isToNormalize, bool isNegotiationInProgressExpired, ref CommContractSAPOperazione sequenza, ref CommercialContractSAPExportContractsPrepareAction dettagliAzione, ref List<CommercialContractSAPExportContractsPrepareAction> listaAzioni, ref List<DTO.CommercialContractSAPService> newContractServices, ref StatusServices statusService)
        {
            /* se devo splittare quantità o importi creo una nuova revisione */
            // bool forceNewVersion = false;

            var resultStep = initResult(data, false);


            bool esisteFlusso = false;
            bool sequenzaEseguita = false;
            int erroreWFCodice = 0;
            string erroreWFMessaggio = string.Empty;
            int idExport = data.IDExport;
            string codiceContratto = data.CodiceContratto;
            int idContratto = data.IDContratto;
            int idVersione = data.IDVersione;
            string parametriRisposta = null;
 
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            try
            {
                if (data.IDExport > 0)
                {
                 
                    // elaboro il WF di riferimento 
                    switch (sequenza.NomeSequenza)
                    {
                        case "CommContractsSAPPropagateIdPosizioneSAP":

                            /* se le posizioni sono tutte inserite proseguo*/
                            if (statusService.isPositionSet)
                            {
                                wfResult.Success = true;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                                // JsonSerializer.ObjectToString<ReadModel.CommercialContract>(new ReadModel.CommercialContract { ContractId=idContratto, ContractVersionId=idVersione,ContractCode=codiceContratto });
                            }
                            else
                            {
                                // aggiorno solo le posizioni
                                resultStep = salvaPosizioniSAP(data, contract, newContractServices);
                                wfResult.Success = resultStep.Success;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                                if (!resultStep.Success)
                                {
                                    wfResult.Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_SETPOSITION_FAILED);
                                    aggiornaDettagli(data, true, azioneFallita, resultStep.ErrorDescription);
                                    aggiornaAzione(data, sequenza, azioneFallita, null, resultStep.ErrorDescription);
                                }
                            }
                            esisteFlusso = true;

                            if (wfResult.Success)
                            {
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                idVersione = contract != null ? contract.ContractVersionId.GetValueOrDefault(1) : 1;

                            }
                            break;
                        case "WFUpdateCommercialContractSAP":
                            //devo controllare il parametro isToNormalize 
                            /* se c'è una nuova revisione l'ho inserita al giro precedente passo alla conferma contratto */
                            /* se non devo fare lo split e la fatturazione è bloccata non devo fare l'update */
                            /* se è un contratto con trattativa in corso scaduto non devo fare questo passaggio isNegotiationInProgressExpired */
                            if (data.IDVersione < contract.ContractVersionId || (!isToNormalize && statusService.isForcedBillingLocked) || isNegotiationInProgressExpired)
                            {
                                
                                statusService.isForcedBillingLocked = true;
                                statusService.isUpdated = true;
                                wfResult.Success = true;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                            }
                            else
                            { 
                                wfResult = UpdateContract(data, contract, statusService.forceNewVersion, isToNormalize, ref newContractServices);
                              
                            } 
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                statusService.isUpdated = true;
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;
                        case "WFCommercialContractInvoicingSAP":
                            /*  se il contratto è confermato e la revisione > di quella richiesta  passo alla convalida */
                            /* se è un contratto con trattativa in corso scaduto non devo fare questo passaggio isNegotiationInProgressExpired */
                            if (contract.IsInvoicingDepartmentOK || isNegotiationInProgressExpired)
                            {
                                statusService.isConfirmed = true;
                                wfResult.Success = true;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                                //    JsonSerializer.ObjectToString<ReadModel.CommercialContract>(new ReadModel.CommercialContract { ContractId = idContratto, ContractVersionId = idVersione, ContractCode = codiceContratto });
                            }
                            else
                            {
                                wfResult = InvoiceContract(contract, ref newContractServices);
                               
                            }
                            esisteFlusso = true;
                            if (wfResult.Success)
                            {
                                statusService.isConfirmed = true;
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;

                        case "WFContractEvasion":
                            // aggiungere il controllo sulle configurazioni evase
                            /* se è un contratto con trattativa in corso scaduto non devo fare questo passaggio isNegotiationInProgressExpired */
                            if (contract.IsEvadedConfiguration || isNegotiationInProgressExpired)
                            {
                                statusService.isEvaded = true;
                                wfResult.Success = true;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<bool>(true);
                                //  JsonSerializer.ObjectToString<ReadModel.CommercialContract>(new ReadModel.CommercialContract { ContractId = idContratto, ContractVersionId = idVersione, ContractCode = codiceContratto });

                            }
                            else
                            {

                                wfResult = EvadeContract(contract, ref newContractServices);
                            }
                            esisteFlusso = true;

                            if (wfResult.Success)
                            {
                                statusService.isEvaded = true;
                                contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                            }
                            break;
                        case "CommContractsSAPSetServerExpirationDate":
                            /* se la scadenza è già impostata proseguo */
                            /* se è un contratto con trattativa in corso scaduto non devo fare questo passaggio isNegotiationInProgressExpired */
                            if (statusService.isForcedExpirationSet || isNegotiationInProgressExpired)
                            {
                                wfResult.Success = true;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                            }
                            else
                            {
                                // imposto la scadenza dei server alla data di scadenza del contratto 
                                resultStep = impostaScadenzaServer(data, contract);

                                wfResult.Success = resultStep.Success;
                                wfResult.ResultValue = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                                if (!resultStep.Success)
                                {
                                    wfResult.Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_SETSERVEREXPIRATIONDATE_FAILED);
                                    aggiornaDettagli(data, true, azioneFallita, resultStep.ErrorDescription);
                                    aggiornaAzione(data, sequenza, azioneFallita, null, resultStep.ErrorDescription);
                                }
                            }
                            esisteFlusso = true;

                            if (wfResult.Success)
                            {
                                statusService.isForcedExpirationSet = true;
                                contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                                idVersione = contract != null ? contract.ContractVersionId.GetValueOrDefault(1) : 1;

                            }
                            break;
                        default:
                            break;
                    };

                    if (esisteFlusso)
                    {
                        // salvo i parametri di risposta per la fase successiva

                        sequenzaEseguita = wfResult.Success;
                        erroreWFCodice =  !wfResult.Success ? wfResult.Error.HResult : 0;
                        erroreWFMessaggio = !wfResult.Success ? CC.ExceptionHelper.GetMessage(wfResult.Error) : string.Empty;

                        if (sequenzaEseguita)
                        {
                            if (contract != null)
                            {
                                idContratto = contract.ContractId;
                                idVersione = contract.ContractVersionId.GetValueOrDefault(1);
                                codiceContratto = contract.ContractCode;
                            }
                            else 
                            { 
                                contract.ContractId = idContratto;
                                contract.ContractVersionId = idVersione;
                                contract.ContractCode = codiceContratto;
                            }
                            parametriRisposta=JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                            data.IDContratto = idContratto;
                            data.IDVersione = idVersione;

                            //aggiorno l'esecuzione ma non la chiudo - serve solo a resettare eventuali step errati
                            resultStep = aggiornaDettagli(data, false, azioneAperta, string.Empty);

                            aggiornaAzione(data, sequenza, azioneChiusa,parametriRisposta, string.Empty);
                        }
                        else
                        {
                            if (!resultStep.IsInitialized.GetValueOrDefault(false))
                            {
                                // per la validazione devo gestire l'eccezione del Result
                                // erroreWFMessaggio = string.Format("[Message]: {0}, [ValidationResult]: {1}", wfResult.Error.Message, JsonSerializer.ObjectToString(resultValidation.validationResult));

                                resultStep = setResult(data, false, sequenzaEseguita, azioneFallita, erroreWFCodice, erroreWFMessaggio);
                                //chiudo l'esecuzione
                                aggiornaDettagli(data, false, azioneFallita, erroreWFMessaggio);
                            }
                            else
                            {
                                resultStep = setResult(data, false, sequenzaEseguita, azioneFallita, erroreWFCodice, erroreWFMessaggio);

                                aggiornaDettagli(data, false, azioneFallita, erroreWFMessaggio);
                            }
                            aggiornaAzione(data, sequenza, azioneFallita, string.Empty, erroreWFMessaggio);
                        }

                    }
                    else
                    {
                        //non ho chiamato nessun Wf
                        //
                        erroreWFCodice = -1;
                        erroreWFMessaggio = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTEXECUTED.AddPar(sequenza.NomeSequenza).Message;
                        resultStep = setResult(data, false, sequenzaEseguita, azioneFallita, erroreWFCodice, erroreWFMessaggio);
                        aggiornaDettagli(data, false, azioneFallita, erroreWFMessaggio);
                        aggiornaAzione(data, sequenza, azioneFallita, string.Empty, erroreWFMessaggio);

                    }
                    // Sono in fase finale --> chiudo anche l'elaborazione
                    if (resultStep.Success && sequenzaEseguita && (sequenza.IDSequenza == sequenzaOperazioni.Operazioni[sequenzaOperazioni.TotaleOperazioni - 1].IDSequenza))
                    {
                        technoCommModelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, true, false, azioneChiusa.IDStatoRichiesta, string.Empty);

                        resultStep.IdStatoOperazione = azioneChiusa.IDStatoRichiesta;
                        resultStep.StatoOperazione = azioneChiusa.StatoRichiesta;
                        resultStep.IsActionDone = true;

                    }


                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, false, false, azioneFallita, ex.HResult, CC.ExceptionHelper.GetMessage(ex));
                aggiornaDettagli(data, false, azioneFallita, CC.ExceptionHelper.GetMessage(ex));
                aggiornaAzione(data, sequenza, azioneFallita, string.Empty, CC.ExceptionHelper.GetMessage(ex));
            }

            return resultStep;
        }
        private StatusServices setServiceContratto(CommContractsSAPExportContractsData data, ReadModel.CommercialContract contract, ReadModel.CommercialContract contractRif, List<CommercialContractServiceEvasionDataDetail> contractEvasion, CommercialContractDetail contractDetail, bool isPriceToSplit, bool isQuantityToSplit, bool isNegotiationInProgressExpired, ref List<DTO.CommercialContractSAPService> newContractServices)
        {
            StatusServices result = new StatusServices();
            result.isPositionSet = true;
            result.isForcedBillingLocked = contractRif.IsBillingLocked || contract.IsBillingLocked ? true : false;
            result.isForcedExpirationSet = false;

            // bool forceNewVersion = false;
            /* lo imposto a false alla prima posizione da aggiornare*/

            DTO.CommercialContractSAPService newServices = new DTO.CommercialContractSAPService();
            newServices.Items = new List<DTO.CommercialContractSAPServiceItem>();
            var arrPosAssigned = (contract.ContractServices.Where(ser => ser.IdPosizioneSAP.GetValueOrDefault(0) > 0).Select(ser => ser.IdPosizioneSAP)).Union(contract.ContractServices.SelectMany(x => x.Items.Where(i => i.IdPosizioneSAP.GetValueOrDefault(0) > 0).Select(i => i.IdPosizioneSAP).Distinct())).ToList();
            int IdPosizioneSAP = arrPosAssigned.Count > 0 ? (int)arrPosAssigned.Max() : 0;
            var serviceRif = readModelInterface.GetCommercialContractServices(data.IDContratto, contractRif.ContractVersionId);
            // genero le posizioni SAP e splitto importi e/o quantità
            foreach (var service in serviceRif)
            {
                CommercialContractServiceDetail detailService = (CommercialContractServiceDetail)contractDetail.Services.Where(ser => ser.Id == service.ServiceId).FirstOrDefault();
                ReadModel.CommercialContractServiceEvasionDataDetail evasionService = contractEvasion.Where(ser => ser.CurrentServiceId == service.ServiceId).FirstOrDefault();
                //i service e gli item eliminati ed evasi non li passo 
                if (!evasionService.IsDeleted || (evasionService.IsDeleted && !evasionService.Items.Any(c => !c.CurrentItem.IsEvaded)))
                {
                    // clono il service e aggiungo gli items splitatti e/o con le posizioni 
                    newServices = SAPHelpers.CopyServiceForSplit(service);
                    if (newServices.IdPosizioneSAP.GetValueOrDefault(0) == 0)
                    {
                        result.isPositionSet = false;
                        IdPosizioneSAP = (int)(arrPosAssigned.Max()).GetValueOrDefault(0) + 10;
                        arrPosAssigned.Add(IdPosizioneSAP);
                        newServices.IdPosizioneSAP = IdPosizioneSAP;
                    }
                    else
                    {
                        IdPosizioneSAP = newServices.IdPosizioneSAP.Value;
                    }
                    
                    List<DTO.CommercialContractSAPServiceItem> newItem = new List<DTO.CommercialContractSAPServiceItem>();
                    foreach (var serviceItem in service.Items)
                    {
                        //controllare l'idarticolo
                        //controllo se l'item può essere preparato 
                        CommercialContractServiceItemEvasionDataDetail currentItemsDetail = contractEvasion.Where(s => s.CurrentServiceId == service.ServiceId).FirstOrDefault().Items.Where(i => i.CurrentItem.CurrentServiceItemId == serviceItem.ServiceItemId).SingleOrDefault();
                        CommercialContractServiceItemEvasionDataDetail evasionItem = evasionService.Items.FirstOrDefault(x => x.CurrentItem.ServiceItemId == serviceItem.ServiceItemId);
                        CommercialContractServiceItemDetail itemDetail = (CommercialContractServiceItemDetail)detailService.ServiceItems.Where(x => x.Id == serviceItem.ServiceItemId).FirstOrDefault();

                        DTO.CommercialContractSAPServiceItem oldItem = new DTO.CommercialContractSAPServiceItem();
                        oldItem = SAPHelpers.CopyItemForSplit(serviceItem);

                        var itemSplitted = SAPHelpers.CopyItemForSplit(serviceItem);
                        // controllo se devo splittare il prezzo

                        bool itemSplittato = false;

                        if (evasionItem != null && (!evasionItem.CurrentItem.IsDeleted || (evasionItem.CurrentItem.IsDeleted && !evasionItem.CurrentItem.IsEvaded)))
                        {
                            if (oldItem.IdPosizioneSAP.GetValueOrDefault(0) == 0)
                            {

                                result.isPositionSet = false;
                                IdPosizioneSAP = (int)(arrPosAssigned.Max()).GetValueOrDefault(0) + 10;
                                arrPosAssigned.Add(IdPosizioneSAP);
                                oldItem.IdPosizioneSAP = IdPosizioneSAP;

                            }
                            else
                            {

                                IdPosizioneSAP = oldItem.IdPosizioneSAP.Value;

                            }
                            if (!isNegotiationInProgressExpired)
                            {
                                bool splitPrz = false;

                                if (isPriceToSplit && service.HasPricesInItemsDetail && serviceItem.PriceOneTime.GetValueOrDefault(0) > 0 && serviceItem.PriceMonthly.GetValueOrDefault(0) > 0)
                                {

                                    splitPrz = true;
                                    result.forceNewVersion = true;

                                    IdPosizioneSAP = (int)arrPosAssigned.Max() + 10;
                                    arrPosAssigned.Add(IdPosizioneSAP);


                                    if (!currentItemsDetail.CurrentItem.IsEvaded && currentItemsDetail.LastItemEvaded.IsEvaded && (currentItemsDetail.CurrentItem.ResultQuantity - currentItemsDetail.CurrentItem.EvadedQuantity) > 0)
                                    {
                                        //TODO PROVA UNATANTUM
                                        //se parzialmente evaso e ho fatto un upgrade della quantità
                                        /*itemSplitted.IdPosizioneSAP = IdPosizioneSAP;
                                        itemSplitted.ServiceItemId = 0;
                                        itemSplitted.PriceMonthly = 0;
                                        itemSplitted.Quantity = currentItemsDetail.LastItemEvaded.ResultQuantity;
                                        itemSplitted.PriceOneTime = currentItemsDetail.LastItemEvaded.ResultOneTimePrice;
                                        itemSplitted.IdPosizioneSAPRif = oldItem.IdPosizioneSAP;
                                        newItem.Add(itemSplitted);

                                        itemSplitted = SAPHelpers.CopyItemForSplit(serviceItem); // riassegno l'item perchè l'ho splittato sopra per le quantità evase

                                        IdPosizioneSAP = (int)arrPosAssigned.Max() + 10;
                                        arrPosAssigned.Add(IdPosizioneSAP);
                                        */

                                        var itemPriceOneTimeSplit = currentItemsDetail.CurrentItem.ResultOneTimePrice / currentItemsDetail.CurrentItem.ResultQuantity;

                                        itemSplitted.IdPosizioneSAP = IdPosizioneSAP;
                                        itemSplitted.ServiceItemId = 0;
                                        itemSplitted.PriceMonthly = 0;
                                        itemSplitted.Quantity = currentItemsDetail.CurrentItem.ResultQuantity - currentItemsDetail.CurrentItem.EvadedQuantity;
                                        itemSplitted.PriceOneTime = itemPriceOneTimeSplit * itemSplitted.Quantity;
                                        itemSplitted.IdPosizioneSAPRif = oldItem.IdPosizioneSAP;

                                        //PER L'EVASIONE RICORSIVA
                                        itemSplitted.OriginalServiceItemID = null;

                                        newItem.Add(itemSplitted);

                                        itemSplittato = true;

                                    }
                                    else if (!currentItemsDetail.CurrentItem.IsEvaded && currentItemsDetail.LastItemEvaded.IsEvaded && (currentItemsDetail.CurrentItem.ResultQuantity - currentItemsDetail.CurrentItem.EvadedQuantity) < 0)
                                    {
                                        //se parzialmente evaso e ho fatto un downgrade della quantità
                                        itemSplitted.IdPosizioneSAP = IdPosizioneSAP;
                                        itemSplitted.ServiceItemId = 0;
                                        itemSplitted.PriceMonthly = 0;
                                        itemSplitted.Quantity = currentItemsDetail.LastItemEvaded.ResultQuantity;
                                        itemSplitted.PriceOneTime = currentItemsDetail.LastItemEvaded.ResultOneTimePrice;
                                        itemSplitted.IdPosizioneSAPRif = oldItem.IdPosizioneSAP;

                                        //PER L'EVASIONE RICORSIVA
                                        //itemSplitted.OriginalServiceItemID = null;

                                        newItem.Add(itemSplitted);

                                        itemSplittato = true;
                                    }
                                    else
                                    {
                                        //TODO PROVA UNATANTUM
                                        if ((!currentItemsDetail.CurrentItem.IsEvaded && !currentItemsDetail.LastItemEvaded.IsEvaded) || currentItemsDetail.CurrentItem.IsEvaded)
                                        {
                                            //se è completamente da evadere o completamente evaso o la quantità non è cambiata 
                                            itemSplitted.IdPosizioneSAP = IdPosizioneSAP;
                                            itemSplitted.ServiceItemId = 0;
                                            itemSplitted.PriceMonthly = 0;
                                            itemSplitted.Quantity = currentItemsDetail.CurrentItem.ResultQuantity;
                                            itemSplitted.PriceOneTime = currentItemsDetail.CurrentItem.ResultOneTimePrice;
                                            itemSplitted.IdPosizioneSAPRif = oldItem.IdPosizioneSAP;

                                            //PER L'EVASIONE RICORSIVA
                                            if (!currentItemsDetail.CurrentItem.IsEvaded)
                                            {
                                                itemSplitted.OriginalServiceItemID = null;                                                
                                            }
                                            else 
                                            {
                                                itemSplittato = true;
                                            }

                                            newItem.Add(itemSplitted);                                           
                                        }
                                    }

                                    oldItem.PriceOneTime = 0;

                                }

                                //verifico se l'item corrente dell'ultima revisione non è evaso e se esite un previous item evaso
                                //if (service.HasPricesInItemsDetail && !currentItemsDetail.CurrentItem.IsEvaded && currentItemsDetail.LastItemEvaded.IsEvaded)
                                if (service.HasPricesInItemsDetail && !currentItemsDetail.CurrentItem.IsEvaded && currentItemsDetail.LastItemEvaded.IsEvaded && ((currentItemsDetail.CurrentItem.ResultQuantity != currentItemsDetail.LastItemEvaded.ResultQuantity) || (currentItemsDetail.CurrentItem.ResultMonthlyPrice != currentItemsDetail.LastItemEvaded.ResultMonthlyPrice)))
                                {

                                    if (splitPrz) //risplitto l'item se lo già splittato per il prezzo
                                    {
                                        itemSplitted = SAPHelpers.CopyItemForSplit(serviceItem);
                                        //azzero il price one time perchè è già stato splittato
                                        itemSplitted.PriceOneTime = 0;
                                        oldItem.PriceOneTime = 0;
                                    }
                                    else
                                    {
                                        itemSplitted.PriceOneTime = currentItemsDetail.CurrentItem.ResultOneTimePrice;
                                        oldItem.PriceOneTime = currentItemsDetail.LastItemEvaded.ResultOneTimePrice;
                                    }

                                    result.forceNewVersion = true;
                                    IdPosizioneSAP = (int)arrPosAssigned.Max() + 10;
                                    arrPosAssigned.Add(IdPosizioneSAP);
                                    itemSplitted.IdPosizioneSAP = IdPosizioneSAP;
                                    itemSplitted.ServiceItemId = 0;
                                    itemSplitted.PriceMonthly = currentItemsDetail.CurrentItem.ResultMonthlyPrice;
                                    itemSplitted.Quantity = currentItemsDetail.CurrentItem.ResultQuantity;
                                    itemSplitted.IdPosizioneSAPRif = oldItem.IdPosizioneSAP;

                                    //PER L'EVASIONE RICORSIVA
                                    itemSplitted.OriginalServiceItemID = null;

                                    newItem.Add(itemSplitted);

                                    oldItem.Quantity = currentItemsDetail.LastItemEvaded.ResultQuantity;
                                    oldItem.PriceMonthly = currentItemsDetail.LastItemEvaded.ResultMonthlyPrice;

                                    itemSplittato = true;

                                }

                                if (!itemSplittato) oldItem.OriginalServiceItemID = null; //serve per l'evasione, quindi tutti quelli con OriginalServiceItemID vanno evasi
                            
                            }

                            newServices.Items.Add(oldItem);
                            
                        }
                    }

                    if (newItem.Count > 0)
                    {
                        newServices.Items.AddRange(newItem);
                    }
                    if (!isNegotiationInProgressExpired)
                    {
                        if (newServices.ServiceType == DTO.CommercialContractServiceType.Sconto)
                        {
                            newServices.PriceMonthly = newServices.Items.Sum(item => (item.PriceMonthly.GetValueOrDefault(0)));
                            newServices.PriceOneTime = newServices.Items.Sum(item => (item.PriceOneTime.GetValueOrDefault(0)));
                        }
                        else
                        {
                            newServices.PriceMonthly = newServices.Items.Sum(item => (item.IsDiscountArticle ? 0 : item.PriceMonthly.GetValueOrDefault(0)));
                            newServices.PriceOneTime = newServices.Items.Sum(item => (item.IsDiscountArticle ? 0 : item.PriceOneTime.GetValueOrDefault(0)));
                        }
                    }
                    newContractServices.Add(newServices);
                }
            }
            return result;
        }
        private CommercialContractSAPPreparaExport_DataProcessed impostaScadenzaServer(CommContractsSAPExportContractsData data, ReadModel.CommercialContract contract)
        {
            var resultStep = initResult(data, false);
            int contractId, versionId;
            contractId = contract.ContractId;
            versionId = contract.ContractVersionId.GetValueOrDefault(1);
            DTO.TransationResult tr = new DTO.TransationResult();
            try
            {
                //CommContractsSAPSetServerExpirationDate
                //CommContractsSAPSetDataToPreventOrder
                tr = technoCommModelInterface.CommContractsSAPSetServerExpirationDate(contractId, versionId);
                if (tr.ReturnValue >= 0)
                {
                    resultStep.Success = true;
                }
                else
                {
                    // se c'è un errore interrompo
                    resultStep = setResult(data, false, false, azioneFallita, tr.ReturnValue, tr.DescErrore);
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, false, false, azioneFallita, ex.HResult, ex.Message);

            }
            return resultStep;
        }
        private CommercialContractSAPPreparaExport_DataProcessed impostaBloccoFatturazione(CommContractsSAPExportContractsData data, ReadModel.CommercialContract contract)
        {
            var resultStep = initResult(data, false);
            int contractId, versionId;
            contractId = contract.ContractId;
            versionId = contract.ContractVersionId.GetValueOrDefault(1);
            DTO.TransationResult tr = new DTO.TransationResult();
            try
            {
                //CommContractsSAPSetServerExpirationDate
                //CommContractsSAPSetDataToPreventOrder
                tr = technoCommModelInterface.CommContractsSAPSetDataToPreventOrder(contractId, null);
                if (tr.ReturnValue >= 0)
                {
                    resultStep.Success = true;
                }
                else
                {
                    // se c'è un errore interrompo
                    resultStep = setResult(data, false, false, azioneFallita, tr.ReturnValue, tr.DescErrore);
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, false, false, azioneFallita, ex.HResult, ex.Message);

            }
            return resultStep;
        }
        private CommercialContractSAPPreparaExport_DataProcessed salvaPosizioniSAP(CommContractsSAPExportContractsData data, ReadModel.CommercialContract contract, List<DTO.CommercialContractSAPService> newServices)
        {
            var resultStep = initResult(data, false);
            string modifiedBy = UserContext.UserName;
            DateTime modifiedOn = DateTime.UtcNow;
            int contractId, versionId;
            contractId = contract.ContractId;
            versionId = contract.ContractVersionId.GetValueOrDefault(1);
            DTO.TransationResult tr = new DTO.TransationResult();
            try
            {
                if (newServices != null)
                {
                    foreach (DTO.CommercialContractSAPService service in newServices)
                    {
                        tr = technoCommModelInterface.CommContractsSAPPropagateIdPosizioneSAP(contractID: contract.ContractId, contractVersionID: contract.ContractVersionId, serviceID: service.ServiceId, idPosizioneSAP: service.IdPosizioneSAP, savedBy: modifiedBy, savedOn: modifiedOn);
                        if (tr.ReturnValue > 0)
                        {
                            resultStep.Success = true;
                            // la posizione aggiunta non può essere impostata devo farlo in update del contratto 

                            foreach (DTO.CommercialContractSAPServiceItem serviceItem in service.Items.Where(x => x.ServiceItemId > 0 && x.ArticleId.HasValue))
                            {
                                tr = technoCommModelInterface.CommContractsSAPPropagateIdPosizioneSAP(contractID: contract.ContractId, contractVersionID: contract.ContractVersionId, serviceID: service.ServiceId, serviceItemID: serviceItem.ServiceItemId, idPosizioneSAP: serviceItem.IdPosizioneSAP, idPosizioneSAPRif: serviceItem.IdPosizioneSAPRif, activationDate: serviceItem.ActivationDate, expirationDate: serviceItem.ExpirationDate, autoSetDate:true, savedBy: modifiedBy, savedOn: modifiedOn);


                                if (tr.ReturnValue > 0)
                                {
                                    resultStep.Success = true;

                                }
                                else
                                {
                                    // se c'è un errore interrompo
                                    return resultStep = setResult(data, false, false, azioneFallita, tr.ReturnValue, tr.DescErrore);
                                }
                            }
                        }
                        else
                        {
                            // se c'è un errore interrompo
                            return  resultStep = setResult(data, false, false, azioneFallita, tr.ReturnValue, tr.DescErrore);
                            
                        }

                    }
                }
                else
                {
                    resultStep.Success = true;
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, false, false, azioneFallita, ex.HResult, ex.Message);

            }
            return resultStep;
        }
        private CommContractSAPOperazione initSequenza()
        {
            CommContractSAPOperazione argSequenza = new CommContractSAPOperazione
            {
                IDSequenza = -1,
                NomeSequenza = String.Empty
            };

            return argSequenza;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed aggiornaDettagli(CommContractsSAPExportContractsData data, bool isPhaseInit, CommercialContractSAPStatiRichieste statoAzione, string messaggioElaborazione)
        {
            var resultStep = initResult(data, isPhaseInit);
            try
            {
                technoCommModelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, true, false, statoAzione.IDStatoRichiesta, messaggioElaborazione);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, isPhaseInit, false, azioneFallita, ex.HResult, ex.Message);
            }

            return resultStep;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed aggiornaAzione(CommContractsSAPExportContractsData data, CommContractSAPOperazione sequenza, CommercialContractSAPStatiRichieste statoAzione, string parametriRisposta, string messaggioElaborazione)
        {
            var resultStep = initResult(data, true);
            try
            {
                technoCommModelInterface.InsertOrUpdateCommContractsSAPExportContractsPrepareAction(data.IDExport, sequenza.IDSequenza, sequenza.NomeSequenza, parametriRisposta, statoAzione.IDStatoRichiesta, messaggioElaborazione);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, true, false, azioneFallita, ex.HResult, ex.Message);
            }
            return resultStep;
        }

        private class StatusServices
        {
            internal bool forceNewVersion { get; set; }
            internal bool isForcedBillingLocked { get; set; }
            internal bool isPositionSet { get; set; }
            internal bool isUpdated { get; set; }
            internal bool isConfirmed { get; set; }
            internal bool isEvaded { get; set; }
            internal bool isForcedExpirationSet { get; set; }
            internal bool isSuccess { get; set; }
        }

        public override void Reverse()
        {

        }
    }
}
