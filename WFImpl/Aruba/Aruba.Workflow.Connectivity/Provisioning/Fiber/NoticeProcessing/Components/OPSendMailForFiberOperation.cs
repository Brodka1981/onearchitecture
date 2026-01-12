using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSendMailForFiberOperation : OperationBase<DTO.SendMailForFiberOperationInfo, ReadModel.SendMailForFiberOperationResult, NullWorkflowOperationValidator<DTO.SendMailForFiberOperationInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForFiberOperation(DTO.SendMailForFiberOperationInfo parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberServiceOperation operation = deliveryReadModelInterface.GetFiberServiceOperation(Parameter.FiberServiceOperationId);
            ReadModel.FiberServiceWorkOrder workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(operation.WorkOrderId);
            ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(workOrder.ServiceId);
            ReadModel.DeliveryService service = deliveryReadModelInterface.GetDeliveryService(fiberService.ServiceID);

            NotificationData notificationData = new NotificationData
            {
                CustomerId = service.CustomerId,
                OrderId = workOrder.OrderId,
                ServiceId = fiberService.ServiceID,
                Recipient = new NTF.Recipient(fiberService.Email, NTF.AddressTypes.Mail),
            };

            //switch (operation.EventType)
            //{
            //    case ReadModel.Enums.FiberServiceEventType.ActivationAccepted:
            //        notificationData.NotificationType = NTF.NotificationTypes.ConnectivityFiberActivationAccepted;
            //        notificationData.Parameters = GetActivationAcceptedMailParamters(workOrder);
            //        break;
            //    case ReadModel.Enums.FiberServiceEventType.DacConfirmed:
            //        break;
            //    case ReadModel.Enums.FiberServiceEventType.LineActivated:
            //        notificationData.NotificationType = NTF.NotificationTypes.ConnectivityFiberLineActivated;
            //        notificationData.Parameters = GetLineActivatedMailParamters(workOrder);
            //        break;
            //    case ReadModel.Enums.FiberServiceEventType.LineDeactivated:
            //        notificationData.NotificationType = NTF.NotificationTypes.ConnectivityFiberLineDeactivated;
            //        notificationData.Parameters = GetLineDeactivatedMailParamters(workOrder);
            //        break;
            //    case ReadModel.Enums.FiberServiceEventType.LineModified:
            //        notificationData.NotificationType = NTF.NotificationTypes.ConnectivityFiberLineModified;
            //        notificationData.Parameters = GetLineModifiedMailParamters(workOrder);
            //        break;
            //    default:
            //        break;
            //}

            SendMail(notificationData);
        }

        private List<NTF.Parameter> GetActivationAcceptedMailParamters(ReadModel.FiberServiceWorkOrder workOrder)
        {
            return new List<NTF.Parameter>
            {
                new NTF.Parameter("ORDERID", workOrder.OrderId)
            };
        }

        private List<NTF.Parameter> GetLineActivatedMailParamters(ReadModel.FiberServiceWorkOrder workOrder)
        {
            return new List<NTF.Parameter>
            {
                new NTF.Parameter("ORDERID", workOrder.OrderId)
            };
        }

        private List<NTF.Parameter> GetLineDeactivatedMailParamters(ReadModel.FiberServiceWorkOrder workOrder)
        {
            return new List<NTF.Parameter>
            {
                new NTF.Parameter("ORDERID", workOrder.OrderId)
            };
        }

        private List<NTF.Parameter> GetLineModifiedMailParamters(ReadModel.FiberServiceWorkOrder workOrder)
        {
            return new List<NTF.Parameter>
            {
                new NTF.Parameter("ORDERID", workOrder.OrderId)
            };
        }

        private void SendMail(NotificationData data)
        {
            NTF.NotificationsCaller.SendNotification(
                   serviceType: NTF.ServiceTypes.CONNECTIVITY,
                   notificationType: data.NotificationType,
                   recipients: new List<NTF.Recipient> { data.Recipient },
                   parameters: data.Parameters,
                   languageIsoCode: "it",
                   additionalInfo: new NTF.AdditionalInfo
                   {
                       CompanyID = Parameter.CompanyId,
                       CustomerID = data.CustomerId,
                       OrderID = data.OrderId?.ToString(),
                       ServiceID = data.ServiceId
                   }
               );
        }

        public override void Reverse()
        {
        }

        class NotificationData
        {
            public int ServiceId { get; set; }
            public int? OrderId { get; set; }
            public int CustomerId { get; set; }
            public NTF.NotificationTypes NotificationType { get; set; }
            public NTF.Recipient Recipient { get; set; }
            public List<NTF.Parameter> Parameters { get; set; }
        }
    }
}