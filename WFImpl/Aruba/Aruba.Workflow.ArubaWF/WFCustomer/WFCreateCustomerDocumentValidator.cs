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
    public class WFCreateCustomerDocumentValidator : WorkflowOperationValidatorBase<DTO.CreateCustomerDocumentRequestInternal>
    {
        public override void Validate(DTO.CreateCustomerDocumentRequestInternal request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.CustomerDocument customerDocument = deliveryReadModelInterface.GetCustomerDocumentByLoginId(request.LoginId);
            if (customerDocument != null && (customerDocument.ValidationStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Waiting || customerDocument.IsValid))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_USER_HAS_VALID_DOCUMENT);
            }
        }
    }
}
