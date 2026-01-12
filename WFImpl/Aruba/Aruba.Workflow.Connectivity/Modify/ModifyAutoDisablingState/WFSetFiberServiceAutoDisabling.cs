using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSetFiberServiceAutoDisabling : WorkflowBase<DTO.SetFiberAutoDisablingRequest, ReadModel.SetFiberAutoDisablingRequestResult, WFSetFiberServiceAutoDisablingValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSetFiberServiceAutoDisabling(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.SetFiberAutoDisablingRequest operationParameter = Parameter;

            steps.Add(new OPSetFiberServiceAutoDisabling(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}