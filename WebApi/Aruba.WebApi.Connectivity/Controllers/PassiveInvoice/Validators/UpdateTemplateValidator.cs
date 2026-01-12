using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class UpdateTemplateValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceUpdateTemplateRequest>
    {
        public UpdateTemplateValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceUpdateTemplateRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.Id <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTSPECIFIED);
            }

            var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(request.Id);
            if (template == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
            }

            //if (request.TemplateTypeId <= 0)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATETYPEIDNOTVALID);
            //}

            //var templateType = deliveryReadModelInterface.PassiveInvoiceGetType(request.TemplateTypeId);
            //if (templateType == null)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATETYPENOTEXIST);
            //}

            //if (!Enum.IsDefined(typeof(PassiveInvoiceProvider), request.ProviderId))
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID);
            //}

            if (string.IsNullOrEmpty(request.Name))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENAMENOTSPECIFIED);
            }

            if (string.IsNullOrEmpty(request.Description))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEDESCRIPTIONNOTSPECIFIED);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            if (!deliveryReadModelInterface.PassiveInvoiceTemplateCanEdit(request.Id))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
