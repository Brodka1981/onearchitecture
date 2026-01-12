using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSetFiberServiceDeactivationReason : OperationBase<DTO.SetFiberDeactivationReasonRequest, ReadModel.SetFiberDeactivationReasonRequestResult, NullWorkflowOperationValidator<DTO.SetFiberDeactivationReasonRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSetFiberServiceDeactivationReason(DTO.SetFiberDeactivationReasonRequest parameter) : base(parameter) { }

        private DELIVERY_ModelInterface deliveryModelInterface;

        public override void Run()
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                deliveryModelInterface.SetFiberServiceDeactivationReason(Parameter.ServiceId, Parameter.Reason);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_SETDEACTIVATIONREASON_OPERATIONFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}