using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class BaseOffice365License
    {
        public int LicenseId { get; set; }
        public string ProductDescription { get; set; }
        public string ProductFullDescription { get; set; }
        public bool IsRenewable { get; set; }
        public ServiceStatuses StatusType { get; set; }
        public ServiceTypes ServiceType { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? CancelationDate { get; set; }
        public int LicenseCount { get; set; }
        public string ProductCode { get; set; }
        public string PrimaryDomainName { get; set; }
        public string CustomerAdminUserName { get; set; }
        public Office365Offers LicenseType { get; set; }
        public bool IsAutoRenewActive { get; set; }
        public int? AutomaticRenewDeviceId { get; set; }
        public int? OrderId { get; set; }
		public Office365DomainTypes? DomainConfigurationType { get; set; }
		public string RecordTXT { get; set; }
		public bool RecordTXTVerified { get; set; }
	}
}