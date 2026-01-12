using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceOrderAdditionalInfo
    {
        public int OrderId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool? IsPaid { get; set; }
        public DateTime? PaidOnUtc { get; set; }
    }
}