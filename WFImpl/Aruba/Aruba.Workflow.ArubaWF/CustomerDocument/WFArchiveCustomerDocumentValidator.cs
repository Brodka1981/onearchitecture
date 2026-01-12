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
    public class WFArchiveCustomerDocumentValidator : WorkflowOperationValidatorBase<DTO.ArchiveCustomerDocumentRequest>
    {
        public override void Validate(DTO.ArchiveCustomerDocumentRequest request)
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

            if (request.LoginId < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.CustomerDocumentId)));
            }            

            ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(request.CustomerDocumentId);
            if (customerDocument == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }
                       

            if (customerDocument.LoginId != request.LoginId)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_INVALID_OWNER);
            }

            if (customerDocument.ValidationStatus != ReadModel.Enums.CustomerDocumentValidationStatus.Incomplete)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST); 
            }
        }
    }
}
