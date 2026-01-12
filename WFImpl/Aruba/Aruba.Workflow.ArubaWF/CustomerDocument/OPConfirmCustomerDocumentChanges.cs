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

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPConfirmCustomerDocumentChanges : OperationBase<ConfirmCustomerDocumentChangesRequest, bool, NullWorkflowOperationValidator<ConfirmCustomerDocumentChangesRequest>>
    {
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private string logUserName = "system";

        public OPConfirmCustomerDocumentChanges(ConfirmCustomerDocumentChangesRequest parameter) : base(parameter)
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

            var customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(Parameter.CustomerDocumentId);
            var files = deliveryReadModelInterface.GetCustomerDocumentFilesDetail(Parameter.CustomerDocumentId, ReadModel.Enums.CustomerDocumentFileStatus.Invalid, ReadModel.Enums.CustomerDocumentFileStatus.Inserted, ReadModel.Enums.CustomerDocumentFileStatus.Valid);
            bool isMise = files.Any(f => f.FileType == ReadModel.Enums.CustomerDocumentFileType.MISE) && !files.Any(f => f.FileType == ReadModel.Enums.CustomerDocumentFileType.MISEAttachmentB);

            if (customerDocument.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Valid
                && !files.Any(x => x.Status == ReadModel.Enums.CustomerDocumentFileStatus.Inserted))
            {
                return;
            }

            try
            {
                DateTime processingDateTime = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateCustomerDocumentStatus(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentValidationStatus.Waiting, logUserName, processingDateTime);
                deliveryModelInterface.SetCustomerDocumentConservation(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.NotReady, null, null, logUserName, processingDateTime);

                //change MISE status only for create and update MISE (not for attachment B)
                if (isMise)
                {
                    deliveryModelInterface.UpdateCustomerDocumentMISEStatus(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentMISEStatus.WaitingForInspection, logUserName, processingDateTime);
                }

                foreach (var customerDocumentFile in files.Where(s => s.Status == ReadModel.Enums.CustomerDocumentFileStatus.Invalid))
                {
                    var filePath = Path.Combine(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile.RepositoryFileName);
                    if (File.Exists(filePath))
                        File.Delete(filePath);

                    deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFile.CustomerDocumentFileId, customerDocumentFile.CustomerDocumentId, DTO.Enums.CustomerDocumentFileStatus.Deleted, logUserName, processingDateTime);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONFIRM_DOCUMENT_CHANGES_FAILED)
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