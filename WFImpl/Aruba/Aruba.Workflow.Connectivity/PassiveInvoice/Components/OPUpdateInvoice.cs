using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPUpdateInvoice : OperationBase<DTO.PassiveInvoiceUpdateInvoiceRequest, ReadModel.PassiveInvoiceUpdateInvoiceResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceUpdateInvoiceRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPUpdateInvoice(DTO.PassiveInvoiceUpdateInvoiceRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceUpdateInvoiceResponse();
            var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(Parameter.Id);

            deliveryModelInterface.BeginTransaction();
            try
            {
                deliveryModelInterface.PassiveInvoiceUpdateInvoice(Parameter.Id, Parameter.Number, Parameter.Date, Parameter.CurrencyId,
                    Parameter.TotalNoVat, Parameter.VatPercentage, Parameter.VatValue, Parameter.TotalVat,
                    Parameter.FileNamePdf);

                if (Parameter.CurrencyId != invoice.CurrencyId || Parameter.TotalNoVat != invoice.TotalNoVat ||
                    Parameter.VatPercentage != invoice.VatPercentage || Parameter.VatValue != invoice.VatValue ||
                    Parameter.TotalVat != invoice.TotalVat)
                {
                    deliveryModelInterface.PassiveInvoiceCreateInvoiceExecution(Parameter.Id, Parameter.OperatorName);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_UPDATEINVOICE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
