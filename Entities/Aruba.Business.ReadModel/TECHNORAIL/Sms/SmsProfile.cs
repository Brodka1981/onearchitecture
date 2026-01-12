using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SmsProfile
    {
        public int IDSmsProfile { get; set; }

        public bool IsActive { get; set; }

        public bool IsPaid { get; set; }

        public bool IsRetailer { get; set; }

        public bool IsProfileUseTrendoo { get; set; }

        public string Username { get; set; }

        public List<SmsProfileRemainingCredit> RemainingCredits { get; set; }

        public bool IsAutoRenewEnabled { get; set; }
    }
}