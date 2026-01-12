using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aruba.WebApi.ESecurity.Controllers.Order
{
    public static class DateTimeHelper
   {
        public static int MonthDifference(this DateTime lValue, DateTime rValue)
        {
            return ((lValue.Year - rValue.Year) * 12) + lValue.Month - rValue.Month;
        }

        /// <summary>
        /// Get the count number of month starting from 00/00/0000 to the value of date
        /// </summary>
        public static int InMonth(this DateTime value)
        {
            return (value.Year * 12) + value.Month;
        }
    }
}