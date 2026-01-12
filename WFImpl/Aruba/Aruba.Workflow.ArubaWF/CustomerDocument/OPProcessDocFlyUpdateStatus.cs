using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPProcessDocFlyUpdateStatus : OperationBase<DTO.DocFlyStatusUpdateRequest, ReadModel.DocFlyNoticeProcessingResult, NullWorkflowOperationValidator<DTO.DocFlyStatusUpdateRequest>>
    {
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private readonly string DocFlyType_PdaValidator = "pdvvalidator";
        private readonly string DocFlyType_PdaCons= "pdacons";
        private readonly string logUserName = "system";
        private readonly string Response_DocumentNotProcessing = "Document not processing";
        private readonly string Response_DocumentPreserved = "Document preserved";
        private readonly string Response_DocumentValidationError = "Document validation error";


        public OPProcessDocFlyUpdateStatus(DTO.DocFlyStatusUpdateRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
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
            Result = new ReadModel.DocFlyNoticeProcessingResult { ResponseMessage = Response_DocumentNotProcessing };
            DocFlyResult payload = ParsePayload(Parameter);
            if (payload != null)
            {
                Result.PdaId = payload.PdaId;
                ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentByPdaId(payload.PdaId);
                if (customerDocument != null)
                    Result.CustomerDocumentId = customerDocument.CustomerDocumentId;

                if (IsDocumentInConservationProcess(customerDocument))
                {                    
                    if (payload.IsDocumentProcessed)
                    {
                        ProcessPreserveDocument(customerDocument);
                        Result.ResponseMessage = Response_DocumentPreserved;
                    }

                    if (payload.IsValidationError)
                    {
                        ProcessFailedDocument(customerDocument, payload);
                        Result.ResponseMessage = Response_DocumentValidationError;
                    }
                }
                else
                {
                    Result.ResponseMessage = Response_DocumentNotProcessing;
                }
            }            
        }

        private bool IsDocumentInConservationProcess(ReadModel.CustomerDocument customerDocument)
        {
            return customerDocument != null;
        }

        private DocFlyResult ParsePayload(DTO.DocFlyStatusUpdateRequest docFlyStatusUpdateRequest)
        {
            DocFlyResult result = null;
            try
            {
                if (docFlyStatusUpdateRequest.Type.ToLower() == DocFlyType_PdaValidator)
                {
                    result = new DocFlyResult();
                    result.PdaId = (string)docFlyStatusUpdateRequest.Payload["document"];
                    var list = docFlyStatusUpdateRequest.Payload["errors"].ToList();
                    if (list.Count > 0)
                    {
                        result.ErrorMessage = string.Join(",", list.Select(s => (string)s).ToList());
                        result.IsValidationError = true;
                    }
                    result.IsDocumentProcessed = false;
                }
                else if (docFlyStatusUpdateRequest.Type.ToLower() == DocFlyType_PdaCons)
                {
                    result = new DocFlyResult();
                    result.PdaId = (string)docFlyStatusUpdateRequest.Payload["pdaName"];
                    result.IsDocumentProcessed = true;
                }
            }
            catch
            {
            }
            return result;
        }

        private void ProcessPreserveDocument(ReadModel.CustomerDocument customerDocument)
        {
            try
            {
                List<ReadModel.CustomerDocumentFileDetail> files = deliveryReadModelInterface.GetCustomerDocumentFilesDetail(customerDocument.CustomerDocumentId);
                DateTime processingDateTimeOnUtc = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();
                deliveryModelInterface.SetCustomerDocumentConservation(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.Preserved, customerDocument.PdvId, customerDocument.PdaId, logUserName, processingDateTimeOnUtc);                

                foreach (var customerDocumentFile in files)
                {
                    var filePath = Path.Combine(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile.RepositoryFileName);
                    if (File.Exists(filePath))
                        File.Delete(filePath);

                    deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFile.CustomerDocumentFileId, customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentFileStatus.Deleted, logUserName, processingDateTimeOnUtc);                    
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_ARCHIVE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        private void ProcessFailedDocument(ReadModel.CustomerDocument customerDocument, DocFlyResult docFlyResult)
        {
            try
            {
                DateTime processingDateTimeOnUtc = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();
                deliveryModelInterface.SetCustomerDocumentConservation(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.PreserveFailed, customerDocument.PdvId, customerDocument.PdaId, logUserName, processingDateTimeOnUtc);
                
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_ARCHIVE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        private void PreserveDocument(ReadModel.CustomerDocument customerDocument)
        {
            try
            {
                List<ReadModel.CustomerDocumentFileDetail> files = deliveryReadModelInterface.GetCustomerDocumentFilesDetail(customerDocument.CustomerDocumentId);
                DateTime processingDateTimeOnUtc = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();
                deliveryModelInterface.SetCustomerDocumentConservation(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.Preserved, customerDocument.PdvId, customerDocument.PdaId, logUserName, processingDateTimeOnUtc);                

                foreach (var customerDocumentFile in files)
                {
                    var filePath = Path.Combine(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile.RepositoryFileName);
                    if (File.Exists(filePath))
                        File.Delete(filePath);

                    deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFile.CustomerDocumentFileId, customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentFileStatus.Deleted, logUserName, processingDateTimeOnUtc);                    
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_ARCHIVE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }

        private class DocFlyResult
        {
            public string PdaId { get; set; }
            public bool IsDocumentProcessed { get; set; }
            public bool IsValidationError { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}