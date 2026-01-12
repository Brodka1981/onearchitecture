using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPUpdateMatchCriteria : OperationBase<DTO.PassiveInvoiceUpdateMatchCriteriaRequest, ReadModel.PassiveInvoiceUpdateMatchCriteriaResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceUpdateMatchCriteriaRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPUpdateMatchCriteria(DTO.PassiveInvoiceUpdateMatchCriteriaRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceUpdateMatchCriteriaResponse();

            try
            {
                deliveryModelInterface.PassiveInvoiceUpdateMatchCriteria(Parameter.Id, Parameter.ProviderId, Parameter.EntryTypeId,
                                                                          Parameter.Name, Parameter.Value, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_UPDATEMATCHCRITERIA, ex);
            }

        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
