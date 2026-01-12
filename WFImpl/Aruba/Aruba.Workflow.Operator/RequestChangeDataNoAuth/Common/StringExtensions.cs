using System.Net;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common
{
    public static class StringExtensions
    {
        public static bool Is_Valid_IP_Format(this string ipAddress)
        {
            bool isValid = true;
            if (!string.IsNullOrEmpty(ipAddress))
            {
                int dotCount = Regex.Matches(ipAddress, @"\.").Count;
                int colonCount = Regex.Matches(ipAddress, @"\:").Count;
                if (dotCount == 0 && colonCount == 0)
                    isValid = false;
                IPAddress result;
                if (dotCount > 0)
                    return (dotCount == 3) && IPAddress.TryParse(ipAddress, out result);
                if (colonCount > 0)
                    return (colonCount == 7) && IPAddress.TryParse(ipAddress, out result);
            }
            return isValid;
        }
    }
}
