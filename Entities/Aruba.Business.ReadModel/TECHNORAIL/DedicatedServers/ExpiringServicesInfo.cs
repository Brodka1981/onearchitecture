using System;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class ExpiringServicesInfo
    {
        public string MainCategoryCode { get; set; }
        public string SubCategoryCode { get; set; }
        public string ServerName { get; set; }
        public string Description { get; set; }
        public int ServiceID { get; set; }
        public DateTime? ExpireDateOnUTC { get; set; }
        public ServiceTypes ServiceType { get; set; }
		public bool IsAutoRenewActive { get; set; }

        public bool CanBeRenewed { get; set; }
	}
}
