using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class SetLineActivationParameter
    {
        public int ServiceId { get; set; }

        public DateTime ActivationLineDay { get; set; }

        public ConnectivityTimeSlotAppointment ActivationTimeSlotAppointment { get; set; }
    }
}
