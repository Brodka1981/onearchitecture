using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using CC = Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.WebApi.Operator.Controllers.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPCommContractsSAPFixContractDate : OperationBase<DTO.WFCommContractsSAPFixContractDate_Request, ReadModel.WFCommContractsSAPFixContractDate_Response, NullWorkflowOperationValidator<DTO.WFCommContractsSAPFixContractDate_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCommContractsSAPFixContractDate(DTO.WFCommContractsSAPFixContractDate_Request parameter) : base(parameter)
        {
        }


        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
        public override void Run()
        {

            int? maxDataToProcess = Parameter.MaxDataToProcess;
            DTO.WFCommContractsSAPFixContractDate_Request paramData = Parameter;
            Result = new ReadModel.WFCommContractsSAPFixContractDate_Response();
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            MessageCode processingResult;
            bool fetchByKey = false;
            DateTime? newContractExpirationDate = null;
            try

            {
                List<ReadModel.CommContractSAPFixContractData> dataToProcess = GetDataToProcess(paramData, maxDataToProcess, ref fetchByKey, ref newContractExpirationDate);
                if (dataToProcess.Count > 0)
                {
                    processingResult = ProcessData(dataToProcess, maxDataToProcess, ref fetchByKey, ref newContractExpirationDate);
                }
                else
                {
                    processingResult = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_DATANOTFOUND;
                }
            }
            catch (Exception ex)
            {
                processingResult = CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_FAILED, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }

        }

        private MessageCode ProcessData(List<ReadModel.CommContractSAPFixContractData> dataToProcess, int? maxDataToProcess, ref bool argFetchByKey, ref DateTime? argNewContractExpirationDate)
        {
            // gestire il caso in cui il contratto non deve fare modifiche 
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? dataToProcess.Count : (maxDataToProcess.Value > dataToProcess.Count ? dataToProcess.Count : maxDataToProcess.Value);
            ReadModel.WFCommContractsSAPFixContractDate_Response_DataProcessed dataProcessingResult = new ReadModel.WFCommContractsSAPFixContractDate_Response_DataProcessed();
            ReadModel.WFCommContractsSAPFixContractDate_DataProcessed operationResult = new ReadModel.WFCommContractsSAPFixContractDate_DataProcessed();
            bool canFixData = false;
            bool canFixPrice = false;
            bool canFixDiscount = false;
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            DateTime? newContractActivationDate = null;
            int? contractDurationMonth = null;
            // controllo che ci sia almeno 1 valore da elaborare altrimenti errore 
            foreach (ReadModel.CommContractSAPFixContractData data in dataToProcess)
            {
                dataProcessingResult = initOperationResult(data);
                canFixData = false;
                canFixPrice = false;
                canFixDiscount = false;

                try
                {
                    // recupera i dati per l'elaborazione dal contratto 
                    ReadModel.CommercialContractsSAPOrigin contract = SAPHelpers.GetCommercialContractsSAPOrigin(data.ContractId.Value);
                    contractDurationMonth = contract.ContractDurationMonth;
                    data.ContractVersionId = contract.ContractVersionId;
                    // verifico la data di scadenza confrontandola con quella del parametro se esiste
                    if (argFetchByKey)
                    {
                        // controllo che il contratto abbia la durata altrimenti non posso fare calcoli 
                        if (contractDurationMonth.HasValue)
                        {
                            if (argNewContractExpirationDate.HasValue)
                            {
                                canFixData = true;
                            }
                            else if (contract.ContractExpirationDate.HasValue)
                            {
                                canFixData = true;
                                argNewContractExpirationDate = contract.ContractExpirationDate.Value;
                            }
                            if (canFixData)
                            {
                                newContractActivationDate = argNewContractExpirationDate.Value.Date.AddMonths((-1 * contractDurationMonth.Value));
                            }
                            else
                            {

                                //We cannot fix data, but we must fix IsDiscount
                                //The SP can handle the null values in the data fields
                                canFixDiscount = true;
                            }

                        }

                        canFixPrice = true;

                    }
                    else // sono nell'elaborazione massiva devo controllare che sia un contratto SAP con le date impostate e che siano diverse da quelle calcolate precentemente 
                    {
                        // controllo che il contratto abbia sia la scadenza che la durata altrimenti non posso fare calcoli 
                        if (contract.IsContractSAP && contract.ContractExpirationDate.HasValue && contractDurationMonth.HasValue)
                        {
                            newContractActivationDate = contract.ForcedActivationDate.GetValueOrDefault(contract.ContractEffectiveDate.Value);
                            DateTime? newContractEffectiveDate = contract.ContractExpirationDate.Value.Date.AddMonths((-1 * contractDurationMonth.Value));
                            DateTime? newContractExpirationDate = newContractActivationDate.HasValue ? newContractActivationDate.Value.Date.AddMonths(contractDurationMonth.Value) :
                                newContractEffectiveDate.Value.Date.AddMonths(contractDurationMonth.Value);

                            if (newContractEffectiveDate != newContractActivationDate
                              || newContractExpirationDate != contract.ContractExpirationDate)
                            {
                                canFixData = true;
                                argNewContractExpirationDate = contract.ContractExpirationDate.Value;
                                newContractActivationDate = newContractEffectiveDate;
                            }
                            else
                            {
                                canFixDiscount = true;
                            }
                        }
                    }



                    // aggiorno le date del contratto 
                    if (canFixData || canFixDiscount)
                    {
                        // setto i dati mancanti calcolati nei punti precedenti
                        data.ContractVersionId = contract.ContractVersionId;
                        data.ContractDurationMonth = contractDurationMonth;
                        if (canFixData)
                        {
                            data.ContractActivationDate = newContractActivationDate;
                            data.ContractExpirationDate = argNewContractExpirationDate;
                        }

                        wfResult = SetContractDate(data);

                        operationResult.Success = wfResult.Success;
                        operationResult.ErrorDescription = !wfResult.Success ? wfResult.Error.Message : string.Empty;
                        operationResult.ContractId = data.ContractId;
                        operationResult.ContractCode = data.ContractCode;
                        operationResult.ContractVersionId = data.ContractVersionId;
                        operationResult.ContractActivationDate = data.ContractActivationDate;
                        operationResult.ContractExpirationDate = data.ContractExpirationDate;
                        operationResult.ErrorCode = !wfResult.Success ? -1 : 0;
                    }
                    else
                    {   //non devo fare nessuna operazione
                        //
                        operationResult.Success = true;
                        operationResult.ErrorDescription = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_NOTEXECUTED.Message;
                        operationResult.ContractId = data.ContractId;
                        operationResult.ContractCode = data.ContractCode;
                        operationResult.ContractVersionId = data.ContractVersionId;
                        operationResult.ContractActivationDate = contract.ForcedActivationDate.GetValueOrDefault(contract.ContractEffectiveDate.Value);
                        operationResult.ContractExpirationDate = contract.ContractExpirationDate;
                        operationResult.ErrorCode = 0;
                    }

                    if (canFixPrice)
                    {
                        bool isItemPriceChanged = false;
                        int? lastEvadedContractVersion = readModelInterface.GetCommercialContractLastContractVersionEvaded(contract.ContractCode);
                        if (lastEvadedContractVersion != null)
                        {

                            //we evade past contract version to realign the contract
                            var allContractEvasion = readModelInterface.GetCommercialContractEvasionVersions(contract.ContractId);
                            foreach (var pastContract in allContractEvasion)
                            {
                                DTO.CommercialContractEvasion pastContractEvasion = new DTO.CommercialContractEvasion();
                                pastContractEvasion.ContractId = contract.ContractId;
                                pastContractEvasion.EvasionDate = DateTime.Now;
                                pastContractEvasion.VersionId = pastContract.VersionId;
                                pastContractEvasion.ServiceItemsToEvade = new List<DTO.ServiceItemToEvade>();
                                var pastevasionData = readModelInterface.GetCommercialContractEvasionData(contract.ContractCode, (int)pastContract.VersionId);
                                foreach (var evasionService in pastevasionData)
                                {
                                    foreach (var evasionServiceItem in evasionService.Items)
                                    {
                                        if (evasionServiceItem.IsChanged && !evasionServiceItem.IsAdded && evasionServiceItem.CanEvadeItem)
                                        {
                                            pastContractEvasion.ServiceItemsToEvade.Add(new DTO.ServiceItemToEvade()
                                            { ServiceId = evasionService.ServiceId, ServiceItemId = evasionServiceItem.ServiceItemId });
                                        }
                                    }

                                }

                                if (pastContractEvasion.ServiceItemsToEvade.Count > 0)
                                {
                                    var validator = new CommercialContractEvasionValidator(UserContext);
                                    var validationResult = validator.ValidateEvasion(pastContractEvasion);

                                    if (validationResult.IsSuccess)
                                    {
                                        var workflowResponse = ExecuteWorkflow<DTO.CommercialContractEvasion>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractEvasion", pastContractEvasion, false);

                                        if (!workflowResponse.Success)
                                        {
                                            dataProcessingResult.Success = false;
                                            dataProcessingResult.Error = workflowResponse.Error.Message;
                                        }
                                    }
                                    else
                                    {
                                        dataProcessingResult.Success = false;
                                        dataProcessingResult.Error = validationResult.ValidationResult.ToStringEx();

                                    }
                                }


                            }

                            ReadModel.CommercialContract prevVersionContract = readModelInterface.GetCommercialContract(contract.ContractId, lastEvadedContractVersion);


                            DTO.CommercialContractEvasion contractEvasion = new DTO.CommercialContractEvasion();
                            contractEvasion.ContractId = contract.ContractId;
                            contractEvasion.EvasionDate = DateTime.Now;
                            contractEvasion.VersionId = contract.ContractVersionId.Value;
                            contractEvasion.ServiceItemsToEvade = new List<DTO.ServiceItemToEvade>();

                            var evasionData = readModelInterface.GetCommercialContractEvasionData(contract.ContractCode, (int)contract.ContractVersionId);

                            foreach (ReadModel.CommercialContractService service in contract.ContractServices)
                            {
                                foreach (ReadModel.CommercialContractServiceItem serviceItem in service.Items)
                                {
                                    ReadModel.CommercialContractServiceItem lastVersionItem = null;
                                    prevVersionContract.ContractServices.ForEach(x =>
                                    {

                                        //Confrontare current contract service item PrevCommContractsServicesItemId con quello di previouseVersion

                                        lastVersionItem = x.Items.FirstOrDefault(y => y.IdPosizioneSAP == serviceItem.IdPosizioneSAP);
                                    });

                                    if (lastVersionItem != null)
                                    {
                                        isItemPriceChanged = (lastVersionItem.PriceMonthly != serviceItem.PriceMonthly || lastVersionItem.PriceOneTime != serviceItem.PriceOneTime || lastVersionItem.OriginalPrice != serviceItem.OriginalPrice) && serviceItem.Quantity == lastVersionItem.Quantity;
                                        if (isItemPriceChanged)
                                        {
                                            var evasionItem = new ReadModel.CommercialContractServiceItemEvasionData();
                                            evasionData.ForEach(x =>
                                            {
                                                evasionItem = x.Items.Where(y => (y.ServiceItemId == serviceItem.ServiceItemId)).FirstOrDefault();
                                            });
                                            if (evasionItem != null && evasionItem.CanEvadeItem && !evasionItem.IsAdded && evasionItem.IsChanged)
                                            {
                                                contractEvasion.ServiceItemsToEvade.Add(new DTO.ServiceItemToEvade()
                                                { ServiceId = service.ServiceId, ServiceItemId = serviceItem.ServiceItemId });
                                            }
                                        }
                                    }


                                }
                            }

                            if (contractEvasion.ServiceItemsToEvade.Count > 0)
                            {
                                var validator = new CommercialContractEvasionValidator(UserContext);
                                var validationResult = validator.ValidateEvasion(contractEvasion);

                                if (validationResult.IsSuccess)
                                {
                                    var workflowResponse = ExecuteWorkflow<DTO.CommercialContractEvasion>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractEvasion", contractEvasion, false);

                                    if (!workflowResponse.Success)
                                    {
                                        dataProcessingResult.Success = false;
                                        dataProcessingResult.Error = workflowResponse.Error.Message;
                                    }
                                }
                                else
                                {
                                    dataProcessingResult.Success = false;
                                    dataProcessingResult.Error = validationResult.ValidationResult.ToStringEx();

                                }
                            }
                        }
                    }

                    //imposta result di ritorno
                    dataProcessingResult = setOperationResult(data, operationResult);
                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                }

                Result.DataProcessed.Add(dataProcessingResult);

            }
            if (Result.DataProcessed.Count == limitDatToCheck && Result.DataProcessed.All(richieste => !richieste.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_BLOCKING;
            }

            if (Result.DataProcessed.Any(richieste => !richieste.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_INCOMPLETE;
            }

            return null;
        }
        private MessageBrokerResponse SetContractDate(ReadModel.CommContractSAPFixContractData data)
        {
            DTO.TransationResult tr = new DTO.TransationResult();
            try
            {
                tr = technoCommModelInterface.CommContractSAPFixContractDate(idContratto: data.ContractId.Value, idVersione: data.ContractVersionId,
                    contractDurationMonth: data.ContractDurationMonth, contractExpirationDate: data.ContractExpirationDate, forcedActivationDate: data.ContractActivationDate, forceNewVersion: false, modifiedBy: UserContext.UserName, modifiedOn: DateTime.UtcNow);
                if (tr.ReturnValue >= 0)
                {
                    return new MessageBrokerResponse { Success = true, ResultValue = string.Empty };
                }
                else
                {
                    // se c'è un errore interrompo
                    return new MessageBrokerResponse
                    {
                        Success = false,
                        ResultValue = string.Empty,
                        Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_FAILED, new SAPHelpers.CustomException(tr.DescErrore, tr.ReturnValue))
                    };
                }
            }
            catch (Exception ex)
            {
                return new MessageBrokerResponse
                {
                    Success = false,
                    ResultValue = string.Empty,
                    Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIXCONTRACTDATE_FAILED, ex)
                };

            }
        }

        private List<ReadModel.CommContractSAPFixContractData> GetDataToProcess(DTO.WFCommContractsSAPFixContractDate_Request paramData, int? maxDataToProcess, ref bool argFetchByKey, ref DateTime? argNewContractExpirationDate)
        {
            /*
                FetchByKey  Elabora solo il contratto richiesto da ContractID o ContractCode e prevale sulla ricerca 
                FetchBySAPRequest  elaborazione massiva dei contratti dalle richieste SAP o di tutti i contratti attivi 
            */
            argFetchByKey = false;
            List<ReadModel.CommContractSAPFixContractData> dataToProcess = new List<ReadModel.CommContractSAPFixContractData>();

            if (paramData.FetchByKey)  /*  FetchByKey=true  Elabora solo il contratto richiesto da ContractID o ContractCode e prevale sulla ricerca */
            {
                ReadModel.CommercialContractBasicInfo contract = new ReadModel.CommercialContractBasicInfo();
                argFetchByKey = true;
                argNewContractExpirationDate = paramData.NewContractExpirationDate ?? null;
                if (paramData.ContractId.HasValue)
                {
                    contract = readModelInterface.GetCommercialContractBasicInfo(paramData.ContractId.Value);
                }
                else if (!String.IsNullOrWhiteSpace(paramData.ContractCode))
                {
                    contract = readModelInterface.GetCommercialContractBasicInfo(paramData.ContractCode);
                }
                // ho trovato il contratto 
                if (contract != null && contract.ContractId > 0)
                {
                    dataToProcess.Add(new ReadModel.CommContractSAPFixContractData()
                    {
                        ContractId = contract.ContractId,
                        ContractVersionId = null,
                        ContractCode = contract.ContractCode,
                        ContractActivationDate = null,
                        ContractExpirationDate = null,
                        ContractDurationMonth = null
                    });
                }
            }
            else /*  FetchByKey=false  Elaborazione massiva dei contratti */
            {
                if (paramData.FetchBySAPRequest) /* FetchBySAPRequest=true  Elaborazione massiva dei contratti dalle richieste SAP chiuse  di tipo Modifica o Evasione */
                {

                    int[] _listaOperazioni = new int[] { (int)ReadModel.Enums.CommercialContractFromSAPModalita.Modifica, (int)ReadModel.Enums.CommercialContractFromSAPModalita.Evasione };

                    List<ReadModel.CommContractSAPRichiesteData> richieste = new List<ReadModel.CommContractSAPRichiesteData>();
                    List<ReadModel.CommercialContractSAPStatiRichieste> statiRichiesta = readModelInterface.GetCommercialContractSAPStatiRichieste(isClosed: true);

                    string richiesteChiuse = string.Join(",", statiRichiesta.Select(stato => stato.IDStatoRichiesta.ToString()));
                    richieste = readModelInterface.GetCommercialContractSAPRichieste(idStatiRichiesta: richiesteChiuse, limit: maxDataToProcess);
                    if (richieste.Count > 0)
                    {
                        dataToProcess = richieste.Where(richiesta => _listaOperazioni.Contains(richiesta.CodiceOperazione)).GroupBy(grp => new { grp.IDContratto, grp.CodiceContratto }).Select(richiesta => new ReadModel.CommContractSAPFixContractData
                        {
                            ContractId = richiesta.Key.IDContratto,
                            ContractVersionId = null,
                            ContractCode = richiesta.Key.CodiceContratto,
                            ContractActivationDate = null,
                            ContractExpirationDate = null,
                            ContractDurationMonth = null
                        }).ToList();
                    }
                }
                else /* FetchBySAPRequest=false  Elaborazione massiva dei contratti attivi */
                {
                    ReadModel.CommercialContractInfoResult contrattiAttivi = readModelInterface.GetCommercialContracts(contractStatusId: 1, isDraft: false, isExpired: false);
                    if (contrattiAttivi != null && contrattiAttivi.TotalRecord > 0)
                    {
                        dataToProcess = contrattiAttivi.CommercialContracts.Select(contratto => new ReadModel.CommContractSAPFixContractData
                        {
                            ContractId = contratto.CommContractsID,
                            ContractVersionId = null,
                            ContractCode = contratto.ContractCode,
                            ContractActivationDate = null,
                            ContractExpirationDate = null,
                            ContractDurationMonth = null
                        }).ToList();
                    }
                }
            }
            if (maxDataToProcess.GetValueOrDefault(0) > 0)
            {
                return dataToProcess.Take(maxDataToProcess.Value).ToList();
            }
            else
            {
                return dataToProcess;
            }
        }

        private ReadModel.WFCommContractsSAPFixContractDate_Response_DataProcessed setOperationResult(ReadModel.CommContractSAPFixContractData data, ReadModel.WFCommContractsSAPFixContractDate_DataProcessed operationResult)
        {
            var dataResult = new ReadModel.WFCommContractsSAPFixContractDate_Response_DataProcessed
            {
                ContractId = data.ContractId,
                ContractVersionId = data.ContractVersionId,
                ContractCode = data.ContractCode,
                ContractActivationDate = operationResult.ContractActivationDate,
                ContractExpirationDate = operationResult.ContractExpirationDate,
                Success = operationResult.Success,
                Error = operationResult.ErrorDescription
            };
            return dataResult;
        }
        private ReadModel.WFCommContractsSAPFixContractDate_Response_DataProcessed initOperationResult(ReadModel.CommContractSAPFixContractData data)
        {
            var dataResult = new ReadModel.WFCommContractsSAPFixContractDate_Response_DataProcessed
            {
                ContractId = data.ContractId,
                ContractCode = data.ContractCode,
                ContractVersionId = data.ContractVersionId,
                ContractActivationDate = data.ContractActivationDate,
                ContractExpirationDate = data.ContractExpirationDate,
                Success = false,
                Error = string.Empty
            };
            return dataResult;
        }

        public override void Reverse()
        {
        }


    }
}

