using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    internal static class WebServiceUtils
    {

        private static IEnumerable<KeyValuePair<string, string>> ExtractPropertyValues(
            object obj, 
            bool encode = true, 
            string dateTimeFormat = "o")
        {
            Func<object, PropertyInfo, string> valueOf = (o, p) =>
            {
                var value = p.GetValue(o, null) ?? "";
                var valueType = value.GetType();
                string valueStr = "";

                if(valueType == typeof(DateTime))
                {
                    var dateTime = (DateTime)value;
                    valueStr = dateTime.ToString(dateTimeFormat);
                }
                else if(valueType == typeof(DateTime?))
                {
                    var maybeDateTime = (DateTime?)value;
                    valueStr = maybeDateTime.HasValue ? maybeDateTime.Value.ToString(dateTimeFormat) : "null";
                }
                else if(valueType == typeof(bool))
                {
                    var @bool = (bool)value;
                    valueStr = @bool ? "true" : "false";
                }
                else
                {
                    valueStr = Convert.ToString(value, CultureInfo.InvariantCulture);
                }
                return valueStr;
            };

            Func<object, PropertyInfo, string> encodedValueOf = (o, p) =>
            {
                return WebUtility.UrlEncode(valueOf(o, p));
            };

            var properties = from prop in obj.GetType().GetProperties()
                             let name = prop.Name
                             where prop.GetValue(obj, null) != null
                             let str = encode ? encodedValueOf(obj, prop) : valueOf(obj, prop)
                             select new KeyValuePair<string, string>(name, str);
            return properties.ToArray();
        }


        public static string ConvertToQueryString(object obj)
        {
            var properties = ExtractPropertyValues(obj);
            return string.Join("&", properties.Select(kvp => kvp.Key + "=" + kvp.Value).ToArray());
        }

        public static IEnumerable<KeyValuePair<string, string>> ConvertToNameValueCollection(
            object obj, 
            bool encode = false, 
            string dateTimeFormat = "o")
        {
            return ExtractPropertyValues(obj, encode, dateTimeFormat);
        }

    }
}
