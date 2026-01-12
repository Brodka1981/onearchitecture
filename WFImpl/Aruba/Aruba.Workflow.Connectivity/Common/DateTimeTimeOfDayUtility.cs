using System;
using System.Globalization;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class DateTimeTimeOfDayUtility
    {
        public static TimeSpan? TryParseTimeOfDay(string time)
        {
            TimeSpan result;
            if (TimeSpan.TryParse(time, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            return null;
        }
    }
}