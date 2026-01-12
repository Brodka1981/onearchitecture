using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.DnsProvider
{
    public class DnsUtils
    {
        public static string ConvertDomainNameToZoneId(string domainName) => !string.IsNullOrWhiteSpace(domainName) ? AddDotToEnd(domainName) : null;

        private static string AddDotToEnd(string domainName) => domainName.EndsWith(".") ? domainName : $"{domainName}.";

        public static string ReplaceDotByHyphensInDomainName(string domainName) => !string.IsNullOrWhiteSpace(domainName) ? domainName.Replace('.', '-') : null;

        public static string ConvertRRSetTypeToName(RRType rRType)
        {
            switch (rRType)
            {
                case RRType.A:
                    return "a";

                case RRType.Ptr:
                    return "ptr";

                case RRType.Txt:
                    return "txt";

                default:
                    throw new NotImplementedException();
            }
        }

        public static bool IsZoneTypeH(string typeZone)
        {
            if (string.IsNullOrWhiteSpace(typeZone))
                return false;

            if (typeZone.ToUpper() == "H")
                return true;

            return false;
        }

        public static bool IsRRSetTypePtr(string typeRRSet)
        {
            if (string.IsNullOrWhiteSpace(typeRRSet))
                return false;

            if (typeRRSet.ToUpper() == "PTR")
                return true;

            return false;
        }
        public static bool IsRRSetTypeTxt(string typeRRSet)
        {
            if (string.IsNullOrWhiteSpace(typeRRSet))
                return false;

            if (typeRRSet.ToUpper() == "TXT")
                return true;

            return false;
        }

        public static Record[] CreateRecords(params string[] recordContents)
        {
            if (recordContents == null || recordContents.Length < 1)
                return new Record[0];
            var list = new List<Record>();
            foreach (var content in recordContents)
            {
                list.Add(
                    new Record
                    {
                        Content = content,
                        Disabled = false,
                        Priority = 0
                    });
            }
            return list.ToArray();
        }
    }
}