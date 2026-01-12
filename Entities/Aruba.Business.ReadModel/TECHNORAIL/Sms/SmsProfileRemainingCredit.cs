using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class SmsProfileRemainingCredit
    {
        public SmsCreditType CreditType { get; set; }
        public int? RemainingCredit { get; set; }
    }
}