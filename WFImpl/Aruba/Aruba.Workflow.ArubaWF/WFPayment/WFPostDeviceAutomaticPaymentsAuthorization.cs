using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFPostDeviceAutomaticPaymentsAuthorization : WorkflowBase<DTO.DeviceAutomaticPaymentsAuthorizationInternal, ReadModel.DeviceAutomaticPaymentsAuthorizationResult, PostDeviceAutomaticPaymentsAuthorizationValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFPostDeviceAutomaticPaymentsAuthorization(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.DeviceAutomaticPaymentsAuthorizationInternal operationParameter = Parameter;

            steps.Add(new OPPostDeviceAutomaticPaymentsAuthorization(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }
    }
}