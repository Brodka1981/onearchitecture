using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class MyDatacenterStepResult
    {
        public MyDatacenterModuleType ModuleType { get; set; }

        public int? ServiceID { get; set; }
        public int? IDLogin { get; set; }

        public int? OrderID { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? ActivationAmount { get; set; }
        public decimal? ConguaglioAmount { get; set; }

        public decimal? DiscountAmount { get; set; }

        public decimal? VoucherAmount { get; set; }

        public VoucherUsedDetails VoucherDetails { get; set; }
        public DTO.Voucher.VoucherDiscountUsed VoucherUsed { get; set; }

        public decimal OrderVatValue { get; set; }
        public int? Duration { get; set; }
        public bool IsRenewal { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public string ServiceArticleName { get; set; }
        public string ServiceName { get; set; }

        public bool hasAIFrameworkOS { get; set; } = false;
    }
}
