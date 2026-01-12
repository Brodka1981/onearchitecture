using System;

namespace Aruba.Business.DTO.COMM
{
    public class DayToServiceExpiredAndMailToSend
    {
        public int? DayToServiceExpired { get; set; }
        public int? MailToSendPayOK { get; set; }
        public int? MailToSendPayKO { get; set; }
    }

    public class DaysAndMails
    {
        public System.Collections.Generic.List<DayToServiceExpiredAndMailToSend> DaysToServiceExpiredAndMailsToSend { get; set; }
    }

    public class ServiziAddebitiAutomaticiConfig
    {
        public int IDServizioAddebitoAutomaticoConfig { get; set; }
        public DateTime? LastDateAllCompleteExecution { get; set; }
        public int? DayToRenewOrderPaymentRetry { get; set; }
        public int? PercentageIVA { get; set; }
        public string Software { get; set; }
        public string Description { get; set; }
        public int NumberOfAttemptsToSetTicketFailed { get; set; }
        public DaysAndMails DaysToServiceExpiredAndMailsToSend { get; set; }
    }
}
