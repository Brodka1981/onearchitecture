using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPUpdateFiberRevertedSddStatus : OperationBase<DTO.UpdateFiberRevertedSddStatusRequest, ReadModel.UpdateFiberRevertedSddStatusResult, NullWorkflowOperationValidator<DTO.UpdateFiberRevertedSddStatusRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPUpdateFiberRevertedSddStatus(DTO.UpdateFiberRevertedSddStatusRequest parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                deliveryModelInterface.SetFiberServiceRevertedSddProcessed(Parameter.OrderId, Parameter.IsProcessed);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_STATUSUPDATE_OPERATIONFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}