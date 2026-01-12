using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberCustomInstallationOrder : WorkflowBase<DTO.ProcessFiberCustomInstallationOrderParameter, ReadModel.ProcessFiberCustomInstallationOrderResult, NullWorkflowOperationValidator<DTO.ProcessFiberCustomInstallationOrderParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberCustomInstallationOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberCustomInstallationOrderParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberCustomInstallationOrder(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}