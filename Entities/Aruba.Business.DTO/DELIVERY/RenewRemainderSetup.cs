using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class RenewRemainderSetup
    {
        public bool PerformPec { get; set; }
        public Enums.ClassOfService ClassOfServiceID { get; set; }
        public List<RenewRemainderInterval> Intervals { get; set; }
        public List<DTO.RenewRemainderResult> RenewRemainders { get; set; }
    }

    public class RenewRemainderInterval : RemainderInterval
    {
        public List<int> OverrideStatuses { get; set; }
    }

    public class RemainderSetup
    {
        public List<RemainderInterval> Intervals { get; set; }
    }

    public class RemainderInterval
    {
        public int Days { get; set; }
        public bool IsExpired { get; set; }
    }
}
