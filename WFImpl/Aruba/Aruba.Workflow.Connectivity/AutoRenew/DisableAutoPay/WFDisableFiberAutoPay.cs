using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFDisableFiberAutoPay : WorkflowBase<DTO.DisableFiberAutoPayRequest, ReadModel.DisableFiberAutoPayResult, WFDisableFiberAutoPayValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFDisableFiberAutoPay(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.DisableFiberAutoPayRequest operationParameter = Parameter;

            steps.Add(new OPDisableFiberAutoPay(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
