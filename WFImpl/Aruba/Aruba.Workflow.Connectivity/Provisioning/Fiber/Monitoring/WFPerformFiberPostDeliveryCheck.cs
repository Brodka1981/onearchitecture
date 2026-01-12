using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFPerformFiberPostDeliveryCheck : WorkflowBase<DTO.PerformFiberPostDeliveryCheckRequest, ReadModel.PerformFiberPostDeliveryCheckResult, WFPerformFiberPostDeliveryCheckValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFPerformFiberPostDeliveryCheck(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.PerformFiberPostDeliveryCheckRequest operationParameter = Parameter;

            steps.Add(new OPPerformFiberPostDeliveryCheck(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}