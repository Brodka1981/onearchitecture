using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Operator.Common
{
    public static class ServiceExpiryHelper
    {
        internal static bool CheckIfTodayIsAllowed(string availableDays)
        {
            var today = DateTime.Today.DayOfWeek.ToString().Substring(0, 3);
            int todayInt = (int)Enum.Parse(typeof(WeekDays), today, true);
            bool todayIsAllowed = false;

            var activeDaysList = GetActiveDays(availableDays);
            if (activeDaysList.Count == 2)
            {
                int startDay = (int)activeDaysList.First();
                int endDay = (int)activeDaysList.Last();
                todayIsAllowed = (todayInt >= startDay && todayInt <= endDay);
            }
            else if (activeDaysList.Count == 1)
            {
                todayIsAllowed = (int)activeDaysList.First() == todayInt;
            }

            return todayIsAllowed;
        }

        internal static bool IsSendOnWeekDaysWellFormatted(string sendOnWeekDays)
        {
            return GetActiveDays(sendOnWeekDays).Any();
        }

        private static List<WeekDays> GetActiveDays(string sendOnWeekDays)
        {
            List<WeekDays> activeDayList = new List<WeekDays>();
            try
            {
                if (sendOnWeekDays.Contains('-'))
                {
                    //It is an interval like "MON-FRI" 
                    var days = sendOnWeekDays.Split('-');
                    activeDayList.Add((WeekDays)Enum.Parse(typeof(WeekDays), days[0], true));
                    activeDayList.Add((WeekDays)Enum.Parse(typeof(WeekDays), days[1], true));
                }
                else
                {
                    //Something like "MON" or "FRI"
                    activeDayList.Add((WeekDays)Enum.Parse(typeof(WeekDays), sendOnWeekDays, true));
                }
            }
            catch (Exception)
            {
                return new List<WeekDays>();
            }

            return activeDayList;
        }

        internal static bool CheckIfHoursAreAllowed(string availableHours)
        {

            //I find the starting and ending hour
            var validityTime = GetDateTimeValidity(availableHours);

            return validityTime.Any()
                    && DateTime.Now >= validityTime.First()
                    && DateTime.Now <= validityTime.Last();
        }

        internal static bool IsSendBetweenHoursWellFormatted(string sendBetweenHours)
        {
            bool isWellFormatted = false;

            var validityTime = GetDateTimeValidity(sendBetweenHours);
            isWellFormatted = validityTime.Any() && (validityTime.Last() - validityTime.First()).Hours >= 2;

            return isWellFormatted;
        }

        private static List<DateTime> GetDateTimeValidity(string availableHours)
        {
            List<DateTime> timeValidityList = new List<DateTime>();

            var hours = availableHours.Split('-');
            if (hours.Length != 2)
                return timeValidityList;

            try
            {
                var startingTime = DateTime.ParseExact(hours[0], "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                var endingTime = DateTime.ParseExact(hours[1], "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                // adding values to list only when I'm sure both values are succesfully parsed.
                // This way if parse fails, the function returns an empty list
                timeValidityList.Add(startingTime);
                timeValidityList.Add(endingTime);
            }
            catch (Exception)
            {
                return timeValidityList;
            }

            return timeValidityList;
        }

        private enum WeekDays
        {
            MON = 1,
            TUE = 2,
            WED = 3,
            THU = 4,
            FRI = 5,
            SAT = 6,
            SUN = 7,
        }
    }
}
