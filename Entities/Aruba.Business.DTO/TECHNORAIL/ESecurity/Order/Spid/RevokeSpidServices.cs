using System;

namespace Aruba.Business.DTO
{
    public class RevokeSpidServices
    {
        public int? OrderPaymentDeadlineDays { get; set; }
        public DateTime? StartingDateTime { get; set; }
        public int? MaxServicesToRevoke { get; set; }
        public int? DayFromNoteToSkip { get; set; }
    }

    public class RevokeSpidResult
    {
        public int ServiceId { get; set; }
        public int AnagraficId { get; set; }
        public DateTime ExpiresOnUtc { get; set; }
    }
}
