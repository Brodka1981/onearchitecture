using Aruba.Interfaces.Model;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFinalizeFiberCgnatModeTransition : OperationBase<DTO.FinalizeFiberCgnatModeTransitionRequest, ReadModel.ChangeFiberCgnatModeResult, NullWorkflowOperationValidator<DTO.FinalizeFiberCgnatModeTransitionRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPFinalizeFiberCgnatModeTransition(DTO.FinalizeFiberCgnatModeTransitionRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.ChangeFiberCgnatModeResult();

            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            var provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            if (Parameter.ProvisioningLockId.HasValue)
            {
                provisioningLock.Release(Parameter.ServiceId, Parameter.ProvisioningLockId.Value);
            }
        }

        public override void Reverse()
        {
        }
    }
}