using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class GetEntriesValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceGetEntriesParameters>
    {
        public GetEntriesValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceGetEntriesParameters request)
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

            if (request.EntryTypeId != null && !Enum.IsDefined(typeof(PassiveInvoiceEntryType), request.EntryTypeId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID);
            }

            //if (request.ValidityEnd != null && request.ValidityStart != null && request.ValidityEnd.Value.Date < request.ValidityStart.Value.Date)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENDVALIDITY_LESS_STARTVALIDITY.AddPar(request.ValidityStart.Value, request.ValidityEnd.Value));
            //}

            if (request.UnitPriceStart != null && request.UnitPriceEnd != null && request.UnitPriceEnd.Value < request.UnitPriceStart.Value)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PRICEEND_LESS_PRICESTART.AddPar(request.UnitPriceStart.Value, request.UnitPriceEnd.Value));
            }
        }
    }
}