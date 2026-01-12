using System;

namespace Aruba.Business.ReadModel.Blacklist
{
    public class BlackListPhoneNumberInfo
    {
        public string IsoCode { get; set; }
        public string PhonePrefix { get; set; }
        public string PhoneNumber { get; set; }
    }
}