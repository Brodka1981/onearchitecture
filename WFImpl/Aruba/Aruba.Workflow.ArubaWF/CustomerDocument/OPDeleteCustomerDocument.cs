using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPDeleteCustomerDocument : OperationBase<DTO.ProcessDeleteCustomerDocumentRequest, ReadModel.ProcessDeleteCustomerDocumentResult, NullWorkflowOperationValidator<DTO.ProcessDeleteCustomerDocumentRequest>>
    {
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private string logUserName = "system";
        private readonly JiraNotificationHelper jiraHelper;


        public OPDeleteCustomerDocument(DTO.ProcessDeleteCustomerDocumentRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            jiraHelper = new JiraNotificationHelper();
        }

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public override void Run()
        {
            Result = new ReadModel.ProcessDeleteCustomerDocumentResult();

            List<ReadModel.CustomerDocumentToCancelProcess> customerDocuments = deliveryReadModelInterface.GetInactiveCustomerDocuments(Parameter.DaysAfterDelete);
            foreach (var customerDocument in customerDocuments)
            {
                Result.Picked++;
                DocumentCancelationProcess(customerDocument);
            }

            List<ReadModel.CustomerDocumentToDeleteProcess> incompleteDocuments = deliveryReadModelInterface.GetIncompletCustomerDocuments(Parameter.DaysAfterDelete);
            foreach (var customerDocument in incompleteDocuments)
            {
                Result.Picked++;
                DocumentDeletionProcess(customerDocument);
            }

            if (Result.Details.Any(result => result.ProcessingError != null))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_DELETE_PROCESSEDWITHERRORS);
            }
        }

        private void DocumentCancelationProcess(ReadModel.CustomerDocumentToCancelProcess customerDocument)
        {
            ReadModel.ProcessDeleteCustomerDocumentResultDetail documentDeleteResultDetail = new ReadModel.ProcessDeleteCustomerDocumentResultDetail
            {
                CustomerDocumentId = customerDocument.CustomerDocumentId
            };

            ReadModel.FiberService service = null;
            try
            {
                if (customerDocument.ServiceType == ReadModel.Enums.ServiceType.Fiber)
                {
                    service = deliveryReadModelInterface.GetFiberService(customerDocument.ServiceId);
                    JiraIssueData issueData = GetIssueData(customerDocument, service);
                    jiraHelper.CreateIssue(issueData);
                    if (SetCustomerDocumentAsCancelled(customerDocument))
                        Result.Processed++;
                    else
                        Result.PreviousProcessed++;
                    documentDeleteResultDetail.IsProcessed = true;
                }
                else
                    Result.Skipped++;
            }
            catch (Exception ex)
            {
                documentDeleteResultDetail.IsProcessed = false;
                documentDeleteResultDetail.ProcessingError = ProcessingErrorUtility.GetDescription(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_DELETE_FAILED, ex);
                Result.Failed++;
            }
            Result.Details.Add(documentDeleteResultDetail);
        }

        private void DocumentDeletionProcess(ReadModel.CustomerDocumentToDeleteProcess customerDocument)
        {
            ReadModel.ProcessDeleteCustomerDocumentResultDetail documentDeleteResultDetail = new ReadModel.ProcessDeleteCustomerDocumentResultDetail
            {
                CustomerDocumentId = customerDocument.CustomerDocumentId
            };

            try
            {
                List<ReadModel.CustomerDocumentFileDetail> customerDocumentFiles = deliveryReadModelInterface.GetCustomerDocumentFilesDetail(customerDocument.CustomerDocumentId, ReadModel.Enums.CustomerDocumentFileStatus.Valid);

                if (!CanBeDelete(customerDocument))
                {
                    documentDeleteResultDetail.Skipped = true;
                    Result.Skipped++;
                    return;
                }
                DateTime processingDateTime = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();

                AnonymizeDocument(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentValidationStatus.Deleted, processingDateTime);
                customerDocumentFiles.ForEach(file =>
                    DeleteDocumentFile(file, processingDateTime)
                );

                deliveryModelInterface.CommitTransaction();
                documentDeleteResultDetail.IsProcessed = true;
                Result.Processed++;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                documentDeleteResultDetail.IsProcessed = false;
                documentDeleteResultDetail.ProcessingError = ProcessingErrorUtility.GetDescription(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_DELETE_FAILED, ex);
                Result.Failed++;
            }
            finally
            {
                Result.Details.Add(documentDeleteResultDetail);
            }
        }

        private bool SetCustomerDocumentAsCancelled(ReadModel.CustomerDocumentToCancelProcess customerDocument)
        {
            try
            {
                if (Result.Details.Exists(d => d.CustomerDocumentId == customerDocument.CustomerDocumentId))
                    return false;

                DateTime processingDateTime = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();

                AnonymizeDocument(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentValidationStatus.Cancelled, processingDateTime);
                ChangeConservationStatus(customerDocument, processingDateTime);

                deliveryModelInterface.CommitTransaction();
                return true;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw ex;
            }
        }      

        private JiraIssueData GetIssueData(ReadModel.CustomerDocumentToCancelProcess customerDocument, ReadModel.FiberService service)
        {
            var description = new StringBuilder()
                .AppendLine($"Si richiede la cancellazione da Docfly del documento relativo alla linea in Fibra dismessa {service?.OFResourceId}")
                .AppendLine($"L'identificativo del PDA è {customerDocument.PdaId}");

            return new JiraIssueData
            {
                Summary = "Rimozione documento da conservazione per Fibra",
                Description = description.ToString(),
                Label = "CANCELLAZIONE_DOCUMENTO_CONSERVATO",
                ExternalReferenceId = $"{service?.ServiceID}"
            };
        }

        private bool CanBeDelete(ReadModel.CustomerDocumentToDeleteProcess customerDocumentInactive)
        {            
            if (customerDocumentInactive.ServiceId == null)
                return true;

            return technoServReadModelInterface.GetFiberOrders(customerDocumentInactive.OrderId)
                         .Orders.Any(order => order.Canceled);        
        }

        private void DeleteDocumentFile(ReadModel.CustomerDocumentFileDetail customerDocumentFile, DateTime modifiedDateTimeOnUtc)
        {            
            var filePath = Path.Combine(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile.RepositoryFileName);
            if (File.Exists(filePath))
                File.Delete(filePath);

            deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFile.CustomerDocumentFileId, customerDocumentFile.CustomerDocumentId, DTO.Enums.CustomerDocumentFileStatus.Deleted, logUserName, modifiedDateTimeOnUtc);             
        }

        private void ChangeConservationStatus(ReadModel.CustomerDocumentToCancelProcess customerDocument, DateTime modifiedDateTimeOnUtc)
        {
            deliveryModelInterface.SetCustomerDocumentConservation(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.Cancelled, customerDocument.PdvId, customerDocument.PdaId, logUserName, modifiedDateTimeOnUtc);            
        }

        private void AnonymizeDocument(int customerDocumentId, DTO.Enums.CustomerDocumentValidationStatus validationStatus, DateTime modifiedDateTimeOnUtc)
        {
            DTO.UpdateCustomerDocumentRequestInternal customerDocumentRequest = new DTO.UpdateCustomerDocumentRequestInternal
            {
                CustomerDocumentId = customerDocumentId,
                DocumentType = DTO.Enums.CustomerDocumentType.IdentityCard,
                ExpiringDate = new DateTime(2000, 1, 1),
                IssueDate = new SecureString(new DateTime(2000, 1, 1).ToString()),
                IssuingBody = new SecureString("<deleted>"),
                LoginId = 0,
                Name = new SecureString("<deleted>"),
                Surname = new SecureString("<deleted>"),
                Number = new SecureString("<deleted>"),
                UploadIPAddress = new SecureString("<deleted>"),
                ValidationStatus = validationStatus                
            };
            deliveryModelInterface.UpdateCustomerDocument(customerDocumentRequest, logUserName, modifiedDateTimeOnUtc);            
        }

        

        public override void Reverse()
        {
        }
    }
}