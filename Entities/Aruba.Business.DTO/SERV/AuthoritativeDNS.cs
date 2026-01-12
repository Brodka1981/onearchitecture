using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class AuthoritativeDNS
    {

        public AuthoritativeDNS(string name)
        {

            if (IsIPv4Address(name))
            {
                this.IPv4 = name;
            }
            else
            {
                this.Host = name;
            }

        }

        public string IPv4 { get; set; }

        public string Host { get; set; }

        private bool IsIPv4Address(string input)
        {
            try
            {
                IPAddress.Parse(input);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
