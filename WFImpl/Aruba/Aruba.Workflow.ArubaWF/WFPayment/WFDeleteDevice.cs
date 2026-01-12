using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFDeleteDevice : WorkflowBase<DeleteDeviceInternal, bool, NullWorkflowOperationValidator<DeleteDeviceInternal>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFDeleteDevice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDeleteDevice(operationPar));

            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var ids = GetFiberIds();
            if (Result && ids.Count > 0)
            {
                SendNotifications(ids);
            }
        }

        private void SendNotifications(List<int> ids)
        {
            var request = new DTO.FiberDeletePaymentDeviceCustomerNotification
            {
                FiberServiceIds = ids
            };

            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberDeletePaymentDeviceToCustomer", request);
        }

        private List<int> GetFiberIds()
        {
            var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var list = technoReadModelInterface.GetCustomerDeviceServices(Parameter.DeviceId, MapDeviceType(Parameter.DeviceType));
            return list.Where(s => s.ServiceType == ReadModel.Enums.ServiceType.Fiber)
                .Select(s => s.ServiceId)
                .ToList();
        }

        private ReadModel.Enums.DeviceType MapDeviceType(DTO.Enums.DeviceType deviceType)
        {
            switch (deviceType)
            {
                case DTO.Enums.DeviceType.CreditCard:
                    return ReadModel.Enums.DeviceType.CreditCard;
                case DTO.Enums.DeviceType.Ingenico:
                    return ReadModel.Enums.DeviceType.Ingenico;
                case DTO.Enums.DeviceType.PayPal:
                    return ReadModel.Enums.DeviceType.PayPal;
                case DTO.Enums.DeviceType.Sdd:
                    return ReadModel.Enums.DeviceType.Sdd;
                default:
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_MAPDEVICETYPE_FAILED);
            }
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }
    }
}
