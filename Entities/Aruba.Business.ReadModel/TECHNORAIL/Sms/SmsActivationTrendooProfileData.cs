using System;

namespace Aruba.Business.ReadModel
{
    public class SmsActivationTrendooProfileData
    {
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public bool IsActivationCodeCorrect { get; set; }
    }
}
