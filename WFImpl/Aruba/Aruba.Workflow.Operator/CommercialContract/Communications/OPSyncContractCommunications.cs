using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPSyncContractCommunications : OperationBase<DTO.WFSyncContractCommunications_Request, ReadModel.WFSyncContractCommunications_Response, NullWorkflowOperationValidator<DTO.WFSyncContractCommunications_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSyncContractCommunications(DTO.WFSyncContractCommunications_Request parameter) : base(parameter)
        {
        }

        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;


        public override void Run()
        {
            int maxCommunicationsToProcess = Parameter.MaxCommunicationsToProcess;
            DateTime minDateToProcess = Parameter.MinDateToProcess;
            DateTime? maxDateToProcess = null;
            int processingLatencyDays = Parameter.ProcessingLatencyDays > 0 ? Parameter.ProcessingLatencyDays : 30;
            DateTime maxLatencyDateToProcess = DateTime.Today.Date.AddDays(-processingLatencyDays);
            Result = new ReadModel.WFSyncContractCommunications_Response();

            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

            MessageCode processingResult;
            try
            {
                List<ReadModel.CommercialContractCommunicationUndeliveredData> communicationsToProcess = GetCommunicationsToProcess(maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);
                processingResult = ProcessCommunications(communicationsToProcess, maxCommunicationsToProcess, maxLatencyDateToProcess);
            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_SYNCCONTRACTCOMMUNICATIONSL_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }

        private MessageCode ProcessCommunications(List<ReadModel.CommercialContractCommunicationUndeliveredData> undeliveredData, int maxCommunicationsToProcess, DateTime maxLatencyDateToProcess)
        {

            foreach (ReadModel.CommercialContractCommunicationUndeliveredData data in undeliveredData)
            {
                var communicationProcessingResult = new ReadModel.WFSyncContractCommunications_Response_CommunicationProcessed
                {
                    CommunicationId = data.CommunicationId,
                    CommContractsId = data.CommContractsId,
                    CustomerId = data.CustomerId,
                    LoginId = data.LoginId,
                    LanguageISOCode = data.LanguageISOCode,
                    ServiceTypeCode = data.ServiceTypeCode,
                    NotificationTypeCode = data.ServiceTypeCode,
                    Recipient = data.Recipient,
                    Subject = data.Subject,
                    Content = data.Content,
                    CommunicationDataOnUtc = data.CommunicationDataOnUtc,
                    UniqueContextCode = data.UniqueContextCode,
                    DeliveryFailed = data.DeliveryFailed,
                    DeliveryError = data.DeliveryError,
                    CommContractsVersionID = data.CommContractsVersionID,
                    MultiOrdersID = data.MultiOrdersID,
                    Success = true
                };

                try
                {
                    bool isDeliveryProcessed = false;

                    DeliveryData deliveryDataResult = GetDeliveryDataId(data);
                    long deliveryDataId = (deliveryDataResult != null ? deliveryDataResult.DeliveryDataID : 0);
                    CommunicationDataDetail communicationDataDetail = GetNotificationData(deliveryDataId, data.CommunicationDataOnUtc, maxLatencyDateToProcess);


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

                            communicationProcessingResult.Subject = communicationDataDetail.subject;
                            communicationProcessingResult.Content = communicationDataDetail.content;
                            communicationProcessingResult.DeliveryFailed = (communicationDataDetail.statusId == 4 || communicationDataDetail.statusId == 5 || communicationDataDetail.statusId == 6) ? true : false;
                            communicationProcessingResult.DeliveryError = (communicationDataDetail.statusId == 4 || communicationDataDetail.statusId == 5 || communicationDataDetail.statusId == 6) ? communicationDataDetail.deliveryError : null;
                            isDeliveryProcessed = true;
                        }
                    }
                    if (isDeliveryProcessed)
                    {
                        bool isSuccess = TryUpdateCommunicationData(communicationProcessingResult);
                    }

                }
                catch (Exception ex)
                {
                    communicationProcessingResult.Success = false;
                    communicationProcessingResult.Error = ex.Message;
                }

                Result.CommunicationsProcessed.Add(communicationProcessingResult);
            }

            if (Result.CommunicationsProcessed.Count == maxCommunicationsToProcess && Result.CommunicationsProcessed.All(communication => !communication.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_SYNCCONTRACTCOMMUNICATIONS_BLOCKING;
            }

            if (Result.CommunicationsProcessed.Any(communication => !communication.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_SYNCCONTRACTCOMMUNICATIONS_INCOMPLETE;
            }

            return null;
        }
        private List<ReadModel.CommercialContractCommunicationUndeliveredData> GetCommunicationsToProcess(int maxCommunicationsToProcess, DateTime minDateToProcess, DateTime? maxDateToProcess)
        {
            var communicationsToProcess = new List<ReadModel.CommercialContractCommunicationUndeliveredData>();

            communicationsToProcess = technoCommReadModelInterface.GetCommercialContractCommunicationUndeliveredData(maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);

            return communicationsToProcess.Take(maxCommunicationsToProcess).ToList();
        }
        private DeliveryData GetDeliveryDataId(ReadModel.CommercialContractCommunicationUndeliveredData data)
        {

            DeliveryData deliveryDataResult = null;

            //int deliveryDataId = 0;

            int pageNum = 1;
            int pageSize = 1;
            string recipient = data.Recipient;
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

        private bool TryUpdateCommunicationData(ReadModel.WFSyncContractCommunications_Response_CommunicationProcessed communicationData)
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

        public override void Reverse()
        {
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
        }

    }
}