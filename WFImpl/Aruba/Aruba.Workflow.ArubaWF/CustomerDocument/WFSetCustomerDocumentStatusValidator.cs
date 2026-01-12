using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFSetCustomerDocumentStatusValidator : WorkflowOperationValidatorBase<DTO.SetCustomerDocumentStatus>
    {
        public override void Validate(DTO.SetCustomerDocumentStatus request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (request.CustomerDocumentId < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.CustomerDocumentId)));
            }

            if (request.OperatorName == null || request.OperatorName.Length > 150)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.OperatorName)));
            }

            if (request.ValidationStatus != DTO.Enums.CustomerDocumentValidationStatus.Valid && request.ValidationStatus != DTO.Enums.CustomerDocumentValidationStatus.Invalid)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            } 
            
            if (request.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Valid && request.MISEStatus != null && (request.MISEStatus.Value != DTO.Enums.CustomerDocumentMISEStatus.Approved && request.MISEStatus.Value != DTO.Enums.CustomerDocumentMISEStatus.ProcessCompleted))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (request.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Invalid && request.MISEStatus != null && request.MISEStatus.Value != DTO.Enums.CustomerDocumentMISEStatus.Rejected)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(request.CustomerDocumentId);
            if (customerDocument == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (customerDocument.ValidationStatus != ReadModel.Enums.CustomerDocumentValidationStatus.Waiting
                && customerDocument.ValidationStatus != ReadModel.Enums.CustomerDocumentValidationStatus.Invalid
                && (customerDocument.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Valid && customerDocument.ConservationStatus != ReadModel.Enums.CustomerDocumentConservationStatus.Preserved)
                )
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_UPDATE_VALIDATED_DOCUMENT);
            }

            if (request.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Valid)
            {              
                if (customerDocument.Files.Any(f => f.Status == ReadModel.Enums.CustomerDocumentFileStatus.Inserted || f.Status == ReadModel.Enums.CustomerDocumentFileStatus.Invalid))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_SET_VALID_FOR_INSERTED_FILES);
                }
            }

            var lastModified = deliveryReadModelInterface.GetCustomerDocumentLogs(request.CustomerDocumentId, ReadModel.Enums.CustomerDocumentLogEventTypes.ChangedValidationStatus)
                .OrderByDescending(s => s.EventDate)
                .FirstOrDefault();

            if (lastModified != null && lastModified.CustomerDocumentLogId != request.ModifiedEventLogId)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_VALIDATED_BY_OTHER_OPERATOR.AddPar(lastModified.Username, lastModified.EventDate.ToString("dd.MM.yyyy HH:mm")));
            }

        }
    }
}
