using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl
{
    public static class DateHelper
    {
        public static int GetMonthDayCount(DateTime startDate, PassiveInvoiceEntryMode mode)
        {
            return (GetEndDate(startDate, mode) - startDate.Date).Days + 1;
        }

        public static int GetYearDayCount(DateTime startDate, PassiveInvoiceEntryMode mode)
        {
            var endDate = startDate;
            for (int i = 0; i < 12; i++)
            {
                endDate = GetEndDate(endDate, mode).AddDays(1);
            }

            return (endDate.Date - startDate.Date).Days;
        }

        /// <summary>
        /// Get end period date based on mode. See remarks for info.
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="mode"></param>
        /// <remarks>
        /// [Mode] -> [StartDate] => [EndDate returned]
        /// Solare -> 2022-10-01 => 2022-10-31
        /// Solare -> 2022-10-15 => 2022-11-14
        /// Solare -> 2022-10-31 => 2022-11-14
        /// Range -> 2022-10-01 => 2022-10-31
        /// Range -> 2022-10-15 => 2022-11-14
        /// Range -> 2022-10-31 => 2022-11-29
        /// </remarks>
        /// <returns>End period date, day included</returns>
        internal static DateTime GetEndDate(DateTime startDate, PassiveInvoiceEntryMode mode)
        {
            var startMonthDays = DateTime.DaysInMonth(startDate.Year, startDate.Month);

            if (mode == PassiveInvoiceEntryMode.Solare)
            {
                return startDate.Date.AddDays(startMonthDays - 1);
            }
            else
            {
                return startDate.Date.AddMonths(1).AddDays(-1);
            }
        }
    }
}
