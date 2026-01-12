using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberXboxGamePassVoucherEventToCustomer : OperationBase<DTO.FiberXboxGamePassVoucherEventCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberXboxGamePassVoucherEventCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberXboxGamePassVoucherEventToCustomer(DTO.FiberXboxGamePassVoucherEventCustomerNotification parameter) : base(parameter) { }

        private ReadModel.FiberService service;
        private ReadModel.Anagrafica customer;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                FiberCustomerNotification notificationData = GetNotificationData();
                if (notificationData != null)
                {
                    notificationHelper.SendCustomerNotification(service, Parameter.OrderId, notificationData);
                }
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
            if (Parameter.VoucherStatus != DTO.Enums.FiberXboxGamePassVoucherStatus.Generated) return null;

            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.XBoxGamePassCode,
                Parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                        new NTF.Parameter("COGNOME", customer.CognomeRs),
                        new NTF.Parameter("LOGIN", service.Login),
                        new NTF.Parameter("NOME", customer.Nome)
                    },
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"VoucherId_{Parameter.VoucherId}"
            };
        }
    }
}