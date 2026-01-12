using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceToSendEndContractCommunication
    {
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public DateTime? ContractEndDate  { get; set; }
        public string FiberServiceTypeDescription { get; set; }
        public int DefaultContractDurationMonths { get; set; }
        public string DiscountCode { get; set; }
        public DateTime? DiscountEndDate { get; set; }
        public bool IsMiseVoucherActive { get; set; }
    }
}
