using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPProcessDocumentRemoval : OperationBase<ProcessDocumentRemovalRequest, ReadModel.ProcessDocumentRemovalResult, NullWorkflowOperationValidator<ProcessDocumentRemovalRequest>>
    {
        DELIVERY_ReadModelInterface deliveryReadModelInterface;
        DELIVERY_ModelInterface deliveryModelInterface;
        string logUserName = "system";

        public OPProcessDocumentRemoval(ProcessDocumentRemovalRequest parameter) : base(parameter)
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
            Result = new ReadModel.ProcessDocumentRemovalResult();

            var customerDocumentFiles = deliveryReadModelInterface.GetCustomerDocumentFilesDetail(null, ReadModel.Enums.CustomerDocumentFileStatus.ToBeDeleted, ReadModel.Enums.CustomerDocumentFileStatus.Invalid)
                .Where(f => f.ModifiedOnUtc != null && f.ModifiedOnUtc < DateTime.UtcNow.AddDays(-Parameter.DaysAfterDelete));

            foreach (var customerDocumentFile in customerDocumentFiles)
            {
                Result.Picked++;
                ProcessDocumentFile(customerDocumentFile);                    
            }

            if (Result.Details.Any(result => result.ProcessingError != null))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_DELETE_FILES_PROCESSEDWITHERRORS);
            }           
        }

        private void ProcessDocumentFile(ReadModel.CustomerDocumentFileDetail customerDocumentFile)
        {            
            ReadModel.DocumentFileRemovalDetail documentFileResultDetail = new ReadModel.DocumentFileRemovalDetail
            {
                CustomerDocumentId = customerDocumentFile.CustomerDocumentId,
                CustomerDocumentFileId = customerDocumentFile.CustomerDocumentFileId
            };
            try
            {
                DateTime processingDateTime = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();

                var filePath = Path.Combine(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile.RepositoryFileName);
                if (File.Exists(filePath))
                    File.Delete(filePath);

                deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFile.CustomerDocumentFileId, customerDocumentFile.CustomerDocumentId, DTO.Enums.CustomerDocumentFileStatus.Deleted, logUserName, processingDateTime);
                
                deliveryModelInterface.CommitTransaction();
                documentFileResultDetail.IsProcessed = true;
                Result.Processed++;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                documentFileResultDetail.IsProcessed = false;
                documentFileResultDetail.ProcessingError = ProcessingErrorUtility.GetDescription(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_ARCHIVE_FAILED, ex);
                Result.Failed++;
            }
            Result.Details.Add(documentFileResultDetail);
        }

        public override void Reverse()
        {
        }
    }
}