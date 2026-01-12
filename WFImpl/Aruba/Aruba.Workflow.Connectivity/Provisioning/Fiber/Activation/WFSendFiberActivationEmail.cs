using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Globalization;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSendFiberActivationEmail : WorkflowBase<DTO.SendFiberActivationEmailRequest, ReadModel.FiberSendActivationEmailResult, WFSendFiberActivationEmailValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Activated.NoteContent") ?? "WFSendFiberActivationEmail";

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public WFSendFiberActivationEmail(MessageBrokerRequest message) : base(message)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPNotifyFiberGenericEventToCustomer(new DTO.FiberGenericEventCustomerNotification()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPNotifyFiberGenericEventToCustomer)
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                var currentStep = operation as OPNotifyFiberGenericEventToCustomer;
                currentStep.Parameter.EventType = DTO.Enums.FiberServiceEventType.LineActivated;
                currentStep.Parameter.ServiceId = Parameter.ServiceId;
                currentStep.Parameter.OrderId = service.FirstOrderId;
                currentStep.Parameter.ForceNotification = Parameter.ForceNotification;
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            bool isStaticIpv4Present = service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Activating && service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated
                || service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Active && service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.Active;

            if (isStaticIpv4Present)
            {
                SendStaticIpv4ActivationNotification(service);
            }

            if (!string.IsNullOrWhiteSpace(Parameter.Operator))
            {
                AddOperationServiceNote();
            }
        }

        private void SendStaticIpv4ActivationNotification(ReadModel.FiberService service)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberStaticIpEventToCustomer", new DTO.FiberStaticIpEventCustomerNotification
            {
                ServiceId = service.ServiceID,
                StaticIpAdditionalServiceId = service.StaticIpv4AdditionalServiceId.Value,
                EventType = DTO.Enums.FiberServiceEventType.StaticIpv4Activated,
                IsOnDemandRequest = false,
                ForceNotification = Parameter.ForceNotification
            });
        }

        private void AddOperationServiceNote()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery", "Aruba.Workflow.ArubaWF.Delivery.WFServiceNote.WFInsertServiceNote", new DTO.DeliveryServiceNote
            {
                ServiceId = Parameter.ServiceId,
                Content = $"{OperationServiceNote} - {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)}",
                CreatedBy = Parameter.Operator
            });
        }
    }
}