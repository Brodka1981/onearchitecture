using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.Generic;
using Aruba.Business.ReadModel;
using System.Configuration;
using System.Transactions;
using CC = Aruba.Workflow.Operator.CommercialContract;



namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractSAPResetPrepara : OperationBase<DTO.CommercialContractSAPResetPreparaRequest, bool, CC.SysIntConnector.CommercialContractSAPResetPreparaValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCommercialContractSAPResetPrepara(DTO.CommercialContractSAPResetPreparaRequest parameter) : base(parameter) { }
      
        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
        private DTO.CommercialContractFromSAPDefaultValues SAPDefaultValues = new DTO.CommercialContractFromSAPDefaultValues();
        private static CommercialContractSAPStatiRichieste azioneAperta = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste azioneChiusa = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste azioneFallita = new CommercialContractSAPStatiRichieste();

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        static OPCommercialContractSAPResetPrepara()
        {
            azioneAperta = SAPHelpers.GetStatoRichiestaAperta();
            azioneChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            azioneFallita = SAPHelpers.GetStatoRichiestaFallita();
        }

        public override void Run()
        {
            //int transactionTimeout = ConfigurationManager.AppSettings["ContractExportSAPTransactionTimeoutSec"].ToInt(60);
            //int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractsEvasionTransactionTimeoutSec"].ToInt(60);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            
            int idExport = Parameter.IDExport;
            int idContratto = Parameter.IDContratto;
            int idVersione = Parameter.IDVersione;
            string codiceContratto = string.Empty;
            int versionToReset = Parameter.IDVersione;
            bool isResetOK = false;
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            ReadModel.CommercialContract contract = new ReadModel.CommercialContract();
            try
            {
                //using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
              // using (var transactionResetPrep = new TransactionScope())
              //  {
                    List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = new List<ReadModel.CommContractsSAPExportContractsData>();

                    dataToProcess = readModelInterface.GetCommContractSAPExportContracts(idExport: idExport);

                    if (dataToProcess == null || dataToProcess.Count <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_DATANOTEXIST);
                    }

                    ReadModel.CommContractsSAPExportContractsData contractToReset = dataToProcess[0];
                    if (contractToReset.prep_IDDetail.GetValueOrDefault(-1) < 0 || contractToReset.IDStatoPreparazione.GetValueOrDefault(azioneAperta.IDStatoRichiesta)== azioneChiusa.IDStatoRichiesta)
                    {
                        //preparazione inesistente o chiusa con successo
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_RESETNOTADMITTED);
                    }
                   
                    idContratto = contractToReset.IDContratto;
                    idVersione = contractToReset.IDVersione;
                    codiceContratto = contractToReset.CodiceContratto;

                    versionToReset = idVersione;

                    contract = readModelInterface.GetCommercialContract(idContratto);
                    
                    int currentVersionToCheck = CheckVersionToReset(contract, contractToReset);

                    if (currentVersionToCheck == idVersione)
                    {
                        //reset non ammesso su stessa revisione
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_RESETNOTADMITTED);
                    }
                    else
                    {
                        versionToReset = contract.ContractVersionId.GetValueOrDefault(currentVersionToCheck); 
                    }

                    wfResult = AnnullaMultiordine(contractToReset, versionToReset);
                    
                    isResetOK = wfResult.Success;
                    if (wfResult.Success)
                    {
                        isResetOK = JsonSerializer.StringToObject<bool>(wfResult.ResultValue);
                        contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                    }
                    else
                    {
                        throw wfResult.Error;
                    }

                    if (isResetOK)
                    {
                        wfResult = TornaInBozza(contractToReset,contract);
                        isResetOK = wfResult.Success;
                        
                        if (wfResult.Success)
                        {
                            contract = SAPDataMappingHelper.GetParsedResult<ReadModel.CommercialContract>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                        }
                        else
                        {
                            throw wfResult.Error;
                        }
                    }

                    if (isResetOK)
                    {                        
                        wfResult = EliminaBozza(contractToReset, contract);
                        isResetOK = wfResult.Success;

                        if (wfResult.Success)
                        {
                            wfResult.ResultValue = JsonSerializer.ObjectToString<bool>(true);
                            contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                        }
                        else
                        {
                            throw wfResult.Error;
                        }
                    }

                    if (isResetOK) {

                        wfResult = ReimpostaStatoExport(contractToReset, contract);

                        isResetOK = wfResult.Success;

                        if (wfResult.Success)
                        {
                            wfResult.ResultValue = JsonSerializer.ObjectToString<bool>(true);
                            contract = SAPDataMappingHelper.GetParsedResult<bool>(wfResult.ResultValue, idContratto, idVersione, codiceContratto);
                        }
                        else
                        {
                            throw wfResult.Error;
                        }

                    }
                    
                 //   transactionResetPrep.Complete();
                //}
                Result = isResetOK;

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }
        private int CheckVersionToReset(ReadModel.CommercialContract contract, CommContractsSAPExportContractsData contractToReset)
        {
            /* cerco la prima versione della richiesta */
            int idVersionToCheck= contractToReset.IDVersione;
            string operazioneUpdate = "WFUpdateCommercialContractSAP";
            int idExport = contractToReset.IDExport;
            bool isAllPositionSet = false;
            string parametriRisposta = string.Empty;
            
            if (contract == null)
            {
                return idVersionToCheck;
            }
            CommContractSAPSequenzaOperazioni sequenzaPreparazione = SAPHelpers.GetSequenzaOperazioniPreparazione(ReadModel.Enums.CommercialContractSAPPreparaExportAzioni.Prepara);
            CommContractSAPSequenzaOperazioni sequenzaNormalizzazione = SAPHelpers.GetSequenzaOperazioniPreparazione(ReadModel.Enums.CommercialContractSAPPreparaExportAzioni.Normalizza);
            CommContractSAPOperazione sequenzaUpdatePreparazione = sequenzaPreparazione.Operazioni.Where(prep => prep.NomeSequenza.Contains(operazioneUpdate)).FirstOrDefault();
            CommContractSAPOperazione sequenzaUpdateNormalizzazione = sequenzaNormalizzazione.Operazioni.Where(norm => norm.NomeSequenza.Contains(operazioneUpdate)).FirstOrDefault();

            List<CommercialContractSAPExportContractsPrepareAction> listaAzioni = readModelInterface.GetCommercialContractSAPExportContractsPrepareAction(idExport: idExport);

            //il primo passaggio è uguale in entrambi i casi
            if (listaAzioni.Exists(x => x.IDSequenza == sequenzaPreparazione.Operazioni[0].IDSequenza && x.Eseguita))
            {
                /* lo step 1 è concluso */
                isAllPositionSet = contract.ContractServices.All(service => service.IdPosizioneSAP.GetValueOrDefault(0) != 0 && service.Items.All(item => item.IdPosizioneSAP.GetValueOrDefault(0) != 0));

                /* versione iniziale della richiesta */
                parametriRisposta = listaAzioni.Where(azione => azione.IDSequenza == sequenzaPreparazione.Operazioni[0].IDSequenza).SingleOrDefault().ParametriRisposta;
                var contractPrev = JsonSerializer.StringToObject<ReadModel.CommercialContract>(parametriRisposta);
                /* verifico se ho iniziato uno step successivo e tutte le posizioni SAP sono impostate */
                if (listaAzioni.Count > 1 && isAllPositionSet)
                {
                    /* se esiste l'update */
                    if (listaAzioni.Exists(azione => azione.NomeSequenza.Contains(operazioneUpdate)
                        && (azione.IDSequenza == sequenzaUpdatePreparazione.IDSequenza || azione.IDSequenza == sequenzaUpdateNormalizzazione.IDSequenza)))
                    {
                        /* versione dell'update */
                        CommercialContractSAPExportContractsPrepareAction sequenzaUpdate = listaAzioni.Where(azione => azione.NomeSequenza.Contains(operazioneUpdate) && (azione.IDSequenza == sequenzaUpdatePreparazione.IDSequenza || azione.IDSequenza == sequenzaUpdateNormalizzazione.IDSequenza)).FirstOrDefault();
                        /* se l'update è andato a buon fine prendo la revisione dell'elaborazione precedente */
                        if (sequenzaUpdate.Eseguita)
                        {
                            /* prendo la revisione dell'operazione precedente */
                            idVersionToCheck = contractPrev.ContractVersionId.Value;
                        }
                        else //l'update è andato in errore
                        {
                            /* prendo la revisione del contratto attuale */
                            idVersionToCheck = contract.ContractVersionId.Value;
                        }

                    }
                    else //non c'è l'update 
                    {
                        /* prendo la revisione del contratto attuale */
                        idVersionToCheck = contract.ContractVersionId.Value;
                    }

                }
                else
                {
                    /* non ho iniziato l'update o le posizioni SAP non sono impostate */
                    idVersionToCheck = contract.ContractVersionId.Value;
                }

            }
            else
            {
                //non è concluso lo step 1 o non è iniziato la revisione è quella del contratto
                idVersionToCheck = contract.ContractVersionId.Value;
            }
            return idVersionToCheck;
        }
 
        private MessageBrokerResponse AnnullaMultiordine(CommContractsSAPExportContractsData contractToReset, int versionToReset)
        {
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            try
            {
                CommercialContractMultiOrderInfo MultiOrders = (CommercialContractMultiOrderInfo)readModelInterface.GetCommercialContractMultiOrders(contractToReset.IDContratto).MultiOrders.Where(mOrder => mOrder.ContractVersionId == versionToReset && !mOrder.Canceled).SingleOrDefault();
                if (MultiOrders != null)
                {
                    DTO.MultiorderCommercialContracts multiOrder = new DTO.MultiorderCommercialContracts
                    {
                        MultiorderId = MultiOrders.MultiOrderID
                    };
                    wfResult = ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCancelMultiorderCommercialContracts", multiOrder, false);
                }
                else // Multiordine inesistente
                {
                    if (contractToReset.IDVersione <= versionToReset) {
                        wfResult = new MessageBrokerResponse
                        {
                            Success = true,
                            ResultValue = JsonSerializer.ObjectToString<bool>(true)
                        };
                    }
                }
                
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                wfResult = new MessageBrokerResponse
                {
                    Success = false,
                    Error = new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_EXCEPTION, e))
                    {
                        SystemException = e
                    }
                };

            }

            return wfResult;
        }
        private MessageBrokerResponse TornaInBozza(CommContractsSAPExportContractsData contractToReset, ReadModel.CommercialContract contract)
        {
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            try
            {
                string originalContract = JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract);
                if (contract.IsDraft)
                { // se è già in bozza devo solo eliminarla

                    wfResult.Success = true;
                    wfResult.ResultValue =originalContract;

                }
                else
                {
                    DTO.CommercialContractUpdate contractToRevert = SAPDataMappingHelper.GetParsedData<ReadModel.CommercialContract, DTO.CommercialContractUpdate>(JsonSerializer.ObjectToString<ReadModel.CommercialContract>(contract));
                    contractToRevert.IsDraft = true;
                    contractToRevert.ForceNewVersion = false;
                    wfResult = ExecuteWorkflow<DTO.CommercialContractUpdate>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractChangeToDraft", contractToRevert, false);
                }

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                wfResult = new MessageBrokerResponse
                {
                    Success = false,
                    Error = new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_EXCEPTION, e))
                    {
                        SystemException = e
                    }
                };
            }

            return wfResult;
        }

        private MessageBrokerResponse EliminaBozza(CommContractsSAPExportContractsData contractToReset, ReadModel.CommercialContract contract)
        {
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            try
            {
              
                string contractStamp = readModelInterface.GetCommercialContractBasicInfo(contractToReset.IDContratto).ContractStamp;
                DTO.DeleteContractRequest contractToDelete = new DTO.DeleteContractRequest { 
                    ContractId=contractToReset.IDContratto,
                    ContractStamp=contractStamp
                };
                wfResult = ExecuteWorkflow<DTO.DeleteContractRequest>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFDeleteCommercialContract", contractToDelete, false);

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                wfResult = new MessageBrokerResponse
                {
                    Success = false,
                    Error = new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_EXCEPTION, e))
                    {
                        SystemException = e
                    }
                };
            }

            return wfResult;
        }

        private MessageBrokerResponse ReimpostaStatoExport(CommContractsSAPExportContractsData contractToReset, ReadModel.CommercialContract contract)
        {
            
            MessageBrokerResponse wfResult = new MessageBrokerResponse();           
            try
            {
                
                var idExport = technoCommModelInterface.InsertOrUpdateCommContractsSAPExportContracts(contractToReset.IDContratto,null, contractToReset.IDCloudComputing, false, true, false, azioneAperta.IDStatoRichiesta, null);
                if (idExport > 0)
                {
                    // aggiungere il reset dei dettagli
                    wfResult = ReimpostaStatoAzioniExport(contractToReset, contract, idExport);
                    
                    if (wfResult.Success)
                    {
                        wfResult.ResultValue= JsonSerializer.ObjectToString<bool>(true);
                    }
                    else
                    {
                        throw wfResult.Error;
                    }

                   
                }
                else
                {
                    wfResult = new MessageBrokerResponse
                    {
                        Success = false,
                        Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED)
                    };
                                       
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                wfResult = new MessageBrokerResponse
                {
                    Success = false,
                    Error = new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_EXCEPTION, e))
                    {
                        SystemException = e
                    }
                };
            }

            return wfResult;
        }
        private MessageBrokerResponse ReimpostaStatoAzioniExport(CommContractsSAPExportContractsData contractToReset, ReadModel.CommercialContract contract, int idExport)
        {

            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            List<CommercialContractSAPExportContractsPrepareAction> listaAzioni = new List<CommercialContractSAPExportContractsPrepareAction>();
            try
            {
                // aggiungere il reset dei dettagli ad esclusione del primo 
                listaAzioni = readModelInterface.GetCommercialContractSAPExportContractsPrepareAction(idExport: idExport).Where(azione=> azione.IDSequenza!=0).ToList();
                bool isActionReset = true;
                int idAction = 0;
                if (listaAzioni.Count > 0)
                {
                    foreach (var azione in listaAzioni.OrderByDescending(x => x.IDSequenza).ToList())
                    {
                        idAction = technoCommModelInterface.InsertOrUpdateCommContractsSAPExportContractsPrepareAction(idExport, azione.IDSequenza, azione.NomeSequenza, null, azioneAperta.IDStatoRichiesta, null);
                        if(idAction<=0)
                            isActionReset = false;
                    }
                    if (isActionReset)
                    {
                        wfResult = new MessageBrokerResponse
                        {
                            Success = true,
                            ResultValue = JsonSerializer.ObjectToString<bool>(true)
                        };
                    }
                    else
                    {
                        wfResult = new MessageBrokerResponse
                        {
                            Success = false,
                            Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED)
                        };
                    }
                }
                else /* non ci sono dati da resettare */
                {
                    wfResult = new MessageBrokerResponse
                    {
                        Success = true,
                        ResultValue = JsonSerializer.ObjectToString<bool>(true)
                    };
                }
              
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                wfResult = new MessageBrokerResponse
                {
                    Success = false,
                    Error = new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_EXCEPTION, e))
                    {
                        SystemException = e
                    }
                };
            }

            return wfResult;
        }

        public override void Reverse()
        {

        }
    }
}
