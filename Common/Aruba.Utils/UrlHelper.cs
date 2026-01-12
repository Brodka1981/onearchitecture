using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class UrlHelper
    {
        public static Dictionary<string, string> GetParametersFronQuerystring(string querystring)
        {
            var result = new Dictionary<string, string>();
            var args = querystring.Split('&');
            foreach (var arg in args)
            {
                var values = arg.Split('=');
                result.Add(values[0], values[1]);
            }
            return result;
        }
    }
}
