using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;

namespace Aruba.Business.ReadModel
{
    public class CustomerCloudDetails
    {
        public int CloudId { get; set; }
        public CloudServiceState Status { get; set; }
        public bool LowCreditAlertEnabled { get; set; }
        public decimal? LowCreditAmountAlert { get; set; }
        public int? UserId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal AccountBalance { get; set; }
        public decimal OverdraftLimit { get; set; }
        public string Username { get; set; }
        public string RetailerName { get; set; }
        public bool IsOtpActive { get; set; }
        public bool IsTrialUser { get; set; }
        public CloudUserStatus UserStatus { get; set; }
        public int? UnpaidOrderId { get; set; }
        public int? CompanyId { get; set; }
        public int? ParentCompanyId { get; set; }
        public decimal? CreditToAutoRecharge { get; set; }
        public bool EnableAutoRecharge { get; set; }
        public int? DeviceId { get; set; }
        public DeviceType? DeviceType { get; set; }
        [JsonIgnore]
        public int? AuthCloudCompanyId { 
            get {
                return ParentCompanyId ?? CompanyId;
            }
        }
		public decimal? MonthlyForecast { get; set; }
        public bool OtpVisibility { get; set; }
        public bool IsCloudDisabled { get; set; }
        public int? ContractId { get; set; }
        public string ContractCode { get; set; }
        public int? PaymentType { get; set; }
    }
}