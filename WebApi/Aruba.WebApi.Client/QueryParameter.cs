using System;
using System.Globalization;
using System.Web;

namespace Aruba.WebApi.Client
{
    public class QueryParameter
    {
        public string Name { get; private set; }
        public object Parameter { get; set; }

        public QueryParameter(string key, object value)
        {
            Name = key;
            Parameter = value;
        }

        public string FormatParameter(object value)
        {
            if (value == null)
                return "";

            if (value.GetType() == typeof(double))
            {
                return ((double)value).ToString(CultureInfo.InvariantCulture);
            }
            else if (value.GetType() == typeof(DateTime))
            {
                return ((DateTime)value).ToString(CultureInfo.InvariantCulture);
            }
            return value.ToString();
        }

        public string GetEncodedParameter()
        {
            return HttpUtility.UrlEncode(FormatParameter(Parameter));
        }

        public override string ToString()
        {
            return Name + "=" + GetEncodedParameter();
        }
    }
}
