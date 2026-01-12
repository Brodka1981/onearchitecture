using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceMiseVoucherInfo
    {
        public string Code { get; set; }
        public DateTime? RequestDate { get; set; }
        public bool IsMise { get; set; }
        public bool? IsMiseProcessFinalized { get; set; }
    }
}