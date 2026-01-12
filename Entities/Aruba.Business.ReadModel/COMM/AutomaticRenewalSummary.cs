using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class AutomaticRenewalSummary
    {
        public bool Exists { get; set; }
        public int? Company { get; set; }
        public ProductFamilyCodes ProductFamily { get; set; }
        public ServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public int Quantity { get; set; }
        public DeviceType DeviceType { get; set; }
        public int DeviceId { get; set; }
        public bool Enable { get; set; }
        public string UserLogin { get; set; }
        public AutomaticRenewalUserType UserType { get; set; }
        public bool SkipNotifyMail { get; set; }
        public string AddressIp { get; set; }

        public DateTime CreationDate { get; set; }
        public Nullable<DateTime> AutomaticRenewDate { get; set; }
        public Nullable<DateTime> LastEnabledOrDisabledDate { get; set; }
        public Nullable<DateTime> LastPayDate { get; set; }
        public bool Blocked { get; set; }
        public AutomaticRenewalTicket Ticket { get; set; }
    }

    public class AutomaticRenewalTicket
    {
        public int IDServizioAddebitoAutomaticoTicket { get; set; }
        public int IDServizioAddebitoAutomatico { get; set; }
        public string TicketStatus { get; set; }
        public string RenewOrderAndPayQueueStatus { get; set; }
        public string RenewOrderAndPayQueueMessage { get; set; }
        public Nullable<DateTime> LastRenewedDate { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime EditDate { get; set; }
        public Nullable<DateTime> NextDateToRenewRetry { get; set; }
        public int AttemptsToAutoRenew { get; set; }
        public bool PaidSuccess { get; set; }
        public string SetAutoPayCBAMessage { get; set; }
        public Nullable<int> MailToSendPayOK { get; set; }
        public Nullable<int> MailToSendPayKO { get; set; }
    }
}