using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class CreateEntryValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceCreateEntryRequest>
    {
        public CreateEntryValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceCreateEntryRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            // Provider
            sharedValidations.ValidateProvider(request.ProviderId);

            // EntryTyper
            sharedValidations.ValidateEntryType(request.EntryTypeId);

            var entryType = deliveryReadModelInterface.PassiveInvoiceGetEntryTypes()
                .First(et => et.PassiveInvoiceEntryTypeId == (int)request.EntryTypeId);
            if (entryType.PassiveInvoiceEntryTemporalTypeId == ReadModel.Enums.PassiveInvoiceEntryTemporalType.Periodo)
            {
                if (request.EntryModeId == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDNOTSPECIFIED);
                }

                if (request.BoundsStyleId == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDNOTSPECIFIED);
                }

                // EntryMode
                sharedValidations.ValidateEntryMode(request.EntryModeId.Value);

                var entryBoundsStyles = deliveryReadModelInterface.PassiveInvoiceGetEntryBoundsStyles();
                if (!entryBoundsStyles.Any(ebs => ebs.PassiveInvoiceEntryBoundsStyleId == request.BoundsStyleId))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDNOTVALID);
                }
            }
            else
            {
                if (request.EntryModeId != null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDISNOTREQUESTED);
                }

                if (request.BoundsStyleId != null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDISNOTREQUESTED);
                }
            }

            if (string.IsNullOrEmpty(request.Code))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYCODENOTVALID);
            }

            if (string.IsNullOrEmpty(request.Description))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYDESCRIPTIONNOTVALID);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            if (request.ValidityEnd.Date < request.ValidityStart.Date)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENDVALIDITY_LESS_STARTVALIDITY.AddPar(request.ValidityStart, request.ValidityEnd));
            }

            var entries = deliveryReadModelInterface.PassiveInvoiceGetEntries(providerId: request.ProviderId, code: request.Code);
            // Questo evita che ci sia un'entry con stesso codice, stesse date di validità e stesso prezzo
            if (entries.Any(e => e.Code == request.Code
                && e.ValidityStart == request.ValidityStart
                && e.ValidityEnd == request.ValidityEnd
                && e.UnitPrice == request.UnitPrice
                && e.EntryTemporalTypeId == entryType.PassiveInvoiceEntryTemporalTypeId
                && e.EntryModeId == (ReadModel.Enums.PassiveInvoiceEntryMode?)request.EntryModeId
                && e.EntryBoundsStyleId == request.BoundsStyleId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRY_ALREADYEXIST);
            }

            if (entries.Any(e => e.Code == request.Code && !(request.ValidityStart > e.ValidityEnd || request.ValidityEnd < e.ValidityStart)))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRY_VALIDITYOVERLAP);
            }

            // Currency
            if (request.CurrencyId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.CurrencyId)));
            }

            var commReadModelInterface = new COMM_ReadModelInterface(Controller.UserContext);

            var currencies = commReadModelInterface.GetCurrencies();
            if (!currencies.Any(x => x.CurrencyID == request.CurrencyId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.CurrencyId)));
            }

            //if (request.ValidityStart != null && request.ValidityStart.Value.Date < DateTime.UtcNow.Date)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_STARTVALIDITY_LESS_TODAY.AddPar(request.ValidityStart.Value));
            //}

            //if(request.ValidityEnd != null && request.ValidityEnd.Value.Date < DateTime.UtcNow.Date)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENDVALIDITY_LESS_TODAY.AddPar(request.ValidityEnd.Value));
            //}
        }
    }
}
