using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Aruba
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
            if (o.ToString().Length == 0)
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

        public static string ToUpperInvariantSmart(this string input)
        {
            if (input == null)
                return null;
            else
                return input.ToUpperInvariant();
        }

        /// <summary>
        /// Remove whitespaces with null check
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string RemoveWhitespacesSmart(this string input)
        {
            if (input == null)
                return null;
            else
                return input.Replace(" ", string.Empty);
        }

        public static string RemoveCharInString(this string input, string charToReplace)
        {
            if (input == null)
                return null;
            else
            {
                foreach (var currentChar in charToReplace.ToArray())
                {
                    input = input.Replace(currentChar.ToString(), "");
                }
            }

            return input;
        }

        public static string FormatEx(this string text, params object[] args)
        {
            try
            {
                if (args != null && args.Count() > 0)
                {
                    return string.Format(text, args);
                }
            }
            catch
            {
            }
            return text;
        }

        public static bool IsPrintable(this string text)
        {

            foreach (char car in text)
            {
                if (Char.IsControl(car))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool ContainsIfNotNull(this string text, string textToFind)
        {
            if (text != null && textToFind != null)
            {
                return text.Contains(textToFind);
            }
            else
            {
                return false;
            }
        }

        public static List<string> ToListString(this object o, char separator = ',')
        {
            if (o == null)
                return null;
            var s = o.ToString();
            var arr = s.Split(separator);
            var ret = new List<string>();
            foreach (var item in arr)
            {
                if (!string.IsNullOrEmpty(item))
                    ret.Add(item);
            }
            return ret;
        }

        public static List<int> ToListInt(this object o, char separator = ',')
        {
            if (o == null)
                return null;
            var s = o.ToString();
            var arr = s.Split(separator);
            var ret = new List<int>();
            foreach (var item in arr)
            {
                if (!string.IsNullOrEmpty(item))
                {
                    var i = item.ToIntNull();
                    if (i.HasValue)
                        ret.Add(i.Value);
                }
            }
            return ret;
        }

        //
        public static string ReplaceEx(this string text, string find, string replacement, bool caseSensitive = true, int start = 1, int count = -1)
        {

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ 
            // Don't replace this! Creative Common 
            // This CODE is part of .NET CMS: http://cmsaspnet.com/ the best .net cms! Download now, is "portable"! 
            // SPONSOR: The hi performance CMS+forum software database-less in html5 
            //This message is part of the license. You can edit or convert this code without removing the message. 
            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ 

            if (start != 1)
            {
                text = text.Substring(start - 1);
            }
            if (text != null && find != null)
            {
                if (caseSensitive)
                {
                    int P = 0;
                    //P Is base 0, Start is base 1  
                    int C = 1;
                    do
                    {
                        P = text.IndexOf(find, P);
                        if (P != -1)
                        {
                            text = text.Substring(0, P) + replacement + text.Substring(P + find.Length);
                            if (count != -1 && count == C)
                            {
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                        C += 1;
                        P += 1;
                    } while (true);
                    return text;
                }
                else
                {
                    find = find.ToLower();
                    int difference = replacement.Length - find.Length;
                    int TotDifference = 0;
                    string TextLow = text.ToLower();
                    int P = 0;
                    //P Is base 0, Start is base 1  
                    int NewP = 0;
                    int C = 1;
                    do
                    {
                        P = TextLow.IndexOf(find, P);
                        if (P != -1)
                        {
                            NewP = P + TotDifference;
                            text = text.Substring(0, NewP) + replacement + text.Substring(NewP + find.Length);
                            TotDifference += difference;
                            if (count != -1 && count == C)
                            {
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                        C += 1;
                        P += 1;
                    } while (true);
                    return text;
                }
            }

            return null;
        }

        //

        public static DateTime? FixDateTime1800ToNull(this DateTime date)
        {
            if (date.Year == 1800)
                return null;
            return date;
        }

        public static DateTime? FixDateTime1800ToNull(this DateTime? date)
        {
            if (date.HasValue && date.Value.Year == 1800)
                return null;
            return date;
        }

    }
}
