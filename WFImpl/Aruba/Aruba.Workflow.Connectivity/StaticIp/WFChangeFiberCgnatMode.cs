using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFChangeFiberCgnatMode : WorkflowBase<DTO.ChangeFiberCgnatModeRequest, ReadModel.ChangeFiberCgnatModeResult, WFChangeFiberCgnatModeValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFChangeFiberCgnatMode(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPStartFiberCgnatModeTransition(Parameter));
            steps.Add(new OPProcessFiberRadiusProvisioning(new DTO.ProcessFiberRadiusProvisioningParameter
            {
                IsManualProvisioning = true
            }));
            steps.Add(new OPFinalizeFiberCgnatModeTransition(new DTO.FinalizeFiberCgnatModeTransitionRequest
            {
                ServiceId = Parameter.ServiceId
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPProcessFiberRadiusProvisioning)
            {
                ReadModel.StartFiberCgnatModeTransitionResult output = GetStepOperation<OPStartFiberCgnatModeTransition>().Result;
                DTO.ProcessFiberRadiusProvisioningParameter input = ((OPProcessFiberRadiusProvisioning)operation).Parameter;

                input.WorkOrderId = output.WorkOrderId.Value;
            }
            else if (operation is OPFinalizeFiberCgnatModeTransition)
            {
                ReadModel.StartFiberCgnatModeTransitionResult output = GetStepOperation<OPStartFiberCgnatModeTransition>().Result;
                DTO.FinalizeFiberCgnatModeTransitionRequest input = ((OPFinalizeFiberCgnatModeTransition)operation).Parameter;

                input.ProvisioningLockId = output.ProvisioningLockId;
            }
        }
    }
}