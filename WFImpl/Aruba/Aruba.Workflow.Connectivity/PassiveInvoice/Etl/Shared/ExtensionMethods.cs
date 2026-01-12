using System;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public static class ExtensionMethods
    {
        public static bool IsBetween(this DateTime source, DateTime begin, DateTime end, bool included)
        {
            return IsBetween(source, begin, end, included, included);
        }

        public static bool IsBetween(this DateTime source, DateTime begin, DateTime end, bool isBeginIncluded, bool isEndIncluded)
        {
            var beginResult = isBeginIncluded ? source >= begin : source > begin;
            var endResult = isEndIncluded ? source <= end : source < end;

            return beginResult && endResult;
        }
    }
}
