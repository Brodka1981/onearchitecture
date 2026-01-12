using System.Collections.Generic;
using System.Diagnostics;

namespace Aruba.Provisioning.Gateway.DNSLookup
{
    public class LookupService
    {
        public static bool CheckDomainExist(string domain, out string output)
        {
            output = GetNSLookup(domain);
            if (output == null)
                return false;
            return (output.IndexOf("primary name server") != -1);
        }

        public static string GetNSLookup(string domain)
        {
            string stringOut = string.Empty;

            try
            {
                var processStartInfo = new ProcessStartInfo();
                processStartInfo.FileName = "nslookup.exe";
                processStartInfo.Arguments = string.Format("-q=SOA {0}", domain);
                processStartInfo.RedirectStandardOutput = true;
                processStartInfo.UseShellExecute = false;
                processStartInfo.CreateNoWindow = false;

                using (var process = Process.Start(processStartInfo))
                {
                    process.WaitForExit(10000);

                    using (var StreamReaderOut = process.StandardOutput)
                    {
                        stringOut = StreamReaderOut.ReadToEnd().ToString();
                    }
                }
            }
            catch { }

            return stringOut;
        }

        public static string GetTXTRecords(string domain)
        {
            string stringOut = string.Empty;

            try
            {
                var processStartInfo = new ProcessStartInfo();
                processStartInfo.FileName = "nslookup.exe";
                processStartInfo.Arguments = string.Format("-q=TXT {0}", domain);
                processStartInfo.RedirectStandardOutput = true;
                processStartInfo.UseShellExecute = false;
                processStartInfo.CreateNoWindow = false;

                using (var process = Process.Start(processStartInfo))
                {
                    process.WaitForExit(10000);

                    using (var StreamReaderOut = process.StandardOutput)
                    {
                        stringOut = StreamReaderOut.ReadToEnd().ToString();
                    }
                }
            }
            catch { }

            return stringOut;
        }

        public static bool IsArubaDomain(string domain, IEnumerable<string> dnsList)
        {
            bool result = false;

            string output = GetNSLookup(domain);
            if (output == null)
                return false;

            foreach (var serverName in dnsList)
            {
                string strToCmp = string.Format("primary name server = {0}", serverName);
                if (output.IndexOf(strToCmp) != -1)
                {
                    result = true;
                    break;
                }
            }

            return result;
        }
    }
}