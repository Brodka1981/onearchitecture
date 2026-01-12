using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.SmsHelpers
{
    public class SMSType
    {
        public static readonly SMSType GOLD_PLUS = new SMSType("GP", "Gold Standard", false);
        public static readonly SMSType GOLD_STANDARD = new SMSType("GS", "Gold Plus", true);
        public static readonly SMSType SILVER = new SMSType("SI", "Silver", false);
        public static readonly SMSType TITANIUM = new SMSType("TI", "Titanium", true);
        public static readonly SMSType[] ALL_MESSAGE_TYPES = { GOLD_STANDARD, GOLD_PLUS, SILVER, TITANIUM };

        private string code;
        private string description;
        private bool has_custom_tpoa;
        private SMSType(string code, string description, bool has_custom_tpoa)
        {
            this.code = code;
            this.description = description;
            this.has_custom_tpoa = has_custom_tpoa;
        }

        public override string ToString()
        {
            return this.description;
        }
        public string Code
        {
            get
            {
                return this.code;
            }
        }
        public bool CustomSender
        {
            get { return this.has_custom_tpoa; }
        }
        public static SMSType fromCode(string code)
        {
            foreach (SMSType smstype in ALL_MESSAGE_TYPES)
            {
                if (smstype.code.Equals(code))
                {
                    return smstype;
                }
            }
            return null;
        }
    }
}