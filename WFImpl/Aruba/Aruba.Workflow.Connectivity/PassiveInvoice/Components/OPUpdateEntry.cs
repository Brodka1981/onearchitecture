using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPUpdateEntry : OperationBase<DTO.PassiveInvoiceUpdateEntryRequest, ReadModel.PassiveInvoiceUpdateEntryResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceUpdateEntryRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPUpdateEntry(DTO.PassiveInvoiceUpdateEntryRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceUpdateEntryResponse();

            try
            {
                deliveryModelInterface.PassiveInvoiceUpdateEntry(Parameter.Id, Parameter.ProviderId, Parameter.EntryTypeId, Parameter.EntryModeId, Parameter.BoundsStyleId,
                    Parameter.Code, Parameter.Description, Parameter.ValidityStart, Parameter.ValidityEnd, Parameter.UnitPrice, Parameter.CurrencyId, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_UPDATEENTRY, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
