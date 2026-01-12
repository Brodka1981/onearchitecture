using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAParser;

namespace Aruba
{
    public static class UserAgentHelper
    {
        public static string GetDeviceName(string userAgent)
        {
            try
            {
                string uaString = userAgent;
                var uaParser = Parser.GetDefault();
                ClientInfo c = uaParser.Parse(userAgent);
                return c.ToString();
            }
            catch
            {
                return userAgent;
            }            
        }
    }
}
