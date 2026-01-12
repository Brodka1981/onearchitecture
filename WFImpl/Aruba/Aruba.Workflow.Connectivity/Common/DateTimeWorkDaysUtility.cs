using Nager.Date;
using System;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class DateTimeWorkDaysUtility
    {
        public static DateTime AddWorkDays(this DateTime startDate, int days)
        {
            if (days == 0 && !IsWorkDay(startDate))
            {
                days = 1;
            }

            int step = Math.Sign(days);

            while (days != 0)
            {
                startDate = startDate.AddDays(step);
                if (IsWorkDay(startDate))
                {
                    days -= step;
                }
            }

            return startDate;
        }

        public static int GetWorkDaysBetween(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                return -GetWorkDaysBetween(endDate, startDate);
            }

            startDate = startDate.Date;
            endDate = endDate.Date;

            var totalWorkDays = 0;

            while (startDate < endDate)
            {
                if (startDate.IsWorkDay())
                {
                    totalWorkDays++;
                }

                startDate = startDate.AddDays(1);
            }

            return totalWorkDays;
        }

        public static bool IsWorkDay(this DateTime date) => date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday && !DateSystem.IsPublicHoliday(date, CountryCode.IT);
    }
}