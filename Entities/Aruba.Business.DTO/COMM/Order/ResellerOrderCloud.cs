using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ResellerOrderCloud : CustomerOrder
    {
        public ResellerInfo ResellerInfo { get; set; }
        public string Login { get; set; }
        public ServiceOwnerData ResellerOwnerData { get; set; }
        public CloudRechargeContext RechargeContext { get; set; }
        public bool NoDiscount { get; set; }
        public decimal? CommitmentAdjustment { get; set; }
    }
}