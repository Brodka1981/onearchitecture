using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ChangeFiberTypeResult
    {
        public bool IsChangeAllowed { get; set; }
        public bool IsServiceActive { get; set; }
        public bool IsStandardBillingRate { get; set; }
        public List<FiberServiceType> AvailableTypes { get; set; }
        public bool? IsVoiceServiceAligned { get; set; }
    }
}