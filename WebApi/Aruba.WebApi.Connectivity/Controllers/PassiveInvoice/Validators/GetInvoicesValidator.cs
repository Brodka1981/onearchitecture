using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class GetInvoicesValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceGetInvoicesParameters>
    {
        public GetInvoicesValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceGetInvoicesParameters request)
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

            if (request.ProviderId != null && !Enum.IsDefined(typeof(PassiveInvoiceProvider), request.ProviderId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID);
            }

            if (request.TemplateTypeId != null && request.TemplateTypeId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTVALID);
            }

            if (request.DateStart != null && request.DateEnd != null && request.DateStart > request.DateEnd)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENDALIDITY_LESS_STARTALIDITY.AddPar(request.DateStart, request.DateEnd));
            }

            if (request.TotalNoVatStart != null && request.TotalNoVatEnd != null && request.TotalNoVatStart > request.TotalNoVatEnd)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PRICEEND_LESS_PRICESTART.AddPar(request.TotalNoVatStart, request.TotalNoVatEnd));
            }

            if (request.ReconciliationStatusId != null && request.ReconciliationStatusId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_RECONCILIATIONSTATUSIDNOTVALID);
            }

            if (request.ExecutionStatusId != null && request.ExecutionStatusId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_EXECUTIONSTATUSIDNOTVALID);
            }
        }
    }
}