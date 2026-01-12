using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFCommContractsSAPFixContractDate : WorkflowBase<DTO.WFCommContractsSAPFixContractDate_Request, ReadModel.WFCommContractsSAPFixContractDate_Response, NullWorkflowOperationValidator<DTO.WFCommContractsSAPFixContractDate_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCommContractsSAPFixContractDate(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCommContractsSAPFixContractDate(Parameter));

            return steps;
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
