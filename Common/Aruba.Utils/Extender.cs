using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Aruba
{
    public static class Extender
    {
        /// <summary>
        /// To String and default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static string ToStringEx(this object o, string def = "")
        {
            if (o == null)
                return def;
            return o.ToString();
        }

        /// <summary>
        /// To Bool with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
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

        ///// <summary>
        ///// To Bool with default value if null, Method introduced to disambiguate the homonymous method present in Aruba.WebApi.ClientLegacy
        ///// </summary>
        ///// <param name="o"></param>
        ///// <param name="def"></param>
        ///// <returns></returns>
        //public static bool ToBool2(this object o, bool def = false)
        //{
        //    return ToBool2(o, def);
        //}

        /// <summary>
        /// To Bool with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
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

        /// <summary>
        /// To Int with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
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

        /// <summary>
        /// To Int? with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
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

        /// <summary>
        /// To Decimal with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static decimal ToDecimal(this object o, decimal def = 0)
        {
            if (o == null)
                return def;
            if (o is decimal || o is decimal?)
                return (decimal)o;
            decimal d;
            if (decimal.TryParse(o.ToString().Replace(',', '.'), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;
            return def;
        }

        /// <summary>
        /// To Decimal? with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static decimal? ToDecimalNull(this object o, decimal? def = null)
        {
            if (o == null)
                return def;
            if (o is decimal || o is decimal?)
                return (decimal?)o;
            decimal d;
            if (decimal.TryParse(o.ToString().Replace(',', '.'), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;

            return def;
        }

        /// <summary>
        /// To Double with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static double ToDouble(this object o, double def = 0)
        {
            if (o == null)
                return def;
            if (o is double || o is double?)
                return (double)o;
            double d;
            if (double.TryParse(o.ToString().Replace(',', '.'), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;

            return def;
        }

        /// <summary>
        /// To Double? with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static double? ToDoubleNull(this object o, double? def = null)
        {
            if (o == null)
                return def;
            if (o is double || o is double?)
                return (double?)o;
            double d;
            if (double.TryParse(o.ToString().Replace(',', '.'), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;

            return def;
        }

        /// <summary>
        /// To DateTime with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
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

        /// <summary>
        /// To DateTime? with default value if null
        /// </summary>
        /// <param name="o"></param>
        /// <param name="def"></param>
        /// <returns></returns>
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

        /// <summary>
        /// String ToUpperInvariant with null check
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Trim leading and traling characters after null check
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string TrimSmart(this string input, params char[] trimChars)
        {
            if (input == null)
                return null;
            else
                return input.Trim(trimChars);
        }

        /// <summary>
        /// Replace double whitespaces with single ones
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string ReplaceDoubleSpaces(this string s)
        {
            if (s == null)
                return s;
            while (s.IndexOf("  ") != -1)
            {
                s = s.Replace("  ", " ");
            }
            return s;
        }

        /// <summary>
        /// Remove specified char from string
        /// </summary>
        /// <param name="input"></param>
        /// <param name="charToReplace"></param>
        /// <returns></returns>
        public static string RemoveCharInString(this string input, string charToReplace)
        {
            if (input == null)
                return null;
            else
            {
                foreach (var currentChar in charToReplace.ToArray())
                {
                    input = input.Replace(currentChar.ToString(), string.Empty);
                }
            }
            
            return input;
        }

        /// <summary>
        /// Secure format text with specified parameters
        /// </summary>
        /// <param name="text"></param>
        /// <param name="args"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Check if string is printable
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Secure Contains
        /// </summary>
        /// <param name="text"></param>
        /// <param name="textToFind"></param>
        /// <returns></returns>
        public static bool ContainsIfNotNull(this string text,string textToFind)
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

        /// <summary>
        /// Secure Contains, case insensitive
        /// </summary>
        /// <param name="text">string in which find the content</param>
        /// <param name="textToFind">string to find</param>
        /// <returns>bool</returns>
        public static bool ContainsInsensitive(this string text, string textToFind)
        {
            if (text != null && textToFind != null)
            {
                return text.IndexOf(textToFind, 0, StringComparison.InvariantCultureIgnoreCase) != -1;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Object to string List
        /// </summary>
        /// <param name="o"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Object to int List
        /// </summary>
        /// <param name="o"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Is Odd number
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static bool IsOdd(this int val)
        {
            return val % 2 != 0;
        }

        /// <summary>
        /// Is Even number
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static bool IsEven(this int val)
        {
            return val % 2 == 0;
        }

        /// <summary>
        /// Convert a string from UTF-8 encoding to ASCII
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static string ToASCIIFromUTF8(this string val)
        {
            if (val == null)
                return null;

            var bytes = System.Text.Encoding.UTF8.GetBytes(val);
            var result = System.Text.Encoding.ASCII.GetString(bytes);
            return result;
        }

        /// <summary>
        /// Convert a string from ASCII encoding to UTF-8
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static string ToUTF8FromASCII(this string val)
        {
            if (val == null)
                return null;

            var bytes = System.Text.Encoding.ASCII.GetBytes(val);
            var result = System.Text.Encoding.UTF8.GetString(bytes);
            return result;
        }

        /// <summary>
        /// Remove auxiliary marks from string (BOM, LTR, etc..)
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static string RemoveStringMarks(this string val)
        {
            if (val == null)
                return null;

            var ascii = ToASCIIFromUTF8(val);
            ascii = ascii.Replace("?", string.Empty);
            return ascii;
        }

        /// <summary>
        /// Secure replace
        /// </summary>
        /// <param name="text"></param>
        /// <param name="find"></param>
        /// <param name="replacement"></param>
        /// <param name="caseSensitive"></param>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Fix specified DateTime To Null if it is 1800
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime? FixDateTime1800ToNull(this DateTime date)
        {
            if (date.Year == 1800)
                return null;
            return date;
        }

        /// <summary>
        /// Fix specified Nullable<DateTime> To Null if it is 1800</DateTime>
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime? FixDateTime1800ToNull(this DateTime? date)
        {
            if (date.HasValue && date.Value.Year == 1800)
                return null;
            return date;
        }

        public static string GetValueString(this List<KeyValuePair<string, string>> values, string key, string def = "")
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToStringEx(def);
        }

        public static List<string> GetValueListString(this List<KeyValuePair<string, string>> values, string key, char separator = ',')
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToListString(separator);
        }

        public static int GetValueInt(this List<KeyValuePair<string, string>> values, string key, int def = 0)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToInt(def);
        }

        public static int? GetValueIntNull(this List<KeyValuePair<string, string>> values, string key, int? def = null)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToIntNull(def);
        }

        public static List<int> GetValueListInt(this List<KeyValuePair<string, string>> values, string key, char separator = ',')
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToListInt();
        }

        public static decimal GetValueDecimal(this List<KeyValuePair<string, string>> values, string key, decimal def = 0)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToDecimal(def);
        }

        public static decimal? GetValueDecimalNull(this List<KeyValuePair<string, string>> values, string key, decimal? def = null)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToDecimalNull(def);
        }

        public static DateTime GetValueDateTime(this List<KeyValuePair<string, string>> values, string key, DateTime def = default(DateTime))
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToDateTime(def);
        }

        public static DateTime? GetValueDateTimeNull(this List<KeyValuePair<string, string>> values, string key, DateTime? def = null)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToDateTimeNull(def);
        }

        public static bool GetValueBool(this List<KeyValuePair<string, string>> values, string key, bool def = false)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToBool(def);
        }

        public static bool? GetValueBoolNull(this List<KeyValuePair<string, string>> values, string key, bool? def = null)
        {
            var value = values.Where(X => X.Key == key).Select(X => X.Value).FirstOrDefault();
            return value.ToBoolNull(def);
        }       

        public static IOrderedQueryable<T> OrderBy<T>(this IQueryable<T> source, string property, string sortOrder)
        {
            if (sortOrder.ToUpper() == "DESC")
                return ApplyOrder<T>(source, property, "OrderByDescending");
            else
                return ApplyOrder<T>(source, property, "OrderBy");
        }

        public static string Nullify(this string val)
        {
            if (string.IsNullOrWhiteSpace(val))
                return null;

            return val;
        }

        /// <summary>
        /// Returns a string array that contains the substrings in this instance that are delimited by elements of a specified Unicode character array. Return empty list if input value is null or empty
        /// </summary>
        /// <param name="val">string to split</param>
        /// <param name="separators"></param>
        /// <returns></returns>
        public static IEnumerable<string> SplitEx(this string val, params char[] separators)
        {
            if (string.IsNullOrEmpty(val))
            {
                return new string[0];
            }
            else
            {
                return val.Split(separators);
            }
        }

        private static IOrderedQueryable<T> ApplyOrder<T>(IQueryable<T> source, string property, string methodName)
        {
            string[] props = property.Split('.');
            Type type = typeof(T);
            ParameterExpression arg = Expression.Parameter(type, "x");
            Expression expr = arg;
            foreach (string prop in props)
            {
                PropertyInfo pi = type.GetProperty(prop, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (pi == null)
                {
                    pi = type.GetProperties().Where(p => p.GetCustomAttributes(typeof(SortAttribute), true)
                                                        .Where(ca => (((SortAttribute)ca).Name == prop))
                                                        .Any())
                                                        .FirstOrDefault();
                }
                expr = Expression.Property(expr, pi);
                type = pi.PropertyType;
            }
            Type delegateType = typeof(Func<,>).MakeGenericType(typeof(T), type);
            LambdaExpression lambda = Expression.Lambda(delegateType, expr, arg);

            object result = typeof(Queryable).GetMethods().Single(
                    method => method.Name == methodName
                            && method.IsGenericMethodDefinition
                            && method.GetGenericArguments().Length == 2
                            && method.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(T), type)
                    .Invoke(null, new object[] { source, lambda });
            return (IOrderedQueryable<T>)result;
        }

        public static List<T> OrderByAndSort<T>(this List<T> input, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            IQueryable<T> query = input.AsQueryable();

            if (sortBy != null && sortMode != null)
                query = query.OrderBy(sortBy, sortMode);

            if (currentPage != null && pageSize != null)
                query = query.Skip((currentPage.Value - 1) * pageSize.Value)
                             .Take(pageSize.Value);

            return query.ToList();
        }

        /// <summary>
        /// Splits the source enumerable in batches of <paramref name="groupLength"/> size.
        /// </summary>
        /// <param name="src">The source enumerable.</param>
        /// <param name="groupLength">The max length of each group.</param>
        public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> src, int groupLength)
        {
            var groups = src
                        .Select((x, index) => new { x, index })
                        .GroupBy(x => x.index / groupLength, y => y.x);
            foreach (var batch in groups)
            {
                yield return batch;
            }
        }

        public static string XmlSerializeObject(this object o)
        {
            var serializedString = string.Empty;
            try
            {
                using (var sw = new System.IO.StringWriter())
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(o.GetType());
                    serializer.Serialize(sw, o);
                    serializedString = sw.ToString().Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", string.Empty);
                }
            }
            catch (Exception ex)
            {
                serializedString = $"Cannot serialize object: {ex}";
            }
            return serializedString;
        }

        public static string RemoveIllegalChars(this string input, string allowedChars = "a-zA-Z0-9.")
        {
            if (null == input) return null;
            var chars = input
                .Trim()
                .Normalize(System.Text.NormalizationForm.FormD)
                .ToCharArray()
                .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                .ToArray();

            input = new string(chars).Normalize(System.Text.NormalizationForm.FormC);

            string regexSearch = allowedChars;
            Regex r = new Regex(string.Format("[^{0}]", Regex.Escape(regexSearch)));
            input = r.Replace(input, "_");
            return String.Join("_", input.Split(new char[] { '_' }
                , StringSplitOptions.RemoveEmptyEntries)); // remove duplicate underscores
        }

        public static bool Equals_IgnoreCase(string dossierStatus, string statusToCompare)
        {
            return string.Equals(dossierStatus, statusToCompare, StringComparison.OrdinalIgnoreCase);
        }
    }
}
