using System;

namespace Aruba.Business.DTO
{
    public class OFDeliveryRescheduleNotice
    {
        public string OperatorCode { get; set; }
        public string OrderCodeOLO { get; set; }
        public string OrderCodeOF { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NotificationId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string CustomerSecondaryPhoneNumber { get; set; }
        public DateTime NewActivationAppointmentDay { get; set; }
        public DateTime? NewActivationAppointmentTime { get; set; }
        public string RescheduleReasonCode { get; set; }
        public string RescheduleReasonMessage { get; set; }
        public string Note { get; set; }
    }
}