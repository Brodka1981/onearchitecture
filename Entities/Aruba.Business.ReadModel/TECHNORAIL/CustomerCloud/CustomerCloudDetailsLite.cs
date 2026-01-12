using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;

namespace Aruba.Business.ReadModel
{
    public class CustomerCloudDetailsLite
    {
        public int CloudId { get; set; }
        public CloudServiceState Status { get; set; }
        public bool LowCreditAlertEnabled { get; set; }
        public string RetailerName { get; set; }
        public int? UnpaidOrderId { get; set; }
        public int? CompanyId { get; set; }
        public int? ParentCompanyId { get; set; }
        public decimal? CreditToAutoRecharge { get; set; }
        public bool EnableAutoRecharge { get; set; }
        public int? DeviceId { get; set; }
        public DeviceType? DeviceType { get; set; }
        public bool IsCloudDisabled { get; set; }
        public CloudUserStatus UserStatus { get; set; }
    }
}
