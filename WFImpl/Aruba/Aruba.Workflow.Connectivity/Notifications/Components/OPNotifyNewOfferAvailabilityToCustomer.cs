using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyNewOfferAvailabilityToCustomer : OperationBase<DTO.NewOfferAvailabilityCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.NewOfferAvailabilityCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPNotifyNewOfferAvailabilityToCustomer(DTO.NewOfferAvailabilityCustomerNotification parameter) : base(parameter) { }

        private ReadModel.FiberService service;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                notificationHelper.SendCustomerNotification(service, null, GetNotificationData());
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }

        private FiberCustomerNotification GetNotificationData()
        {
            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Fibra_Retention_1,
                SendEmailToCustomer = false,
                SendSmsToCustomer = true,
                SendSmsToContactPerson = false
            };
        }
    }
}