using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPSyncPleskComunicazioniLicenze : OperationBase<DTO.WFSyncPleskComunicazioniLicenze_Request, ReadModel.WFSyncPleskComunicazioniLicenze_Response, NullWorkflowOperationValidator<DTO.WFSyncPleskComunicazioniLicenze_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSyncPleskComunicazioniLicenze(DTO.WFSyncPleskComunicazioniLicenze_Request parameter) : base(parameter)
        {
        }

        private TECHNO_PLESK_ReadModelInterface readModelInterface;
        private TECHNO_PLESK_ModelInterface modelInterface;
        public override void Run()
        {
            int? maxCommunicationsToProcess = Parameter.MaxCommunicationsToProcess;
            DateTime? minDateToProcess = Parameter.MinDateToProcess;
            DateTime? maxDateToProcess = null;
            int processingLatencyDays = Parameter.ProcessingLatencyDays > 0 ? Parameter.ProcessingLatencyDays : 30;
            DateTime maxLatencyDateToProcess = DateTime.Today.Date.AddDays(-processingLatencyDays);
            Result = new ReadModel.WFSyncPleskComunicazioniLicenze_Response();

            readModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            modelInterface = new TECHNO_PLESK_ModelInterface(UserContext);

            MessageCode processingResult;
            try
            {
                ReadModel.PleskLicensesComunicazioniLicenzeInfoResult dataToProcess = GetCommunicationsToProcess(maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);
                int countDataToProcess = dataToProcess.ComunicazioniLicenze.Count;

                if (dataToProcess.ComunicazioniLicenze.Count <= maxCommunicationsToProcess.GetValueOrDefault(countDataToProcess))
                    maxCommunicationsToProcess = dataToProcess.ComunicazioniLicenze.Count;

                processingResult = ProcessData(dataToProcess, maxCommunicationsToProcess.GetValueOrDefault(countDataToProcess), maxLatencyDateToProcess);
            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }
        private MessageCode ProcessData(ReadModel.PleskLicensesComunicazioniLicenzeInfoResult undeliveredData, int maxCommunicationsToProcess, DateTime maxLatencyDateToProcess)
        {


            ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed dataProcessingResult = new ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed();
            foreach (ReadModel.PleskLicensesComunicazioniLicenzeInfo data in undeliveredData.ComunicazioniLicenze)
            {
                dataProcessingResult = initResult(data);
                bool isDeliveryProcessed = false;
                bool statoInvio = false;
                string erroreInvio = null;
                string subject = null;
                string content = null;
                try
                {

                    DeliveryData deliveryDataResult = GetDeliveryDataId(data);
                    long deliveryDataId = (deliveryDataResult != null ? deliveryDataResult.DeliveryDataID : 0);
                    CommunicationDataDetail communicationDataDetail = GetNotificationData(deliveryDataId, data.DataInvioOnUtc, maxLatencyDateToProcess);


                    if (communicationDataDetail != null)
                    {
                        //Delivered or Failed excedeed MaxRetries
                        if ((communicationDataDetail.statusId == 3) ||
                            (communicationDataDetail.statusId == 4 && communicationDataDetail.retries >= communicationDataDetail.maxRetries) ||
                            (communicationDataDetail.statusId == 5 || communicationDataDetail.statusId == 6))
                        {
                            if (communicationDataDetail.statusId == 5 && deliveryDataResult != null)
                            {
                                communicationDataDetail.subject = string.IsNullOrWhiteSpace(communicationDataDetail.subject) ? deliveryDataResult.TemplatedTitle : communicationDataDetail.subject;
                            }
                            subject = communicationDataDetail.subject;
                            content = communicationDataDetail.content;
                            statoInvio = (communicationDataDetail.statusId == 4 || communicationDataDetail.statusId == 5 || communicationDataDetail.statusId == 6) ? false : true;
                            erroreInvio = (communicationDataDetail.statusId == 4 || communicationDataDetail.statusId == 5 || communicationDataDetail.statusId == 6) ? communicationDataDetail.deliveryError : null;
                            isDeliveryProcessed = true;
                            dataProcessingResult = setResult(data, subject, content, statoInvio, erroreInvio, false, string.Empty);

                        }
                    }
                    if (isDeliveryProcessed)
                    {
                        DataUpdateResult dataUpdateResult = TryUpdateCommunicationData(dataProcessingResult);
                        dataProcessingResult = setResult(data, subject, content, statoInvio, erroreInvio, dataUpdateResult.Success, dataUpdateResult.ErrorMessage);
                    }

                }
                catch (Exception ex)
                {
                    dataProcessingResult = setResult(data, subject, content, statoInvio, erroreInvio, false, ex.Message);
                }

                Result.CommunicationsProcessed.Add(dataProcessingResult);
            }

            if (Result.CommunicationsProcessed.Count == maxCommunicationsToProcess && Result.CommunicationsProcessed.All(communication => !communication.Success))
            {
                return MessageCodesLicensePlesk.ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_BLOCKING;
            }

            if (Result.CommunicationsProcessed.Any(communication => !communication.Success))
            {
                return MessageCodesLicensePlesk.ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_INCOMPLETE;
            }

            return null;
        }
        private ReadModel.PleskLicensesComunicazioniLicenzeInfoResult GetCommunicationsToProcess(int? maxCommunicationsToProcess, DateTime? minDateToProcess, DateTime? maxDateToProcess)
        {
            var dataToProcess = new ReadModel.PleskLicensesComunicazioniLicenzeInfoResult();

            dataToProcess = readModelInterface.GetComunicazioniLicenzeUndelivered(maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);

            return dataToProcess;
        }
        private DeliveryData GetDeliveryDataId(ReadModel.PleskLicensesComunicazioniLicenzeInfo data)
        {

            DeliveryData deliveryDataResult = null;

            //int deliveryDataId = 0;

            int pageNum = 1;
            int pageSize = 1;
            string recipient = data.EmailCliente;
            int? serviceID = data.IDServizio;
            string orderID = data.IDOrdine.ToString();
            string serviceTypeCode = data.ServiceTypeCode;
            string notificationTypeCode = data.NotificationTypeCode;
            string uniqueContextCode = data.UniqueContextCode;
            string sortBy = "NOTIFICATIONEVENTID";
            string sortMode = "ASC";



            try
            {
                var deliveryData = NTF.NotificationsCaller.GetDeliveryData(pageNum, pageSize,
                                                                            recipient: recipient,
                                                                            serviceTypeCode: serviceTypeCode,
                                                                            notificationTypeCode: notificationTypeCode,
                                                                            orderId: orderID,
                                                                            serviceId: serviceID,
                                                                            uniqueContextCode: uniqueContextCode,
                                                                            sortBy: sortBy, sortMode: sortMode);

                if (deliveryData == null)
                {
                    throw new InvalidOperationException("Error while getting delivery data: GetDeliveryData returned empty result");
                }
                else
                {
                    if (deliveryData.TotalItems > 0)
                    {
                        deliveryDataResult = deliveryData.Items[0];
                    }
                    else
                    {
                        deliveryDataResult = new DeliveryData();
                        deliveryDataResult.DeliveryDataID = 0;

                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while getting delivery data: {0}", ExceptionHelper.GetMessage(ex)));
            }

            return deliveryDataResult;

        }
        private CommunicationDataDetail GetNotificationData(long deliveryDataId, DateTime communicationDataOnUtc, DateTime maxLatencyDateToProcess)
        {
            CommunicationDataDetail notificationData = null;
            string errorMessageMaxLatencyDateNotFoundData = "Error while getting delivery data details: GetDeliveryDataDetails returned empty result and communication data send  is over the max latency date";
            string errorMessageMaxLatencyDate = "Error while getting delivery data details: communication data send  is over the max latency date";
            try
            {
                DeliveryDataDetails deliveryData = null;


                if (deliveryDataId > 0)
                {
                    deliveryData = NTF.NotificationsCaller.GetDeliveryDataDetails(deliveryDataId);
                }
                if (deliveryData == null)
                {
                    if (communicationDataOnUtc.Date < maxLatencyDateToProcess)
                    {
                        /*  Comunicazione non trovata  e  superato il limite massimo di latenza  */

                        notificationData = new CommunicationDataDetail
                        {
                            deliveryDataID = deliveryDataId,
                            statusId = 5,
                            retries = 10,
                            maxRetries = 10,
                            subject = String.Empty,
                            content = String.Empty,
                            deliveryError = errorMessageMaxLatencyDateNotFoundData
                        };

                    }
                    else
                    {
                        throw new InvalidOperationException("Error while getting delivery data details: GetDeliveryDataDetails returned empty result");
                    }
                }
                else
                {
                    if (communicationDataOnUtc.Date < maxLatencyDateToProcess)
                    {
                        /*  Comunicazione trovata  ma  superato il limite massimo di latenza  */
                        if (deliveryData.StatusID < 3 || deliveryData.StatusID > 5)
                        {
                            deliveryData.StatusID = 6;
                            deliveryData.Retries = deliveryData.MaxRetries;
                            deliveryData.Error = string.IsNullOrWhiteSpace(deliveryData.Error) ? errorMessageMaxLatencyDate : deliveryData.Error;

                        }


                    }
                    notificationData = new CommunicationDataDetail
                    {
                        deliveryDataID = deliveryDataId,
                        statusId = deliveryData.StatusID,
                        retries = deliveryData.Retries,
                        maxRetries = deliveryData.MaxRetries,
                        subject = deliveryData.TemplatedTitle,
                        content = deliveryData.TemplatedContent,
                        deliveryError = deliveryData.Error
                    };

                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while getting delivery data details: {0}", ExceptionHelper.GetMessage(ex)));
            }
            return notificationData;
        }

        private DataUpdateResult TryUpdateCommunicationData(ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed communicationData)
        {
            DataUpdateResult result = UpdateCommunicationData(communicationData);


            if (!result.Success)
            {
                result.ErrorMessage = string.Format("Error while processing communication data: ({0}) {1}", result.ErrorCode, result.ErrorDescription);
                throw new InvalidOperationException(result.ErrorMessage);
            }

            return result;
        }
        private DataUpdateResult UpdateCommunicationData(ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed communicationData)
        {
            DataUpdateResult result = new DataUpdateResult();

            try
            {
                modelInterface.UpdateComunicazioniLicenze(iDComunicazione: communicationData.IDComunicazione, oggetto: communicationData.Oggetto, contenuto: communicationData.Contenuto, dataInvioOnUtc: communicationData.DataInvioOnUtc, statoInvio: communicationData.StatoInvio, erroreInvio: communicationData.ErroreInvio);
                result = new DataUpdateResult
                {
                    Success = true,
                    ErrorCode = 0,
                    ErrorDescription = null,
                    ErrorMessage = null
                };

            }
            catch (Exception ex)
            {
                result = new DataUpdateResult
                {
                    Success = false,
                    ErrorCode = ex.HResult,
                    ErrorDescription = ex.Message,
                    ErrorMessage = string.Format("Error while updating communication data: {0}", ExceptionHelper.GetMessage(ex))
                };
                throw new InvalidOperationException(result.ErrorMessage);

            }
            return result;
        }

        public override void Reverse()
        {
        }
        private ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed initResult(ReadModel.PleskLicensesComunicazioniLicenzeInfo data)
        {
            var result = new ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed()
            {
                IDComunicazione = data.IDComunicazione,
                IDServizio = data.IDServizio,
                TabServizio = data.TabServizio,
                IDLicenza = data.IDLicenza,
                IDOrdine = data.IDOrdine,
                EmailCliente = data.EmailCliente,
                LanguageISOCode = data.LanguageISOCode,
                ServiceTypeCode = data.ServiceTypeCode,
                NotificationTypeCode = data.NotificationTypeCode,
                Oggetto = data.Oggetto,
                Contenuto = data.Contenuto,
                DataInvioOnUtc = data.DataInvioOnUtc,
                UniqueContextCode = data.UniqueContextCode,
                StatoInvio = data.StatoInvio,
                ErroreInvio = data.ErroreInvio,
                Success = false,
                Error = null
            };
            return result;
        }
        private ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed setResult(ReadModel.PleskLicensesComunicazioniLicenzeInfo data, string oggetto, string contenuto, bool? statoInvio, string erroreInvio, bool isOperationOk, string errorDescription)
        {
            var result = new ReadModel.WFSyncPleskComunicazioniLicenze_CommunicationProcessed()
            {
                IDComunicazione = data.IDComunicazione,
                IDServizio = data.IDServizio,
                TabServizio = data.TabServizio,
                IDLicenza = data.IDLicenza,
                IDOrdine = data.IDOrdine,
                EmailCliente = data.EmailCliente,
                LanguageISOCode = data.LanguageISOCode,
                ServiceTypeCode = data.ServiceTypeCode,
                NotificationTypeCode = data.ServiceTypeCode,
                Oggetto = oggetto,
                Contenuto = contenuto,
                DataInvioOnUtc = data.DataInvioOnUtc,
                UniqueContextCode = data.UniqueContextCode,
                StatoInvio = statoInvio.GetValueOrDefault(false),
                ErroreInvio = erroreInvio,
                Success = isOperationOk,
                Error = isOperationOk ? null : errorDescription
            };

            return result;
        }
        class CommunicationDataDetail
        {
            public long deliveryDataID { get; set; }
            public int statusId { get; set; }
            public int retries { get; set; }
            public int maxRetries { get; set; }
            public string subject { get; set; }
            public string content { get; set; }
            public string deliveryError { get; set; }
        }

        class DataUpdateResult
        {
            public bool Success { get; set; }
            public int ErrorCode { get; set; }
            public string ErrorDescription { get; set; }
            public string ErrorMessage { get; set; }
        }

    }
}
