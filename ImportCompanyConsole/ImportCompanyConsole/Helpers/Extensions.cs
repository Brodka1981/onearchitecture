using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.Helpers
{
    public static class Extensions
    {
        public static string ToSqlSafe(this string value)
        {
            return value.Replace("'", "''");
        }

        public static string IsNull(this string value)
        {
            return value ?? string.Empty;
        }

        public static string ToSqlFormat(this DateTime? value)
        {
            return value == null ? "NULL" : ToSqlFormat(value.Value);
        }

        public static string ToSqlFormat(this DateTime value)
        {
            return value.ToString("yyyyMMdd HH:mm:ss").Replace(".", ":");
        }

        public static string Surround(this string value, string surroundText)
        {
            return string.Format("{0}{1}{0}", surroundText, value);
        }

        public static string Apici(this string value, bool sqlSafe = false)
        {
            if (sqlSafe)
                return value.ToSqlSafe().Surround("'");
            else
                return value.Surround("'");
        }

        public static string ToJsSafe(this string value)
        {
            return value.Replace("'", "\'");
        }

        public static string ToCsv<T>(this List<T> value)
        {
            return String.Join(",", value.Select(x => x.ToString()).ToArray());
        }

        public static string ToCsv<T>(this List<T> value, string separator)
        {
            return String.Join(separator, value.Select(x => x.ToString()).ToArray());
        }

        public static int ToSqlFormat(this bool value)
        {
            return value ? 1 : 0;
        }

        public static string ToSqlFormat(this double value)
        {
            return value.ToString().Replace(",", ".");
        }

        public static string ToSqlFormat(this decimal value)
        {
            return value.ToString().Replace(",", ".");
        }

        public static string ToStringFromArray(this string[] value)
        {
            if (value == null)
            {
                return String.Empty;
            }

            var sb = new StringBuilder();

            for (int i = 0; i < value.Length; i++)
            {
                sb.Append(value[i]);

                if (i != value.Length - 1)
                {
                    sb.Append("#");
                }
            }

            return sb.ToString();
        }


        public static string AddPrefissoTelefonico(string prefix, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return string.Format("{0}{1}", prefix, value);
            }
            else return string.Empty;

        }

        public static string RemovePrefissoTelefonico(string prefix, string value)
        {

            return string.IsNullOrEmpty(value) ? "" : value.Replace(prefix + ".", "").Replace(prefix, "");
        }

        public static string RemoveDecimalEqualToZero(this string value)
        {
            if ((value.Contains(",00")) || (value.Contains(".00")))
            {
                var index = value.IndexOf(',');
                return value.Remove(index);
            }

            return value;
        }
    }
}
