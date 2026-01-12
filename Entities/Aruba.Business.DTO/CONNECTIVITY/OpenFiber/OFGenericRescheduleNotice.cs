using System;

namespace Aruba.Business.DTO
{
    public class OFGenericRescheduleNotice
    {
        public object FullNotice { get; set; }
        public bool IsMigrationNotice { get; set; }


        public string OrderCodeOLO { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NotificationId { get; set; }
        public DateTime NewActivationAppointmentDay { get; set; }
        public DateTime? NewActivationAppointmentTime { get; set; }
        public string RescheduleReasonCode { get; set; }
        public string RescheduleReasonMessage { get; set; }
    }
}