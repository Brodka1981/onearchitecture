using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberDocumentStatusChangeToCustomer : OperationBase<DTO.FiberDocumentStatusChangeCustomerNotification, ReadModel.FiberDocumentStatusChangeCustomerNotificationResult, NullWorkflowOperationValidator<DTO.FiberDocumentStatusChangeCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberDocumentStatusChangeToCustomer(DTO.FiberDocumentStatusChangeCustomerNotification parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private NotificationHelper notificationHelper;
        private string customerLogin;

        private static readonly DTO.Enums.CustomerDocumentValidationStatus[] DocumentStatusesToProcess =
        {
            DTO.Enums.CustomerDocumentValidationStatus.Invalid,
            DTO.Enums.CustomerDocumentValidationStatus.Valid,
        };

        private static readonly DTO.Enums.CustomerDocumentMISEStatus[] MISEStatusesToProcess =
        {
            DTO.Enums.CustomerDocumentMISEStatus.DocumentsUploaded,
            DTO.Enums.CustomerDocumentMISEStatus.Rejected,
            DTO.Enums.CustomerDocumentMISEStatus.WaitingForLastDocuments,
            DTO.Enums.CustomerDocumentMISEStatus.ProcessCompleted
        };

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            var processingResults = new List<ReadModel.FiberDocumentStatusChangeCustomerNotificationResultDetail>();
            Result = new ReadModel.FiberDocumentStatusChangeCustomerNotificationResult { Details = processingResults };

            try
            {
                ReadModel.CustomerDocument processedDocument = deliveryReadModelInterface.GetCustomerDocumentById(Parameter.CustomerDocumentId);
                customerLogin = processedDocument.Username;

                if (IsValidationStatusAllowNotification && IsValidationStatusUpToDate(processedDocument.ValidationStatus) && IsNotValidatedAndProcessCompleted)
                {
                    List<ReadModel.FiberServiceBasicInfo> services = GetFiberServicesToNotification();

                    foreach (ReadModel.FiberServiceBasicInfo service in services)
                    {
                        ReadModel.FiberDocumentStatusChangeCustomerNotificationResultDetail processingResult = ProcessNotification(GetNotificationDataForValidationStatus, service);
                        processingResults.Add(processingResult);
                    }
                }

                if (IsMISEStatusAllowNotification)
                {
                    List<ReadModel.FiberServiceBasicInfo> services = GetMISEFiberServicesToNotification();
                    foreach (ReadModel.FiberServiceBasicInfo service in services)
                    {
                        ReadModel.FiberDocumentStatusChangeCustomerNotificationResultDetail processingResult = ProcessNotification(GetNotificationDataForMISEStatus, service);
                        processingResults.Add(processingResult);
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }

            if (processingResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_DOCUMENTSTATUSCHANGE_PROCESSINGINCOMPLETE);
            }
        }

        private bool IsValidationStatusAllowNotification => Parameter.ValidationStatus.HasValue && DocumentStatusesToProcess.Contains(Parameter.ValidationStatus.Value);
        private bool IsValidationStatusUpToDate(ReadModel.Enums.CustomerDocumentValidationStatus validationStatus) => Parameter.ValidationStatus.HasValue && (int)validationStatus == (int)Parameter.ValidationStatus.Value;
        private bool IsNotValidatedAndProcessCompleted => !(Parameter.ValidationStatus.HasValue && Parameter.MISEStatus.HasValue && Parameter.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Valid && Parameter.MISEStatus.Value == DTO.Enums.CustomerDocumentMISEStatus.ProcessCompleted);
        private bool IsMISEStatusAllowNotification => Parameter.MISEStatus.HasValue && MISEStatusesToProcess.Contains(Parameter.MISEStatus.Value);

        private ReadModel.FiberDocumentStatusChangeCustomerNotificationResultDetail ProcessNotification(Func<ReadModel.FiberService, FiberCustomerNotification> processNotificationFunc, ReadModel.FiberServiceBasicInfo service)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;
            var isProcessed = false;
            try
            {
                ReadModel.FiberService serviceDetails = deliveryReadModelInterface.GetFiberService(service.ServiceId);
                FiberCustomerNotification notification = processNotificationFunc(serviceDetails);

                notificationHelper.SendCustomerNotification(serviceDetails, serviceDetails.OrderID, notification);
                isProcessed = true;
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_DOCUMENTSTATUSCHANGE_PROCESSINGFAILURE;
                processingException = ex;
            }

            return new ReadModel.FiberDocumentStatusChangeCustomerNotificationResultDetail()
            {
                CustomerDocumentId = Parameter.CustomerDocumentId,
                ServiceId = service.ServiceId,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            };
        }

        public override void Reverse()
        {
        }

        private FiberCustomerNotification GetNotificationDataForValidationStatus(ReadModel.FiberService service)
        {
            ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, service.LoginID, true).Customers.FirstOrDefault();

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                new NTF.Parameter("PRODUCT_CODE", service.FiberServiceTypeCode),
                new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                new NTF.Parameter("NOME", customer.CustomerFirstName),
                new NTF.Parameter("COGNOME", customer.CustomerLastName),
                new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()),
                new NTF.Parameter("LOGIN", service.Login),
                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString())
            };

            switch (Parameter.ValidationStatus)
            {
                case DTO.Enums.CustomerDocumentValidationStatus.Valid:

                    NTF.NotificationTypes notificationType = !service.ActivationType.IsMigration() ? NTF.NotificationTypes.DocumentoValido : NTF.NotificationTypes.Documento_Valido_Migrazione;

                    return new FiberCustomerNotification
                    {
                        Type = notificationType,
                        Parameters = parameters,
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = false,
                        ContextCode = GetContextCode()
                    };

                case DTO.Enums.CustomerDocumentValidationStatus.Invalid:

                    DateTime orderCancelationDate = (service.ActivationOrderConfirmedOnUtc ?? service.CreatedOnUtc).ToLocalTime().AddMonths(3);

                    parameters.Add(new NTF.Parameter("DATA_ANNULLAMENTO_ORDINE", orderCancelationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
                    parameters.Add(new NTF.Parameter("NOTE_VALIDATORE", Parameter.RejectionReasonDescription));

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.DocumentoNonValido,
                        Parameters = parameters,
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = false,
                        ContextCode = GetContextCode()
                    };

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_DOCUMENTSTATUSCHANGE_DOCUMENTSTATUSNOTSUPPORTED.AddPar(Parameter.ValidationStatus.ToString()));
            }
        }

        private FiberCustomerNotification GetNotificationDataForMISEStatus(ReadModel.FiberService service)
        {
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(service.OrderID.Value);
            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(service.OrderID.Value.ToString());
            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            FiberCustomerNotification fiberCustomerNotification = new FiberCustomerNotification
            {
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = false,
                ContextCode = GetContextCode()
            };

            switch (Parameter.MISEStatus)
            {
                case DTO.Enums.CustomerDocumentMISEStatus.DocumentsUploaded:
                    fiberCustomerNotification.Type = NTF.NotificationTypes.Richiesta_Bonus_Internet;
                    fiberCustomerNotification.Parameters = new List<NTF.Parameter>
                    {
                     new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                     new NTF.Parameter("COGNOME", customer.CognomeRs),
                     new NTF.Parameter("LOGIN", service.Login),
                     new NTF.Parameter("NOME", customer.Nome)
                    };
                    break;

                case DTO.Enums.CustomerDocumentMISEStatus.Rejected:
                    fiberCustomerNotification.Type = NTF.NotificationTypes.Richiesta_Bonus_KO;
                    fiberCustomerNotification.Parameters = new List<NTF.Parameter>
                    {
                     new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                     new NTF.Parameter("COGNOME", customer.CognomeRs),
                     new NTF.Parameter("LOGIN", service.Login),
                     new NTF.Parameter("NOME", customer.Nome)
                    };
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_DOCUMENTSTATUSCHANGE_DOCUMENTSTATUSNOTSUPPORTED.AddPar(Parameter.MISEStatus.ToString()));
            }

            return fiberCustomerNotification;
        }

        private List<ReadModel.FiberServiceBasicInfo> GetFiberServicesToNotification()
        {
            var result = new List<ReadModel.FiberServiceBasicInfo>();

            var fibersWithProcessedDocument = deliveryReadModelInterface.GetFiberServices(login: customerLogin, serviceCustomerDocumentId: Parameter.CustomerDocumentId);
            result.AddRange(fibersWithProcessedDocument);

            return result;
        }

        private List<ReadModel.FiberServiceBasicInfo> GetMISEFiberServicesToNotification()
        {
            var result = new List<ReadModel.FiberServiceBasicInfo>();

            List<ReadModel.FiberServiceBasicInfo> fibersWaitingForDocument = deliveryReadModelInterface.GetFiberServices(login: customerLogin, serviceCustomerDocumentId: Parameter.CustomerDocumentId);
            result.AddRange(fibersWaitingForDocument);

            return result;
        }

        private string GetContextCode()
        {
            return $"DocumentID_{Parameter.CustomerDocumentId}";
        }
    }
}