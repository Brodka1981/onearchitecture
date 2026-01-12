using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.SmsHelpers
{
    public class Nation
    {
        private string iso3166;	// Country code in ISO 3166 standard.
        private string prefix;		// International phone prefix.

        private static Regex zerozerointernational = new Regex("00[0-9]{7,16}");
        private static Regex plusinternational = new Regex("\\+[0-9]{7,16}");

        public Nation(string iso3166, string prefix)
        {
            this.iso3166 = iso3166.ToUpper();
            this.prefix = stripNonNumeric(prefix);
        }

        public string Iso3166
        {
            get { return iso3166; }
        }
        public string Prefix
        {
            get { return prefix; }
        }

        public override bool Equals(Object obj)
        {
            if (obj is Nation)
            {
                Nation tmp_nation = (Nation)obj;
                return tmp_nation.Iso3166.Equals(this.Iso3166);
            }
            if (obj is string)
            {
                string iso3166 = (string)obj;
                return iso3166.Equals(this.iso3166, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        public override string ToString()
        {
            if (Nations.NO_NATION.Equals(this.iso3166))
                return "no nation";
            if (Nations.UNKNOWN_NATION.Equals(this.iso3166))
                return "unknown nation";
            RegionInfo ri = new RegionInfo(this.iso3166.ToUpper());
            return ri.DisplayName;
        }

        public static bool operator ==(Nation n1, Nation n2)
        {
            return n1.Equals(n2);
        }
        public static bool operator !=(Nation n1, Nation n2)
        {
            return !(n1.Equals(n2));
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static string stripNonNumeric(string toclean)
        {
            if (string.IsNullOrEmpty(toclean))
                return toclean;
            return new Regex("[^0-9]").Replace(toclean, string.Empty);
        }

        public static bool isValidTPOA(string tpoa)
        {
            return zerozerointernational.IsMatch(tpoa)
                || plusinternational.IsMatch(tpoa)
                || tpoa.Length < 12;
        }
    }
}