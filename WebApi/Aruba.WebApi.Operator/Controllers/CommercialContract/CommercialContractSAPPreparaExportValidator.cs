using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractSAPPreparaExportValidator
    {
        private readonly TECHNO_COMM_ReadModelInterface readModel;

        public CommercialContractSAPPreparaExportValidator(UserContext userContext)
        {
            readModel = new TECHNO_COMM_ReadModelInterface(userContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModel);
        }
        private static SAPHelpers SAPHelpers = new SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
        private static ReadModel.CommercialContractSAPStatiRichieste azioneAperta = new ReadModel.CommercialContractSAPStatiRichieste();
        private static ReadModel.CommercialContractSAPStatiRichieste azioneChiusa = new ReadModel.CommercialContractSAPStatiRichieste();
        private static ReadModel.CommercialContractSAPStatiRichieste azioneFallita = new ReadModel.CommercialContractSAPStatiRichieste();

        static CommercialContractSAPPreparaExportValidator()
        {
            azioneAperta = SAPHelpers.GetStatoRichiestaAperta();
            azioneChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            azioneFallita = SAPHelpers.GetStatoRichiestaFallita();

        }
        public ReadModel.CommercialContractSAPPreparaExportResponse ValidateExportCloud(DTO.CommercialContractSAPPreparaExportRequest data)
        {

            if (data == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }
            List<string> contractsPreparedResult = new List<string>();
            List<string> contractsToPrepareResult = new List<string>();
            List<string> contractsExportedResult = new List<string>();
            List<string> contractsDowngradeToEvadeResult = new List<string>();

            List<ReadModel.CommContractsSAPExportContractsData> contractsToProcess = new List<ReadModel.CommContractsSAPExportContractsData>();
            // mettere i controlli qui
            if (data.IsToValidate.GetValueOrDefault(false))
            {

                contractsToProcess = SAPDataMappingHelper.GetParsedDataForPrepareExport(data, false, false);

                if (contractsToProcess.Count > 0)
                {

                    contractsToPrepareResult = ValidateCloud(data, contractsToProcess);
                    contractsExportedResult = ValidateExported(data, contractsToProcess);
                }
                else
                {
                    // Errore non ci sono contratti da elaborare
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACTNOTSPECIFIED);
                }
            }
            return new ReadModel.CommercialContractSAPPreparaExportResponse
            {
                IsValid = false//!data.IsToValidate.GetValueOrDefault(false)
              || (contractsToProcess.Count > 0
                  && contractsPreparedResult.Count == 0
                  && contractsToPrepareResult.Count == 0
                  && contractsExportedResult.Count == 0
                  && contractsDowngradeToEvadeResult.Count == 0),
                ContractsPrepared = contractsPreparedResult,
                ContractsToPrepare = contractsToPrepareResult,
                ContractsExported = contractsExportedResult,
                ContractsDowngradeToEvade = contractsDowngradeToEvadeResult,
                ContractProcessed = new List<ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed>()
            };
        }
        public ReadModel.CommercialContractSAPPreparaExportResponse ValidatePreparaExport(DTO.CommercialContractSAPPreparaExportRequest data)
        {

            if (data == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            List<string> contractsPreparedResult = new List<string>();
            List<string> contractsToPrepareResult = new List<string>();
            List<string> contractsExportedResult = new List<string>();
            List<string> contractsDowngradeToEvadeResult = new List<string>();

            List<ReadModel.CommContractsSAPExportContractsData> contractsToProcess = new List<ReadModel.CommContractsSAPExportContractsData>();
            var json = new JavaScriptSerializer().Serialize(contractsToProcess);
            if (data.IsToValidate.GetValueOrDefault(false))
            {

                contractsToProcess = SAPDataMappingHelper.GetParsedDataForPrepareExport(data, false, false);

                if (contractsToProcess.Count > 0)
                {
                    contractsPreparedResult = ValidatePrepared(data, contractsToProcess);
                    contractsToPrepareResult = ValidateToPrepare(data, contractsToProcess);
                    contractsExportedResult = ValidateExported(data, contractsToProcess);
                    contractsDowngradeToEvadeResult = ValidateDowngradeToEvade(data, contractsToProcess);
                }
                else
                {
                    // Errore non ci sono contratti da elaborare
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACTNOTSPECIFIED);
                }
            }

            return new ReadModel.CommercialContractSAPPreparaExportResponse
            {
                IsValid = !data.IsToValidate.GetValueOrDefault(false)
                || (contractsToProcess.Count > 0
                    && contractsPreparedResult.Count == 0
                    && contractsToPrepareResult.Count == 0
                    && contractsExportedResult.Count == 0
                    && contractsDowngradeToEvadeResult.Count == 0),
                ContractsPrepared = contractsPreparedResult,
                ContractsToPrepare = contractsToPrepareResult,
                ContractsExported = contractsExportedResult,
                ContractsDowngradeToEvade = contractsDowngradeToEvadeResult,
                ContractProcessed = new List<ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed>()
            };
        }
        private List<string> ValidatePrepared(CommercialContractSAPPreparaExportRequest data, List<ReadModel.CommContractsSAPExportContractsData> contracts)
        {
            var result = new List<string>();
            if (data.IsToPrepare.GetValueOrDefault(false))
                result = contracts.Where(contratto => contratto.IDStatoPreparazione.GetValueOrDefault(azioneAperta.IDStatoRichiesta) == azioneChiusa.IDStatoRichiesta).Select(x => x.CodiceContratto).ToList();

            return result;
        }

        private List<string> ValidateExported(CommercialContractSAPPreparaExportRequest data, List<ReadModel.CommContractsSAPExportContractsData> contracts)
        {

            var result = new List<string>();
            if (data.IsToExport.GetValueOrDefault(false))
                result = contracts.Where(contratto => contratto.IDStatoExport.GetValueOrDefault(azioneAperta.IDStatoRichiesta) == azioneChiusa.IDStatoRichiesta).Select(x => x.CodiceContratto).ToList();

            return result;
        }

        private List<string> ValidateToPrepare(CommercialContractSAPPreparaExportRequest data, List<ReadModel.CommContractsSAPExportContractsData> contracts)
        {
            var result = new List<string>();
            if (data.IsToExport.GetValueOrDefault(false))
                result = contracts.Where(contratto => contratto.IDStatoPreparazione.GetValueOrDefault(azioneAperta.IDStatoRichiesta) != azioneChiusa.IDStatoRichiesta).Select(x => x.CodiceContratto).ToList();

            return result;
        }

        private List<string> ValidateDowngradeToEvade(CommercialContractSAPPreparaExportRequest data, List<ReadModel.CommContractsSAPExportContractsData> contracts)
        {
            var result = new List<string>();

            //List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> commContractSAPServiceItemsDowngradeToEvadeAllContracts = new List<CommContractSAPServiceItemDowngradeToEvade>();

            //if (commContractSAPServiceItemsDowngradeToEvadeAllContracts!=null) && commContractSAPServiceItemsDowngradeToEvadeAllContracts.Count > 0
            //{            
            foreach (ReadModel.CommContractsSAPExportContractsData contract in contracts.Where(x => x.IDStatoPreparazione.GetValueOrDefault(azioneAperta.IDStatoRichiesta) != azioneChiusa.IDStatoRichiesta) )
            {
                var exists = SAPHelpers.GetCommContractSAPServiceItemsDowngradeToEvade(idContratto: contract.IDContratto, getCloudServiceItem: false);
                if (exists) //(SAPHelpers.hasCommContractSAPDowngradeToEvade(commContractSAPServiceItemsDowngradeToEvadeAllContracts, contract.IDContratto))
                {
                    result.Add(contract.CodiceContratto);
                }
            }
            //}

            return result;
        }
        public List<CommercialContractSAPValidationResult> ValidateExportCloud(CommercialContractSAPPreparaExportRequest data, CommContractsSAPExportContractsData contract, List<CommContractsSAPContractsCloudComputingData> commContractsCloud)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            string additionalMsg1 = string.Empty;
            string additionalMsg2 = string.Empty;
            bool hasError = false;

            // validationResults = addValidationResult(validationResults, checkMesiDurataContratto(data, metodo));
            string contractCode = contract.CodiceContratto;
            string login = string.Empty;
            int? idCloudComputing = contract.IDCloudComputing;
            int IDContratto = contract.IDContratto;
            DateTime Today = DateTime.Now;
            var cloudContractList = commContractsCloud.Where(contr => contr.IDCloudComputing == idCloudComputing).ToList();
            /* il codice contratto porebbe non esistere usare la login*/
            if (cloudContractList.Count > 0)
            {
                cloudContractList.ForEach(cloudContract =>
                {
                    login = cloudContract.Login;

                    if (!cloudContract.CustomerID.HasValue) //Anagrafica Mancante 
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "CustomerID" })));
                    if (String.IsNullOrWhiteSpace(cloudContract.Login)) //Login Mancante
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "Login" })));
                    if (String.IsNullOrWhiteSpace(cloudContract.CodiceContratto)) //Codice Contratto Mancante
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "CodiceContratto" })));
                    if (cloudContract.FlexibleContractID <= 0)//IDContratto mancante in Flex
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "FlexibleContractID" })));
                    if (cloudContract.CommContractsID.GetValueOrDefault(0) <= 0) //Contratto inesistente in PCC
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "CommContractsID" })));
                    if (!cloudContract.DataDecorrenza.HasValue) //Data Contratto Mancante
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "DataDecorrenza" })));
                    if (cloudContract.MesiDurataContratto.GetValueOrDefault(0) <= 0)//Mesi Durata Contratto Mancanti
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "MesiDurataContratto" })));
                    if (!cloudContract.idTerminiPagamento.HasValue)//Termini di Pagamento Mancanti
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "idTerminiPagamento" })));
                    if (!cloudContract.idTerminiPagamentoOneTime.HasValue)//Termini di Pagamento UnaTantum Mancanti
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "idTerminiPagamentoOneTime" })));
                    if (!cloudContract.idTipoFatturazione.HasValue)//Tipo Fatturazione Mancante
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELD_IS_NULL, true, (new object[] { "idTipoFatturazione" })));
                    if (cloudContract.AutoRinnovabile && cloudContract.MesiDurataRinnovo <= 0) // THEN ' Rinnovo Tacito senza Durata Rinnovo - Dati Inconsistenti'
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELDS_DATA_NOT_MATCH, true, (new object[] { "AutoRinnovabile", "MesiDurataRinnovo" })));
                    /*if (cloudContract.Cloud_idTipoFatturazione.HasValue && cloudContract.Contr_idTipoFatturazione.HasValue
                            && cloudContract.Cloud_idTipoFatturazione != cloudContract.Contr_idTipoFatturazione)//Tipo Fatturazione Diversa in PCC (flex='+LTRIM(STR(flex.InvoiceFrequency))+ '<> PCC='+LTRIM(STR(Contr.MonthlyFrequency))+')'
                    {
                        additionalMsg1 = "flex = " + cloudContract.Cloud_idTipoFatturazione.Value.ToString();
                        additionalMsg2 = "PCC = " + cloudContract.Contr_idTipoFatturazione.Value.ToString();
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_FIELDS_VALUE_NOTEQUAL, true, (new object[] { "idTipoFatturazione", additionalMsg1, additionalMsg2 })));
                    }*/
                    if (cloudContract.IsDisabled.GetValueOrDefault(false)) //Disdetto o Disattivato da Subentro
                    {
                        additionalMsg1 = cloudContract.IsMigrated.GetValueOrDefault(false) ? cloudContract.MigrationNote : string.Empty;
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_DISABLED, true, (new object[] { additionalMsg1 })));
                    }
                    if (cloudContract.ContractExpirationDate.HasValue)
                    {
                        if (cloudContract.ContractExpirationDate.Value < Today)
                        {
                            additionalMsg1 = cloudContract.ContractExpirationDate.Value.ToString("dd/MM/yyyy");
                            additionalMsg2 = string.Empty;
                            hasError = true;

                            if (cloudContract.AutoRinnovabile)
                            {
                                //Scaduto con Tacito rinnovo -- Errore Rinnovo Contratto bloccato
                                additionalMsg2 = "Error Contract not renewed";
                            }
                            else
                            {
                                if (cloudContract.Contr_NegotiationInProgress.GetValueOrDefault(false)) //Scaduto senza Tacito rinnovo con Trattativa in corso
                                    hasError = false;
                            }
                            if (hasError)
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_EXPIRED, true, (new object[] { additionalMsg1, additionalMsg2 })));

                        }
                        else // il contratto non è scaduto ma non è stato generato l'ordine di rinnovo
                        {
                            // controllo da togliere 
                            additionalMsg1 = cloudContract.NextRenewServiceDate.Value.ToString("dd/MM/yyyy");
                            /*
                            if (cloudContract.NextRenewServiceDate.HasValue && cloudContract.NextRenewServiceDate.Value < Today)
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_NOTRENEWED, true, (new object[] { additionalMsg1 })));
                            */
                        }
                    }
                    if (cloudContract.Contr_IsProcessing.GetValueOrDefault(false))//Contratto Picked 
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_CONTRACT_JUST_PICKED));

                    if ((cloudContract.idVersione == 1 && cloudContract.IsDraft.GetValueOrDefault(false)) //Bozza in Rev 1
                       || cloudContract.HasPendingDraft.GetValueOrDefault(false)) //Bozza da Convalidare o Eliminare
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTADMITTED_FORDRAFT));


                });


            }
            else
            { // il contratto non è stato trovato  
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_NOT_FOUND));
            }
            return validationResults;
        }

        private List<string> ValidateCloud(CommercialContractSAPPreparaExportRequest data, List<CommContractsSAPExportContractsData> contracts)
        {
            var result = new List<string>();
            List<CommercialContractSAPValidationResult> validationResult = new List<CommercialContractSAPValidationResult>();
            // se ho 1 solo risultato faccio la chiamata diretta altrimenti li carico tutti insieme
            List<CommContractsSAPContractsCloudComputingData> commContractsCloud = readModel.GetCommContractsSAPContractsCloudComputing(idCloudComputing: (contracts.Count > 1 ? null : contracts[0].IDCloudComputing));

            if (commContractsCloud != null && commContractsCloud.Count > 0)
            {
                // scorro solo quelli non ancora esportati perchè alla prima esportazione chiudo la preparazione come "eseguita"
                foreach (ReadModel.CommContractsSAPExportContractsData contract in contracts.Where(x => x.IDStatoPreparazione.GetValueOrDefault(azioneAperta.IDStatoRichiesta) != azioneChiusa.IDStatoRichiesta))
                {
                    string contractCode = contract.CodiceContratto;
                    string login = string.Empty;
                    int? idCloudComputing = contract.IDCloudComputing;
                    int IDContratto = contract.IDContratto;

                    validationResult = ValidateExportCloud(data, contract, commContractsCloud);
                    if (validationResult.Count > 0)                     /* il codice contratto potrebbe non esistere usare la login*/
                        result.Add(String.Format("Codice {0} - Login {1} - IDCloud: {2}", contractCode, login, idCloudComputing.Value.ToString()));
                }
            }

            return result;
        }

    }
}
