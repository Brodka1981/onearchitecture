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
    public class WFSetCustomerDocumentMISEStatusValidator : WorkflowOperationValidatorBase<DTO.SetCustomerDocumentMISEStatus>
    {
        public override void Validate(DTO.SetCustomerDocumentMISEStatus request)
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

            ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(request.CustomerDocumentId);
            if (customerDocument == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }                                             
            
            if (!customerDocument.Files.Exists(f => f.FileType == ReadModel.Enums.CustomerDocumentFileType.MISE))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_SET_MISE_STATUS_FOR_NOT_MISE_DOC);                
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
