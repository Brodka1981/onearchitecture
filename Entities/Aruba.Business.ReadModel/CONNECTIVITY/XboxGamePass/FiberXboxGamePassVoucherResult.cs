using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberXboxGamePassVoucherResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberXboxGamePassVoucher> Vouchers { get; set; }
    }

    public class FiberXboxGamePassVoucher
    {
        public int VoucherId { get; set; }
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public int OrderId { get; set; }
        public DateTime RequestedOnUtc { get; set; }
        public FiberXboxGamePassVoucherStatus VoucherStatus { get; set; }
        public string SerialNumber { get; set; }
        public string PinCode { get; set; }
        public DateTime? GeneratedOnUtc { get; set; }
        public DateTime? RevokedOnUtc { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsAborted { get; set; }
    }
}