using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.SmsHelpers
{
    public class CreditType
    {
        public static readonly CreditType GOLD = new CreditType("GS", "Gold Standard");
        public static readonly CreditType GOLD_PLUS = new CreditType("GP", "Gold Plus");
        public static readonly CreditType SILVER = new CreditType("SI", "Silver");
        public static readonly CreditType TITANIUM = new CreditType("TI", "Titanium");
        public static readonly CreditType NUMBER_LOOKUP = new CreditType("NL", "Number Lookup");
        public static readonly CreditType OTHER = new CreditType("EE", "Foreign");
        public static readonly CreditType ALTA = new CreditType("AL", "Alta");
        public static readonly CreditType STANDARD = new CreditType("ST", "Standard");
        public static readonly CreditType HIGH = new CreditType("N", "High");
        public static readonly CreditType MEDIUM = new CreditType("L", "Medium");
        public static readonly CreditType LOW = new CreditType("LL", "Low");
        public static readonly CreditType[] ALL_CREDIT_TYPES = { GOLD, GOLD_PLUS, SILVER, TITANIUM, OTHER, ALTA, STANDARD, HIGH, MEDIUM, LOW };

        private string code;
        private string description;
        public CreditType(string code, string description)
        {
            this.code = code;
            this.description = description;
        }

        public override string ToString()
        {
            return this.description;
        }

        public static CreditType fromCode(string code)
        {
            foreach (CreditType ct in ALL_CREDIT_TYPES)
            {
                if (code.Equals(ct.code))
                {
                    return ct;
                }
            }
            return null;
        }

        public string Code
        {
            get { return this.code; }
        }

        public string Description
        {
            get { return this.description; }
        }
    }
}