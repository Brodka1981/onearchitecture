using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GetSpidOtpServiceResult
    {
        public int ServiceID { get; set; }
        public int? ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int? CredentialID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public int? OrderID { get; set; }
        public DateTime? SuspendedOnUtc { get; set; }
        public string SpidOtpCode { get; set; }
        public int SpidOtpDuration { get; set; }
        public int SpidOtpQuantity { get; set; }
        public int SpidOtpServiceTypeId { get; set; }
        public string SpidOtpDescription { get; set; }
        public string Serial { get; set; }
    }
}
