using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFReplaceDevicePayment : WorkflowBase<DTO.ReplaceDevicePaymentInternal, bool, NullWorkflowOperationValidator<DTO.ReplaceDevicePaymentInternal>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFReplaceDevicePayment(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPReplaceDevicePayment(Parameter));
            if (AddDeleteStep())
                steps.Add(new OPDeleteCbaDevice(new DTO.DeleteDeviceInternal()));
            return steps;
        }


        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPDeleteCbaDevice)
            {
                var currentStep = operation as OPDeleteCbaDevice;
                var prevStep = previousOperation as OPReplaceDevicePayment;
                currentStep.Parameter.DeviceId = prevStep.Parameter.SourceDeviceId;
                currentStep.Parameter.DeviceType = prevStep.Parameter.SourceDeviceType;
                currentStep.Parameter.CerberoToken = prevStep.Parameter.CerberoToken;
            }
        }

        private bool AddDeleteStep()
        {
            if (Parameter.SourceDeviceType != DTO.Enums.DeviceType.Sdd && Parameter.DestinationDeviceType == DTO.Enums.DeviceType.Sdd)
            {
                var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var list = technoReadModelInterface.GetCustomerDeviceServices(Parameter.SourceDeviceId, (ReadModel.Enums.DeviceType)Parameter.SourceDeviceType);
                var fiberCount = list.Where(s => s.ServiceType == ReadModel.Enums.ServiceType.Fiber).Count();
                var serviceCount = list.Count();

                return fiberCount == serviceCount;
            }

            return true;
        }
    }
}


