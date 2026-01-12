using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPCreateEntry : OperationBase<DTO.PassiveInvoiceCreateEntryRequest, ReadModel.PassiveInvoiceCreateEntryResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceCreateEntryRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPCreateEntry(DTO.PassiveInvoiceCreateEntryRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceCreateEntryResponse();

            try
            {
                Result.Id = deliveryModelInterface.PassiveInvoiceInsertEntry(Parameter.ProviderId, Parameter.EntryTypeId,
                    Parameter.EntryModeId, Parameter.BoundsStyleId,
                    Parameter.Code, Parameter.Description,
                    Parameter.ValidityStart, Parameter.ValidityEnd,
                    Parameter.UnitPrice, Parameter.CurrencyId, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_INSERTEENTRY, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
