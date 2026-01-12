using System;

namespace Aruba
{
    public static class DateHelper
    {
        public static int GetMounthDifference(DateTime startDate, DateTime endDate)
        {
            return (endDate.Month - startDate.Month) + 12 * (endDate.Year - startDate.Year);
        }

        public static int GetMounthDifferenceDefect(DateTime startDate, DateTime endDate)
        {
            var mounth = GetMounthDifference(startDate, endDate);
            var day = endDate.AddMonths(-mounth);

            int endDateDays = DateTime.DaysInMonth(endDate.Year, endDate.Month);
            int daysDifference = DateTime.DaysInMonth(startDate.Year, startDate.Month) - endDateDays;
            if (endDate.Day == endDateDays && daysDifference > 0)
            {
                day = day.AddDays(daysDifference);
            }

            if (day < startDate)
            {
                return mounth - 1;
            }
            else
            {
                return mounth;
            }
        }

    }
}
