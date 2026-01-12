using System;

namespace Aruba.Business.DTO
{
    public class SmsClearProfileCreditInternal
    {
        public string ProfileName { get; set; }
        public int IdSmsMobyt { get; set; }
        public string MobytIdentifier { get; set; }
        public DateTime? LastClearCreditDate { get; set; }
        public bool IsTrendoo { get; set; }
        public int? IdSubAccount { get; set; }
    }
}
