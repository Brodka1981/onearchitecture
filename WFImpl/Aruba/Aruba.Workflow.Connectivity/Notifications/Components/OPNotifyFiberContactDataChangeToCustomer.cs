using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberContactDataChangeToCustomer : OperationBase<DTO.FiberContactDataChangeCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberContactDataChangeCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberContactDataChangeToCustomer(DTO.FiberContactDataChangeCustomerNotification parameter) : base(parameter) { }

        NotificationHelper notificationHelper;

        ReadModel.FiberService service;
        ReadModel.Anagrafica customer;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                if (ShouldSendNotification())
                {
                    SendCustomerNotification();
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

        private bool ShouldSendNotification()
        {
            if (!string.IsNullOrWhiteSpace(customer.Cell))
            {
                return IsOtherThanContactPhoneNumber(customer.Cell);
            }

            if (!string.IsNullOrWhiteSpace(customer.Telefono))
            {
                return IsOtherThanContactPhoneNumber(customer.Telefono);
            }

            return true;
        }

        private bool IsOtherThanContactPhoneNumber(string customerPhoneNumber)
        {
            string normalizedCustomerPhoneNumber = string.Format("+{0}", string.Join("", customerPhoneNumber.Where(character => char.IsDigit(character))));

            return normalizedCustomerPhoneNumber != service.ContactPhoneNumber.ToString();
        }

        private void SendCustomerNotification()
        {
            var notificationParameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("COGNOME", customer.CognomeRs ?? string.Empty),
                new NTF.Parameter("NOME", customer.Nome ?? string.Empty),
                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
            };

            notificationHelper.SendCustomerNotification(service, null, new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.InvioInformativaPrivacy,
                Parameters = notificationParameters,
                SendEmailToCustomer = false,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = true
            });
        }
    }
}