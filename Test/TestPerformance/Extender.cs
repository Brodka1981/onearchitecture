using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPerformance
{
    public static class Extender
    {
        public static string ToStringEx(this object o, string def = "")
        {
            if (o == null)
                return def;
            return o.ToString();
        }

        public static bool ToBool(this object o, bool def = false)
        {
            if (o == null)
                return def;
            if (o is bool || o is bool?)
                return (bool)o;
            var s = o.ToString();
            if (s == "1" || s.ToLower() == "true")
                return true;
            return false;
        }

        public static bool? ToBoolNull(this object o, bool? def = null)
        {
            if (o == null)
                return def;
            if (o is bool || o is bool?)
                return (bool?)o;
            var s = o.ToString();
            if (s == "1" || s.ToLower() == "true")
                return true;
            return false;
        }

        public static int ToInt(this object o, int def = 0)
        {
            if (o == null)
                return def;
            if (o is int || o is int?)
                return (int)o;
            int i;
            if (Int32.TryParse(o.ToString(), out i))
                return i;
            return def;
        }

        public static int? ToIntNull(this object o, int? def = null)
        {
            if (o == null)
                return def;
            if (o is int || o is int?)
                return (int?)o;
            int i;
            if (Int32.TryParse(o.ToString(), out i))
                return i;
            return def;
        }

        public static decimal ToDecimal(this object o, decimal def = 0)
        {
            if (o == null)
                return def;
            if (o is decimal || o is decimal?)
                return (decimal)o;
            decimal d;
            if (decimal.TryParse(o.ToString(), NumberStyles.Any, new CultureInfo("en-US"), out d))
                return d;
            return def;
        }

        public static decimal? ToDecimalNull(this object o, decimal? def = null)
        {
            if (o == null)
                return def;
            if (o is decimal || o is decimal?)
                return (decimal?)o;
            decimal d;
            if (decimal.TryParse(o.ToString(), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;

            return def;
        }

        public static double ToDouble(this object o, double def = 0)
        {
            if (o == null)
                return def;
            if (o is double || o is double?)
                return (double)o;
            double d;
            if (double.TryParse(o.ToString(), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;

            return def;
        }

        public static double? ToDoubleNull(this object o, double? def = null)
        {
            if (o == null)
                return def;
            if (o is double || o is double?)
                return (double?)o;
            double d;
            if (double.TryParse(o.ToString(), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;

            return def;
        }

        public static DateTime ToDateTime(this object o, DateTime def = default(DateTime))
        {
            if (o == null)
                return def;
            if (o is DateTime || o is DateTime?)
                return (DateTime)o;
            DateTime d;
            if (DateTime.TryParse(o.ToString(), out d))
                return d;
            return def;
        }

        public static DateTime? ToDateTimeNull(this object o, DateTime? def = null)
        {
            if (o == null)
                return def;
            if (o is DateTime || o is DateTime?)
                return (DateTime?)o;
            DateTime d;
            if (DateTime.TryParse(o.ToString(), out d))
                return d;
            return def;
        }
    }
}
