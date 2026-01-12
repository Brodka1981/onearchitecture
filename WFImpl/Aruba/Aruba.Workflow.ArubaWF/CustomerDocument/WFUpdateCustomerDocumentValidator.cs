using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class WFUpdateCustomerDocumentValidator : WorkflowOperationValidatorBase<DTO.UpdateCustomerDocumentRequestInternal>
    {
        public override void Validate(DTO.UpdateCustomerDocumentRequestInternal request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (request.ServiceId < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.ServiceId)));
            }

            if (request.CustomerDocumentId < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.CustomerDocumentId)));
            }

            ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(request.CustomerDocumentId);

            if (fiberService.LoginID != customerDocument.LoginId)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_INVALID_OWNER);
            }
        }
    }
}
