using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudComputing
    {
        public int IDCloudComputing { get; set; }
        public int IDLogin { get; set; }
        public CloudServiceState ServiceState { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public bool SMSAlert { get; set; }
        public decimal? ThresholdAlertSMS { get; set; }
        public int? UserID { get; set; }
        public CloudComputingServiceType ServiceType { get; set; }
        public string ResellerName { get; set; }
        public string ResellerTag { get; set; }
        public int? PaymentTypeId { get; set; }
        public int? CompanyID { get; set; }
        public string LanguageCode { get; set; }
        public int? FriendCodeID { get; set; }
        public bool? GeneratedFriendCoupon { get; set; }
        public int? ParentCompanyId { get; set; }
        public decimal? CreditToAutoRecharge { get; set; }
        public bool EnableAutoRecharge { get; set; }

        public string Username { get; set; }
    }
}
