using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Acs.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.Acs;

namespace Aruba.Workflow.Connectivity.Acs
{
    public class WFAcsRouterRunTask : WorkflowBase<DTO.FiberServiceRouterRunTaskRequest, ReadModel.FiberServiceRouterRunTaskResponse, NullWorkflowOperationValidator<DTO.FiberServiceRouterRunTaskRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFAcsRouterRunTask(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPAcsRouterRunTask(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
