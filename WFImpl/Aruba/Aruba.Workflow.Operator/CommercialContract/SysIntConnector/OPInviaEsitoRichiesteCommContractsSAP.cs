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
    public class OPInviaEsitoRichiesteCommContractsSAP : OperationBase<DTO.WFInviaEsitoRichiesteCommContractsSAP_Request, ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response, NullWorkflowOperationValidator<DTO.WFInviaEsitoRichiesteCommContractsSAP_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPInviaEsitoRichiesteCommContractsSAP(DTO.WFInviaEsitoRichiesteCommContractsSAP_Request parameter) : base(parameter)
        {
        }
        
        private TECHNO_COMM_ReadModelInterface readModelInterface;        
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
        private DTO.CommercialContractFromSAPDefaultValues SAPDefaultValues = new DTO.CommercialContractFromSAPDefaultValues();
        private static ReadModel.CommercialContractSAPStatiRichieste richiestaAperta = new ReadModel.CommercialContractSAPStatiRichieste();
        private static ReadModel.CommercialContractSAPStatiRichieste richiestaChiusa = new ReadModel.CommercialContractSAPStatiRichieste();
        private static ReadModel.CommercialContractSAPStatiRichieste richiestaFallita = new ReadModel.CommercialContractSAPStatiRichieste();

        static OPInviaEsitoRichiesteCommContractsSAP()
        {
            richiestaAperta = SAPHelpers.GetStatoRichiestaAperta();
            richiestaChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            richiestaFallita = SAPHelpers.GetStatoRichiestaFallita();
        }
        public override void Run()
        {
            int? maxDataToProcess = Parameter.MaxDataToProcess;
            Result = new ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response();
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            SAPDefaultValues = Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractController.GetCommercialContractSAPDefaultValues(UserContext);
            MessageCode processingResult;
            try
            {
                List<ReadModel.CommContractSAPRichiesteData> dataToProcess = GetDataToProcess(maxDataToProcess);
                processingResult = ProcessData(dataToProcess, maxDataToProcess);
            }
            catch (Exception ex)
            {
                processingResult = CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_INVIAESITORICHIESTE_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
            
        }

        private MessageCode ProcessData(List<ReadModel.CommContractSAPRichiesteData> undeliveredData, int? maxDataToProcess)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? undeliveredData.Count : (maxDataToProcess.Value > undeliveredData.Count ? undeliveredData.Count : maxDataToProcess.Value);
            ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed dataProcessingResult = new ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed();
            ReadModel.WFInviaEsitoRichiesteCommContractsSAP_DataProcessed operationResult = new ReadModel.WFInviaEsitoRichiesteCommContractsSAP_DataProcessed();
            foreach (ReadModel.CommContractSAPRichiesteData data in undeliveredData)
            {
                dataProcessingResult = initOperationResult(data);

                try
                {
                    // recupera i dati per la callback

                    // setta il modello DTO.CommercialContractFromSAP_Response
                    DTO.CommercialContractFromSAP_Response callbackData = SAPDataMappingHelper.GetParsedData<ReadModel.CommContractSAPRichiesteData, DTO.CommercialContractFromSAP_Response>(JsonSerializer.ObjectToString<ReadModel.CommContractSAPRichiesteData>(data));

                    // chiama la callback
                    var callbackResult = sendCallabackToSysInt(callbackData);
                    var erroreInvioEsito = callbackResult.Success ? null : callbackResult.ResultMessage;

                    if (callbackResult.Body != null && callbackResult.Body.status == 400)
                        erroreInvioEsito = string.Format("[Message]: {0}, [Errors]: {1}", callbackResult.ResultMessage, JsonSerializer.ObjectToString(callbackResult.Body.errors));


                    var parametriEsito = JsonSerializer.ObjectToString<DTO.CommercialContractFromSAP_Response>(callbackData);
                    // registra esito su tabella log
                    var resultLog = technoCommModelInterface.InsertCommContractsSAPInvioEsitoLog(data.IDRichiesta, erroreInvioEsito, parametriEsito);
                    operationResult.Success = callbackResult.Success;
                    operationResult.ErrorDescription = erroreInvioEsito;
                    operationResult.IDContratto = data.IDContratto;
                    operationResult.StatoRichiesta = data.StatoRichiesta;
                    operationResult.IDSequenza = data.IDSequenza;
                    operationResult.NomeSequenza = data.NomeSequenza;
                    //imposta result di ritorno
                    dataProcessingResult = setOperationResult(data, operationResult);


                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                    // registra esito su tabella log
                }
                Result.DataProcessed.Add(dataProcessingResult);
            }
            if (Result.DataProcessed.Count == limitDatToCheck && Result.DataProcessed.All(richieste => !richieste.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_INVIAESITORICHIESTE_BLOCKING;
            }

            if (Result.DataProcessed.Any(richieste => !richieste.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_INVIAESITORICHIESTE_INCOMPLETE;
            }

            return null;
        }

        private WebApi.Entities.ApiResponse<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response> sendCallabackToSysInt(DTO.CommercialContractFromSAP_Response data)
        {
           
            var CCcontroller = new Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractController();

            
            var apiResponse = CCcontroller.SendCallbackToSAP(data);
            return apiResponse;
        }

        private List<ReadModel.CommContractSAPRichiesteData> GetDataToProcess(int? maxDataToProcess)
        {
           
            var dataToProcess = new List<ReadModel.CommContractSAPRichiesteData>();
            dataToProcess = readModelInterface.GetCommContractsSAPRichiesteEsitoNonInviato(maxDataToProcess);
         

            if (maxDataToProcess.GetValueOrDefault(0) > 0)
            {
                return dataToProcess.Take(maxDataToProcess.Value).ToList();
            }
            else
            {
                return dataToProcess;
            }
        }

        private ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed setOperationResult(ReadModel.CommContractSAPRichiesteData data, ReadModel.WFInviaEsitoRichiesteCommContractsSAP_DataProcessed operationResult)
        {
            var dataResult = new ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed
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
        private ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed initOperationResult(ReadModel.CommContractSAPRichiesteData data)
        {
            var dataResult = new ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed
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
      
       

     /*   private bool TryUpdateCommunicationData(ReadModel.WFSyncContractCommunications_Response_CommunicationProcessed communicationData)
        {
            DataUpdateResult result = UpdateCommunicationData(communicationData);


            if (!result.Success)
            {
                throw new InvalidOperationException(string.Format("Error while processing communication data: ({0}) {1}", result.ErrorCode, result.ErrorDescription));
            }

            return result.Success;
        }
        private DataUpdateResult UpdateCommunicationData(ReadModel.WFSyncContractCommunications_Response_CommunicationProcessed communicationData)
        {
            DataUpdateResult result = new DataUpdateResult();

            try
            {
                technoCommModelInterface.UpdateCommContractsCommunication(communicationData.CommunicationId, communicationData.Subject, communicationData.Content, communicationData.CommunicationDataOnUtc, communicationData.DeliveryFailed, communicationData.DeliveryError, communicationData.CommContractsVersionID, communicationData.MultiOrdersID, communicationData.RecipientType);
                result = new DataUpdateResult
                {
                    Success = true,
                    ErrorCode = 0,
                    ErrorDescription = null
                };

            }
            catch (Exception ex)
            {
                result = new DataUpdateResult
                {
                    Success = false,
                    ErrorCode = ex.HResult,
                    ErrorDescription = ex.Message
                };
                throw new InvalidOperationException(string.Format("Error while updating communication data: {0}", ExceptionHelper.GetMessage(ex)));

            }
            return result;
        }
     */
        public override void Reverse()
        {
        }

       
    }
}
