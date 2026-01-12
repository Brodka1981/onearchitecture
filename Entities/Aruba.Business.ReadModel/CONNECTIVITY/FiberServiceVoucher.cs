using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoucher
    {
        public int FiberServiceVoucherId { get; set; }
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public string Code { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime UpdatedOnUtc { get; set; }
        public bool Processed { get; set; }
        public int NumberOfAttempts { get; set; }
        public FiberServiceVoucherType FiberServiceVoucherType { get; set; }
    }
}
