using Nager.Date;
using System;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers
{
    public static class ActivationAppointmentDateUtility
    {
        public static bool IsValid(DateTime appointmentDate)
        {
            DateTime appointmentDay = appointmentDate.Date;

            return appointmentDay >= DateTime.Today
                && IsWorkingDay(appointmentDay);
        }

        public static bool CanChange(DateTime appointmentDate)
        {
            DateTime thresholdDate = appointmentDate.Date.AddDays(-1).AddHours(14);

            while (!IsWorkingDay(thresholdDate))
            {
                thresholdDate = thresholdDate.AddDays(-1);
            }

            return DateTime.Now < thresholdDate;
        }

        public static DateTime GetFirstAvailableDate(DateTime startDate, int daysOffset)
        {
            if (daysOffset == 0 && !IsWorkingDay(startDate))
            {
                daysOffset = 1;
            }

            int step = Math.Sign(daysOffset);

            while (daysOffset != 0)
            {
                startDate = startDate.AddDays(step);
                if (IsWorkingDay(startDate))
                {
                    daysOffset -= step;
                }
            }

            return startDate;
        }

        private static bool IsWorkingDay(DateTime date) => date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday && !DateSystem.IsPublicHoliday(date, CountryCode.IT);
    }
}