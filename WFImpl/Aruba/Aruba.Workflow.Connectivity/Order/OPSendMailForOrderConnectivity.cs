using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSendMailForOrderConnectivity : OperationBase<DTO.SendMailForConnectivityOrderInfo, ReadModel.SendMailForConnectivityOrderResult, NullWorkflowOperationValidator<DTO.SendMailForConnectivityOrderInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForOrderConnectivity(DTO.SendMailForConnectivityOrderInfo parameter) : base(parameter) { }

        public override void Run()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            int orderId = Parameter.OrderId;

            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.ToString());
                ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, service.LoginID, true).Customers.FirstOrDefault();

                var notificationParameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                    new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                    new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                    new NTF.Parameter("COGNOME", customer.CustomerLastName),
                    new NTF.Parameter("DATA_EMISSIONE_ORDINE", Parameter.OrderDate.ToString("f", CultureInfo.CreateSpecificCulture("it-IT"))),
                    new NTF.Parameter("IDORDINE", orderId),
                    new NTF.Parameter("LOGIN", service.Login),
                    new NTF.Parameter("NOME", customer.CustomerFirstName),
                    new NTF.Parameter("NUMBER_PORTABILITY", service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration ? "YES" : "NO"),
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                    new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString())
                };

                notificationHelper.SendCustomerNotification(service, Parameter.OrderId, new FiberCustomerNotification
                {
                    Type = NTF.NotificationTypes.ConfOrdine,
                    Parameters = notificationParameters,
                    SendEmailToCustomer = true,
                    SendSmsToCustomer = false,
                    SendSmsToContactPerson = false
                });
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
    }
}