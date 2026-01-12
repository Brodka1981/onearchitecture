using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFSubmitRequestChangeDataNoAuth : WorkflowBase<DTO.RequestChangeDataNoAuthSubmitRequest, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthSubmitRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSubmitRequestChangeDataNoAuth(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSubmitRequestChangeDataNoAuth(operationPar));
            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }

        

        public override void ExecuteNextWorkflowAsync()
        {
            
        }

    }
}
