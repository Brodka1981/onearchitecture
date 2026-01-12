using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class GetInvoiceItemsValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceGetInvoiceItemsParameters>
    {
        public GetInvoiceItemsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceGetInvoiceItemsParameters request)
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

            if (request.InvoiceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEIDNOTSPECIFIED);
            }

            if (request.ExclusionId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_EXCLUSIONIDNOTVALID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(request.InvoiceId);
            if (invoice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICENOTEXIST);
            }

            if (request.EntryTypeId != null && !Enum.IsDefined(typeof(PassiveInvoiceEntryType), request.EntryTypeId.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID);
            }

            if (request.ReconciliationStatusId != null && !Enum.IsDefined(typeof(PassiveInvoiceReconciliationStatus), request.ReconciliationStatusId.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_RECONCILIATIONSTATUSIDNOTVALID);
            }
        }
    }
}