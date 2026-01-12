using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPArchiveCustomerDocument : OperationBase<ArchiveCustomerDocumentRequest, bool, NullWorkflowOperationValidator<ArchiveCustomerDocumentRequest>>
    {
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
            DELIVERY_ReadModelInterface deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);            
            DELIVERY_ModelInterface deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                UpdateCustomerDocumentRequest updateRequest = new UpdateCustomerDocumentRequest
                {
                    ExpiringDate = new DateTime(2000, 1, 1),
                    IssueDate = new SecureString("<deleted>"),
                    IssuingBody = new SecureString("<deleted>"),
                    Number = new SecureString("<deleted>"),
                    Name = new SecureString("<deleted>"),
                    Surname = new SecureString("<deleted>"),
                    UploadIPAddress = new SecureString("<deleted>"),
                };

                var statuses = new List<ReadModel.Enums.CustomerDocumentValidationStatus>() {
                                        ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete,
                                        ReadModel.Enums.CustomerDocumentValidationStatus.Invalid,
                                        ReadModel.Enums.CustomerDocumentValidationStatus.Valid
                                    };

                var customerDocuments = deliveryReadModelInterface.GetCustomerDocuments(Parameter.LoginId, statuses);

                if (customerDocuments.TotRec > 0)
                {

                    var logUserName = "system";

                    deliveryModelInterface.BeginTransaction();

                    var processedDocuments = customerDocuments.CustomerDocumentList.
                        Where(s => s.CustomerDocumentId != Parameter.CustomerDocumentId && (s.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Valid
                        || s.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Invalid));

                    foreach (var document in processedDocuments)
                    {
                        updateRequest.CustomerDocumentId = document.CustomerDocumentId;
                        updateRequest.Status = DTO.Enums.CustomerDocumentValidationStatus.Archived;

                        deliveryModelInterface.UpdateCustomerDocument(updateRequest);

                        deliveryModelInterface.CreateCustomerDocumentLogEvent(document.CustomerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedValidationStatus,
                        logUserName, $"Change validation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentValidationStatus), DTO.Enums.CustomerDocumentValidationStatus.Archived)}");
                    }

                    deliveryModelInterface.UpdateCustomerDocumentStatus(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentValidationStatus.Waiting, null);

                    var incompleteDocuments = customerDocuments.CustomerDocumentList.
                        Where(s => s.CustomerDocumentId != Parameter.CustomerDocumentId && s.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete);

                    foreach (var document in incompleteDocuments)
                    {
                        deliveryModelInterface.DeleteCustomerDocumentFiles(ConfigurationManager.AppSettings["CustomerDocumentPath"], document.CustomerDocumentId);

                        updateRequest.CustomerDocumentId = document.CustomerDocumentId;
                        updateRequest.Status = DTO.Enums.CustomerDocumentValidationStatus.Deleted;

                        deliveryModelInterface.UpdateCustomerDocument(updateRequest);

                        deliveryModelInterface.CreateCustomerDocumentLogEvent(document.CustomerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedValidationStatus,
                        logUserName, $"Change validation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentValidationStatus), DTO.Enums.CustomerDocumentValidationStatus.Deleted)}");
                    }
                    deliveryModelInterface.CommitTransaction();
                }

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
    }
}