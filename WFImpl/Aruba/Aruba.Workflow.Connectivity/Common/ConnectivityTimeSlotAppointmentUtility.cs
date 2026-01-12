using System;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class ConnectivityTimeSlotAppointmentUtility
    {
        public static DateTime ToDate(this ConnectivityTimeSlotAppointment timeSlot, DateTime day)
        {
            DateTime date;

            switch (timeSlot)
            {
                case ConnectivityTimeSlotAppointment.From7To10:
                    date = day.Date.AddHours(7);
                    break;
                case ConnectivityTimeSlotAppointment.From10To13:
                    date = day.Date.AddHours(10);
                    break;
                case ConnectivityTimeSlotAppointment.From13To16:
                    date = day.Date.AddHours(13);
                    break;
                case ConnectivityTimeSlotAppointment.From16To19:
                    date = day.Date.AddHours(16);
                    break;
                default:
                    throw new ArgumentException("Unsupported time slot");
            }

            return date;
        }

        public static ConnectivityTimeSlotAppointment ToTimeSlotAppointment(this DateTime date)
        {
            if (date.Hour < 10)
            {
                return ConnectivityTimeSlotAppointment.From7To10;
            }
            else if (date.Hour >= 10 && date.Hour < 13)
            {
                return ConnectivityTimeSlotAppointment.From10To13;
            }
            else if (date.Hour >= 13 && date.Hour < 16)
            {
                return ConnectivityTimeSlotAppointment.From13To16;
            }
            else
            {
                return ConnectivityTimeSlotAppointment.From16To19;
            }
        }

        public static string ToDescription(this ConnectivityTimeSlotAppointment timeSlot)
        {
            switch (timeSlot)
            {
                case ConnectivityTimeSlotAppointment.From7To10:
                    return "7:00 - 10:00";

                case ConnectivityTimeSlotAppointment.From10To13:
                    return "10:00 - 13:00";

                case ConnectivityTimeSlotAppointment.From13To16:
                    return "13:00 - 16:00";

                case ConnectivityTimeSlotAppointment.From16To19:
                    return "16:00 - 19:00";

                default:
                    throw new ArgumentException("Unsupported time slot");
            }
        }
    }
}