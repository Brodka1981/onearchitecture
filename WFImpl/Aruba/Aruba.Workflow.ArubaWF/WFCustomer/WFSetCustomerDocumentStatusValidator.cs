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
    public class WFSetCustomerDocumentStatusValidator : WorkflowOperationValidatorBase<DTO.UpdateCustomerDocumentStatus>
    {
        public override void Validate(DTO.UpdateCustomerDocumentStatus request)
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

            if (request.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Invalid && request.RejectionReason == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.RejectionReason)));
            }

            ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(request.CustomerDocumentId);
            if (customerDocument == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (customerDocument.ValidationStatus != ReadModel.Enums.CustomerDocumentValidationStatus.Waiting)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_UPDATE_VALIDATED_DOCUMENT);
            }



        }
    }
}
