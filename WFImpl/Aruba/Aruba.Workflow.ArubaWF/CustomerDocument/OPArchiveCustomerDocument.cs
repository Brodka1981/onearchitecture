using Aruba.Business.DTO;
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

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPArchiveCustomerDocument : OperationBase<ArchiveCustomerDocumentRequest, bool, NullWorkflowOperationValidator<ArchiveCustomerDocumentRequest>>
    {
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private Dictionary<int, List<ReadModel.CustomerDocumentFileDetail>> customerDocumentsToArchive = new Dictionary<int, List<ReadModel.CustomerDocumentFileDetail>>();
        private Dictionary<int, List<ReadModel.CustomerDocumentFileDetail>> customerDocumentsToDelete = new Dictionary<int, List<ReadModel.CustomerDocumentFileDetail>>();
        private string logUserName = "system";

        public OPArchiveCustomerDocument(ArchiveCustomerDocumentRequest parameter) : base(parameter)
        {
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
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                PrepareCustomerDocumentsToModification();

                deliveryModelInterface.BeginTransaction();

                foreach (var document in customerDocumentsToArchive)
                {
                    ProcessOldDocument(document.Key, document.Value, DTO.Enums.CustomerDocumentValidationStatus.Archived);                       
                }

                deliveryModelInterface.UpdateCustomerDocumentStatus(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentValidationStatus.Waiting);
                deliveryModelInterface.SetCustomerDocumentConservation(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.NotReady, null, null);
                deliveryModelInterface.CreateCustomerDocumentLogEvent(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedConservationStatus, logUserName, 
                    $"Changed conservation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentConservationStatus), DTO.Enums.CustomerDocumentConservationStatus.NotReady)}");
                foreach (var document in customerDocumentsToDelete)
                {
                    ProcessOldDocument(document.Key, document.Value, DTO.Enums.CustomerDocumentValidationStatus.Deleted);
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

        private void PrepareCustomerDocumentsToModification()
        {
            var statuses = new List<ReadModel.Enums.CustomerDocumentValidationStatus>() {
                                        ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete,
                                        ReadModel.Enums.CustomerDocumentValidationStatus.Invalid,
                                        ReadModel.Enums.CustomerDocumentValidationStatus.Valid
                                    };

            var customerDocuments = deliveryReadModelInterface.GetCustomerDocuments(Parameter.LoginId, statuses, null, null);

            if (customerDocuments.TotRec > 0)
            {
                var processedDocuments = customerDocuments.CustomerDocumentList.
                       Where(s => s.CustomerDocumentId != Parameter.CustomerDocumentId && !s.IsValid && s.ValidationStatus != ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete);

                foreach (var document in processedDocuments)
                {
                    customerDocumentsToArchive.Add(
                        document.CustomerDocumentId,
                        deliveryReadModelInterface.GetCustomerDocumentFilesDetail(document.CustomerDocumentId, ReadModel.Enums.CustomerDocumentFileStatus.Inserted, ReadModel.Enums.CustomerDocumentFileStatus.Valid, ReadModel.Enums.CustomerDocumentFileStatus.ToBeDeleted)
                    );                    
                }

                var incompleteDocuments = customerDocuments.CustomerDocumentList.
                        Where(s => s.CustomerDocumentId != Parameter.CustomerDocumentId && s.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete);

                foreach (var document in incompleteDocuments)
                {
                    customerDocumentsToDelete.Add(
                        document.CustomerDocumentId,
                        deliveryReadModelInterface.GetCustomerDocumentFilesDetail(document.CustomerDocumentId, ReadModel.Enums.CustomerDocumentFileStatus.Inserted, ReadModel.Enums.CustomerDocumentFileStatus.Valid, ReadModel.Enums.CustomerDocumentFileStatus.ToBeDeleted)
                    );
                }
                
            }

        }

        private void ProcessOldDocument(int customerDocumentId, List<ReadModel.CustomerDocumentFileDetail> files, DTO.Enums.CustomerDocumentValidationStatus status)
        {                       
            foreach (var customerDocumentFile in files)
            {
                var filePath = Path.Combine(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile.RepositoryFileName);
                if (File.Exists(filePath))
                    File.Delete(filePath);

                deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFile.CustomerDocumentFileId, DTO.Enums.CustomerDocumentFileStatus.Deleted);
                deliveryModelInterface.CreateCustomerDocumentLogEvent(customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedFileStatus,
                    logUserName, $"Changed file (Id:{customerDocumentFile.CustomerDocumentFileId})  status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentFileStatus), DTO.Enums.CustomerDocumentFileStatus.Deleted)}");
            }

            if (status == DTO.Enums.CustomerDocumentValidationStatus.Deleted)
            {
                DTO.UpdateCustomerDocumentRequest customerDocumentRequest = new DTO.UpdateCustomerDocumentRequest
                {
                    CustomerDocumentId = customerDocumentId,
                    ExpiringDate = new DateTime(2000, 1, 1),
                    IssueDate = new SecureString(new DateTime(2000, 1, 1).ToString()),
                    IssuingBody = new SecureString("<deleted>"),
                    LoginId = 0,
                    Name = new SecureString("<deleted>"),
                    Surname = new SecureString("<deleted>"),
                    Number = new SecureString("<deleted>"),
                    UploadIPAddress = new SecureString("<deleted>"),
                    Status = DTO.Enums.CustomerDocumentValidationStatus.Deleted
                };
                deliveryModelInterface.UpdateCustomerDocument(customerDocumentRequest);
            }
            else
            {
                deliveryModelInterface.UpdateCustomerDocumentStatus(customerDocumentId, status);
            }

            deliveryModelInterface.CreateCustomerDocumentLogEvent(customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedValidationStatus,
            logUserName, $"Change validation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentValidationStatus), status)}");
                
        }       

    }
}