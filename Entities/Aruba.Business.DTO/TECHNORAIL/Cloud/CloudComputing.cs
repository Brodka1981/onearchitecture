using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class CloudComputing
    {        
        public int IDLogin { get; set; }
        public CloudServiceState ServiceState { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public bool SMSAlert { get; set; }
        public decimal? ThresholdAlertSMS { get; set; }
        public int? UserID { get; set; }
        public CloudComputingUserType UserType { get; set; }
        public string ResellerName { get; set; }
        public string ResellerTag { get; set; }
        public int? PaymentTypeId { get; set; }
        public int? CompanyID { get; set; }
        public int? ParentCompanyID { get; set; }
        public string LanguageCode { get; set; }
        public int? FriendCodeID { get; set; }
        public bool? GeneratedFriendCoupon { get; set; }
    }
}
