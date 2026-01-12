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
    public class OPNotifyFiberAutoPayDisableToCustomer : OperationBase<DTO.FiberAutoPayDisableCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberAutoPayDisableCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberAutoPayDisableToCustomer(DTO.FiberAutoPayDisableCustomerNotification parameter) : base(parameter) { }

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

                notificationHelper.SendCustomerNotification(service, orderId: null, notification: GetNotificationData());
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_DISABLEAUTOPAY_NOTIFICATIONFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }

        private FiberCustomerNotification GetNotificationData()
        {
            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.AutoPagDissociatoNonAutorizzato,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                    new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                    new NTF.Parameter("COGNOME", customer.CognomeRs),
                    new NTF.Parameter("NOME", customer.Nome),
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                },
                SendEmailToCustomer = true,
                SendSmsToCustomer = true,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"EventId_{(!string.IsNullOrWhiteSpace(Parameter.EventId) ? Parameter.EventId : Guid.NewGuid().ToString())}"
            };
        }
    }
}
