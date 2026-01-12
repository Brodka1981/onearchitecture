using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class GetTemplateEntriesValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceGetTemplateEntriesParameters>
    {
        public GetTemplateEntriesValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceGetTemplateEntriesParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.PageSize <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PAGESIZENOTVALID);
            }

            if (request.CurrentPage < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CURRENTPAGENOTVALID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            if (request.TemplateId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTSPECIFIED);
            }

            var migrationList = deliveryReadModelInterface.PassiveInvoiceGetTemplate(request.TemplateId);
            if (migrationList == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
            }

            if (request.EntryTypeId.HasValue)
            {
                if (!Enum.IsDefined(typeof(PassiveInvoiceEntryType), request.EntryTypeId.Value))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID);
                }
            }
        }
    }
}