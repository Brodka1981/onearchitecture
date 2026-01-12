using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.Connectivity
{
    public class WFDeleteStopGo : WorkflowBase<DTO.FiberServiceDeleteStopGoRequest, ReadModel.DeleteFiberStopGoResult, NullWorkflowOperationValidator<DTO.FiberServiceDeleteStopGoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFDeleteStopGo(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPDeleteStopGo(Parameter),
                new OPProcessRadiusProvisioningForStopGo(new DTO.RadiusProvisioningStopGoParameter() {
                    ForceOnlyReactivationStopGoId = Parameter.StopGoID
                })
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}