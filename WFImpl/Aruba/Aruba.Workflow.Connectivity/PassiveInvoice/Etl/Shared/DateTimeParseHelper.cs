using System;
using System.Globalization;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public static class DateTimeParseHelper
    {
        public static DateTime? ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style)
        {
            if (string.IsNullOrEmpty(s))
                return null;

            return DateTime.ParseExact(s, format, provider, style);
        }

        public static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime? result)
        {
            if (string.IsNullOrEmpty(s))
            {
                result = null;
                return true;
            }

            DateTime tmp;
            var parseResult = DateTime.TryParseExact(s, format, provider, style, out tmp);

            result = tmp;
            return parseResult;
        }

    }
}
