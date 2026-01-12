using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class DomainHelper
    {

        public static string GetDomainFromDomainName(string domainName) 
        {
            var domainParts = domainName.Split('.');
            if (domainParts.Length <= 1)
            {
                return domainName;
            }
            return domainParts[domainParts.Length - 2] + "." + domainParts[domainParts.Length - 1];
        }

    }
}
