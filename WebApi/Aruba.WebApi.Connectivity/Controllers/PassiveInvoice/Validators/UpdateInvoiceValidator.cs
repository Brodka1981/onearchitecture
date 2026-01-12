using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class UpdateInvoiceValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceUpdateInvoiceRequest>
    {
        public UpdateInvoiceValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceUpdateInvoiceRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            // Id
            var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(request.Id);
            if (invoice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICENOTEXIST);
            }

            // Number
            if (string.IsNullOrEmpty(request.Number))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.Number)));
            }

            // Date
            if (request.Date == DateTime.MinValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.Date)));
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

            // Totals (NoVat, VatPerc, VatVal, Vat)
            if (request.TotalNoVat < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.TotalNoVat)));
            }

            if (request.VatPercentage < 0 || request.VatPercentage > 100)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.VatPercentage)));
            }

            if (request.TotalVat < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEDATANOTVALID.AddPar(nameof(request.TotalVat)));
            }

            // FileNamePdf
            if (string.IsNullOrEmpty(request.FileNamePdf))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILENAMEPDFNOTVALID);
            }

            // FileNamePdf Unique
            var invoiceFileNamePdf = deliveryReadModelInterface.PassiveInvoiceGetInvoices(fileNamePdf: request.FileNamePdf);
            if (invoiceFileNamePdf.Any(x => x.PassiveInvoiceId != request.Id))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILENAMEPDFALREADYEXIST);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            if (!deliveryReadModelInterface.PassiveInvoiceCanEdit(request.Id))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}