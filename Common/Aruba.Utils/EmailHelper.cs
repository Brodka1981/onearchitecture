using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class EmailHelper
    {
        public static string ObfuscateEmail(string clearEmail)
        {
            if (String.IsNullOrWhiteSpace(clearEmail))
            {
                return String.Empty;
            }

            if (!clearEmail.Contains("@"))
            {
                throw new ArgumentException("Invalid email address");
            }

            var splitByAt = clearEmail.Split('@');
            var beforeAt = splitByAt[0];
            var afterAt = splitByAt[1];
            var login = new String(beforeAt.Select((c, i) => i > 0 ? '*' : c).ToArray());

            var indexOfDot = afterAt.IndexOf('.');
            var secondLevelDomain = afterAt.Substring(0, indexOfDot);
            var secondLevelDomainMasked = new String(secondLevelDomain.Select((c, i) => i > 0 && i < secondLevelDomain.Length - 1 ? '*' : c).ToArray());

            var topLevelDomain = afterAt.Substring(indexOfDot + 1, afterAt.Length - indexOfDot - 1);

            return new StringBuilder()
                .Append(login)
                .Append("@")
                .Append(secondLevelDomainMasked)
                .Append(".")
                .Append(topLevelDomain)
                .ToString();
        }
    }
}
