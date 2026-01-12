using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.TECHNORAIL
{
    public class ServizioAddebitoAutomaticoTicket
    {
        public int IDServizioAddebitoAutomaticoTicket { get; set; }
        public int IDServizioAddebitoAutomatico { get; set; }
        public string RenewOrderAndPayQueueStatus { get; set; }
        public string RenewOrderAndPayQueueMessage { get; set; }
        public string TicketStatus { get; set; }
        public bool PaidSuccess { get; set; }
        public string SetAutoPayCBAMessage { get; set; }
        public DateTime? NextDateToRenewRetry { get; set; }
        public DateTime? LastRenewedDate { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime EditDate { get; set; }
        public int AttemptsToAutoRenew { get; set; }
        public int? MailToSendPayOK { get; set; }
        public int? MailToSendPayKO { get; set; }

        public override string ToString()
        {
            string toReturn = string.Concat("IDServizioAddebitoAutomaticoTicket:", this.IDServizioAddebitoAutomaticoTicket,
                "; IDServizioAddebitoAutomatico:", this.IDServizioAddebitoAutomatico,
                "; RenewOrderAndPayQueueStatus:", this.RenewOrderAndPayQueueStatus ?? string.Empty,
                "; RenewOrderAndPayQueueMessage:", this.RenewOrderAndPayQueueMessage ?? string.Empty,
                "; TicketStatus:", this.TicketStatus ?? string.Empty,
                "; PaidSuccess:", this.PaidSuccess,
                "; SetAutoPayCBAMessage:", this.SetAutoPayCBAMessage ?? string.Empty,
                "; NextDateToRenewRetry:", this.NextDateToRenewRetry.HasValue ? this.NextDateToRenewRetry.Value.ToString() : "-",
                "; LastRenewedDate:", this.LastRenewedDate.HasValue ? this.LastRenewedDate.Value.ToString() : "-",
                "; CreationDate:", this.CreationDate,
                "; EditDate:", this.EditDate,
                "; AttemptsToAutoRenew:", this.AttemptsToAutoRenew,
                "; MailToSendPayOK:", this.MailToSendPayOK.HasValue ? this.MailToSendPayOK.Value : -1,
                "; MailToSendPayKO:", this.MailToSendPayKO.HasValue ? this.MailToSendPayKO.Value : -1);
            return toReturn;
        }
    }
}
