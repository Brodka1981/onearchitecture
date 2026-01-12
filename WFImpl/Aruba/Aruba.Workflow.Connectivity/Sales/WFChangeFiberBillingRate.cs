using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFChangeFiberBillingRate : WorkflowBase<DTO.ChangeFiberBillingRateRequest, ReadModel.ChangeFiberBillingRateResult, WFChangeFiberBillingRateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFChangeFiberBillingRate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ChangeFiberBillingRateRequest operationParameter = Parameter;

            steps.Add(new OPChangeFiberBillingRate(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
