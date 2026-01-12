
using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class OrderResult
    {
        public int OrderID { get; set; }        
        public int? ServiceID { get; set; }
        public ServiceTypes ServiceType { get; set; } // 1 DedicatedServer 2 Housing
        public decimal? TotalAmount { get; set; }
        public decimal? ActivationAmount { get; set; }
        public decimal? ConguaglioAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public VoucherUsedDetails VoucherDetails { get; set; }
        public List<DiscountApplied> DiscountsApplied { get; set; }
        public decimal OrderVatValue { get; set; }        
        public int IdLogin { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string CompleteName { get; set; }
        public int Duration { get; set; }
        public bool IsRenewal { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public string ServiceArticleName { get; set; }

    }

    
}
