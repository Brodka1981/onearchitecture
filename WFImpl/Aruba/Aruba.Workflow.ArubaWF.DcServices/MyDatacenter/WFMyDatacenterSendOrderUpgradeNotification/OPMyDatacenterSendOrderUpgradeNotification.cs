using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;



namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSendOrderUpgradeNotification : OperationBase<DTO.MyDatacenterSendOrderUpgradeNotificationParameters, bool, NullWorkflowOperationValidator<DTO.MyDatacenterSendOrderUpgradeNotificationParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly int orderID;

        public OPMyDatacenterSendOrderUpgradeNotification(DTO.MyDatacenterSendOrderUpgradeNotificationParameters parameter) : base(parameter)
        {
            //i define private readonly strings just to let clear what parameters should be used for this step operation:
            orderID = parameter.OrderID;
        }


        public override void Run()
        {
            string login;
            string nomeCognomeOragioneSociale;

            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext); //needed to retrieve order data and server data
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext); //needed to retrieve customer email

            List<NTF.Recipient> recipients = new List<NTF.Recipient>();
            Result = false;

            var serviceData = technoServReadModelInterface.GetMyDatacenterOrderDataForUpgradeNotification(orderID);

            if (serviceData != null)
            {
                recipients.Add(new NTF.Recipient(serviceData.Email, NTF.AddressTypes.Mail));

                //dati cliente
                if (serviceData.FirstName != "") { nomeCognomeOragioneSociale = serviceData.FirstName + " " + serviceData.BusinessName; }
                else { nomeCognomeOragioneSociale = serviceData.BusinessName; }

                var parameters = new List<NTF.Parameter>
                {

                    new NTF.Parameter("IDORDINE", serviceData.MultiorderID),
                    new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                    new NTF.Parameter("P:LOGIN", serviceData.Login),
                    new NTF.Parameter("SERVIZIO", serviceData.ServiceName)
                };

                //invio effettivo della mail:
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.ConfAttOrdineUpgradeMYDC,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: serviceData.CommLanguage
                );

                Result = true;
            }
        }

        public override void Reverse()
        {
        }

    }

}
