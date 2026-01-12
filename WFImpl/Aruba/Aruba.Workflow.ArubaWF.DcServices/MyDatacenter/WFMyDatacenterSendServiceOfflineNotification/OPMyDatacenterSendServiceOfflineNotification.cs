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
    public class OPMyDatacenterSendServiceOfflineNotification : OperationBase<DTO.MyDatacenterSendServiceOfflineNotificationParameters, bool, NullWorkflowOperationValidator<DTO.MyDatacenterSendServiceOfflineNotificationParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly int serviceID;
        private readonly DTO.Enums.MyDatacenterModuleType serviceType;

        public OPMyDatacenterSendServiceOfflineNotification(DTO.MyDatacenterSendServiceOfflineNotificationParameters parameter) : base(parameter)
        {
            //i define private readonly strings just to let clear what parameters should be used for this step operation:
            serviceID = parameter.ServiceID;
            serviceType = parameter.ServiceType;
        }


        public override void Run()
        {
            string login;
            string nomeCognomeOragioneSociale;

            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext); //needed to retrieve order data and server data
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext); //needed to retrieve customer email

            List<NTF.Recipient> recipients = new List<NTF.Recipient>();
            Result = false;


            if (!string.IsNullOrEmpty(ContextUserName))
            {
                login = ContextUserName;
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);
            }

            var serviceData = technoServReadModelInterface.GetMyDatacenterOrderDataForServiceOfflineNotification(serviceID,serviceType);

            if (serviceData != null)
            {
                var datascadenza = serviceData.DataScadenza.AddDays(36);
                recipients.Add(new NTF.Recipient(serviceData.Email, NTF.AddressTypes.Mail));

                //dati cliente
                if (serviceData.FirstName != "") { nomeCognomeOragioneSociale = serviceData.FirstName + " " + serviceData.BusinessName; }
                else { nomeCognomeOragioneSociale = serviceData.BusinessName; }


                //TO DO: Revisione parametri
                var parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("P:LOGIN", serviceData.Login), //footer parameter

                    new NTF.Parameter("IDORDINE", serviceData.MultiOrderID),
                    new NTF.Parameter("NOMESERVER", serviceData.ServiceName),
                    new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                    new NTF.Parameter("DATASCADENZA36GG", datascadenza.ToString("dd/MM/yyyy")),
                    //new NTF.Parameter("LOGIN", login),
                };

                var notificationType = NTF.NotificationTypes.AvvisoDisattivazioneServizio;

                try
                {
                    if (technoServReadModelInterface.IsCloudDcsLegacyUser(serviceID, serviceType))
                    {
                        //revert to old template
                        notificationType = NTF.NotificationTypes.AvvisoDisattivatoSD;
                    }
                }
                catch 
                {
                    //service not supported by CMP
                    notificationType = NTF.NotificationTypes.AvvisoDisattivatoSD;
                }

                //invio effettivo della mail:
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: notificationType,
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
