using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class ValidateInvoiceFileValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceValidateInvoiceFileRequest>
    {
        public ValidateInvoiceFileValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceValidateInvoiceFileRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.TemplateTypeId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATETYPEIDNOTVALID);
            }

            var templateType = deliveryReadModelInterface.PassiveInvoiceGetType(request.TemplateTypeId);
            if (templateType == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATETYPENOTEXIST);
            }

            if (string.IsNullOrEmpty(request.FileNamePdf))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILENAMEPDFNOTVALID);
            }

            var invoiceFileNamePdf = (object)null; // TODO FileNamePdf Unique
            if (invoiceFileNamePdf != null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILENAMEPDFALREADYEXIST);
            }

            if (request.FileContent == null || request.FileContent.Length == 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILECONTENTNOTVALID);
            }
        }
    }
}