using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class CreateInvoiceValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceCreateInvoiceRequest>
    {
        public CreateInvoiceValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceCreateInvoiceRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            // Provider
            sharedValidations.ValidateProvider(request.ProviderId);

            // TemplateId
            if (request.TemplateId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTVALID);
            }

            var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(request.TemplateId);
            if (template == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
            }

            if ((PassiveInvoiceProvider)template.PassiveInvoiceProviderId != request.ProviderId)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID);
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
            if (invoiceFileNamePdf.Any())
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILENAMEPDFALREADYEXIST);
            }

            if (string.IsNullOrEmpty(request.InvoiceFileName))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILENAMENOTVALID);
            }

            // FileContent
            if (request.FileContent == null || request.FileContent.Length == 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_FILECONTENTNOTVALID);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);
        }
    }
}