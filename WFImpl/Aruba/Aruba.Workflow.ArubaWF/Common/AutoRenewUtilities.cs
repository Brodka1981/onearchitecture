using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Common
{
    public class AutoRenewUtilities
    {
        public static void SetTicket(ServizioAddebitoAutomatico saa, TicketStatus renewStatus, string message, DateTime? nextDateToRenewRetry)
        {
            var technorailModelInterface = new TECHNO_SERV_ModelInterface(null);
            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(null);
            var dateNow = DateTime.Now;
            int automaticConfigId = 0;
            if (saa.ServiceType == (int)ServiceType.DedicatedServer ||
                    saa.ServiceType == (int)ServiceType.ServerDedicatiSwitch ||
                    saa.ServiceType == (int)ServiceType.ServerDedicatiFirewall ||
                    saa.ServiceType == (int)ServiceType.ServerDedicatiCloudBackup ||
                    saa.ServiceType == (int)ServiceType.ServerDedicatiBoxStorage
                    )
            {
                automaticConfigId = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["AutoRenew.DedicatedServer.IdServiziAddebitiAutomaticiConfig"]);                
            }
            else if (saa.ServiceType == (int)ServiceType.Housing)
            {
                automaticConfigId = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["AutoRenew.Housing.IdServiziAddebitiAutomaticiConfig"]);
            }
            else if (saa.ServiceType == (int)ServiceType.CloudComputing)
            {
                automaticConfigId = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["AutoRenew.Cloud.IdServiziAddebitiAutomaticiConfig"]);
            }
            else if (saa.ServiceType == (int)ServiceType.Fiber)
            {
                automaticConfigId = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["AutoRenew.Fiber.IdServiziAddebitiAutomaticiConfig"]);
            }

            var serviziAddebitiAutomaticiConfig = technorailReadModelInterface.GetAutomaticConfig(automaticConfigId);
            var mailsToSend = serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.FirstOrDefault();

            if (saa.Ticket == null)
            {
                saa.Ticket = new Business.DTO.TECHNORAIL.ServizioAddebitoAutomaticoTicket()
                {
                    AttemptsToAutoRenew = 1,
                    RenewOrderAndPayQueueMessage = message,
                    NextDateToRenewRetry = nextDateToRenewRetry,
                    CreationDate = dateNow,
                    EditDate = dateNow,
                    IDServizioAddebitoAutomatico = saa.IDServizioAddebitoAutomatico,
                    IDServizioAddebitoAutomaticoTicket = 0,
                    RenewOrderAndPayQueueStatus = GetQueueStatus(renewStatus),
                    TicketStatus = renewStatus.ToString(),
                    MailToSendPayOK = mailsToSend.MailToSendPayOK,
                    MailToSendPayKO = mailsToSend.MailToSendPayKO
                };
            }
            else
            {
                saa.Ticket.RenewOrderAndPayQueueMessage = message;
                saa.Ticket.NextDateToRenewRetry = nextDateToRenewRetry;
                saa.Ticket.EditDate = dateNow;                
                saa.Ticket.RenewOrderAndPayQueueStatus = GetQueueStatus(renewStatus);
                saa.Ticket.TicketStatus = renewStatus.ToString();
                saa.Ticket.MailToSendPayOK = mailsToSend.MailToSendPayOK;
                saa.Ticket.MailToSendPayKO = mailsToSend.MailToSendPayKO;
            }

            if (saa.Ticket.TicketStatus.ToUpper().Equals("AUTORENEWSUCCESS"))
            {
                saa.Ticket.AttemptsToAutoRenew = 1;
                saa.Ticket.LastRenewedDate = DateTime.Now;
            }
            else
            {
                saa.Ticket.AttemptsToAutoRenew++;
            }
                

            technorailModelInterface.UpdateOrInsertServiziAddebitiAutomaticiTicket(saa.Ticket);
        }

        private static string GetQueueStatus(TicketStatus status)
        {
            string result = string.Empty;
            switch (status)
            {
                case TicketStatus.AutoRenewFailed:
                case TicketStatus.AutoRenewOrderFailed:
                    result = "Failed";
                    break;
                case TicketStatus.AutoRenewSkipped:
                    result = "Skipped";
                    break;
                case TicketStatus.WaitingPaymentFromCBA:
                    result = "Success";
                    break;
                case TicketStatus.WaitingNextAutoRenewAttempt:
                    result = "Waiting";
                    break;
                case TicketStatus.ServiceTransfered:
                    result = "Skipped";
                    break;
                case TicketStatus.AutoRenewSuccess:
                    result = "Success";
                    break;
                default:
                    throw new Exception(string.Format("TicketStatus not recognized ({0})", status));
            }
            return result;
        }

        public enum TicketStatus
        {
            AutoRenewFailed = 0,
            AutoRenewSuccess = 1,
            AutoRenewSkipped = 2,
            WaitingPaymentFromCBA = 4,
            WaitingNextAutoRenewAttempt = 8,
            AutoRenewOrderFailed = 16,
            ServiceTransfered = 32,
        }

        public static ServiceType GetAddebitiServiceType(DcServiceType dcServiceType)
        {
            ServiceType addebitiServiceType;
            switch (dcServiceType)
            {
                case DcServiceType.DedicatedServer:
                    addebitiServiceType = ServiceType.DedicatedServer;
                    break;
                case DcServiceType.Housing:
                    addebitiServiceType = ServiceType.Housing;
                    break;
                default:
                    addebitiServiceType = ServiceType.DedicatedServer;
                    break;
            }
            return addebitiServiceType;
        }

        public static ServiceType GetAddebitiServiceType(MyDatacenterAutoRenewModuleType myDatacenterModuleType)
        {
            ServiceType addebitiServiceType;
            switch (myDatacenterModuleType)
            {
                case MyDatacenterAutoRenewModuleType.DedicatedServer:
                    addebitiServiceType = ServiceType.DedicatedServer;
                    break;
                case MyDatacenterAutoRenewModuleType.Switch:
                    addebitiServiceType = ServiceType.ServerDedicatiSwitch;
                    break;
                case MyDatacenterAutoRenewModuleType.Firewall:
                    addebitiServiceType = ServiceType.ServerDedicatiFirewall;
                    break;
                case MyDatacenterAutoRenewModuleType.CloudBackup:
                    addebitiServiceType = ServiceType.ServerDedicatiCloudBackup;
                    break;
                case MyDatacenterAutoRenewModuleType.BoxStorage:
                    addebitiServiceType = ServiceType.ServerDedicatiBoxStorage;
                    break;
                case MyDatacenterAutoRenewModuleType.Housing:
                    addebitiServiceType = ServiceType.Housing;
                    break;

                default:
                    addebitiServiceType = ServiceType.DedicatedServer;
                    break;
            }
            return addebitiServiceType;
        }

        public static ServiceType GetConnectivityAddebitiServiceType(ConnectivityType connectivityType)
        {
            ServiceType addebitiServiceType;
            switch (connectivityType)
            {
                case ConnectivityType.ADSL:
                    addebitiServiceType = ServiceType.ADSL;
                    break;
                case ConnectivityType.Fiber:
                    addebitiServiceType = ServiceType.Fiber;
                    break;
                default:
                    addebitiServiceType = ServiceType.ADSL;
                    break;
            }
            return addebitiServiceType;
        }
    }
}
