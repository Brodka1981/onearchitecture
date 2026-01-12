using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{ 
    public class ServiceResult
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public Nullable<System.DateTime> ActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public Nullable<System.DateTime> DeactivatedOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public Nullable<int> OrderID { get; set; }
        public Nullable<System.DateTime> SuspendedOnUtc { get; set; }
        public string ServiceDeliveryMessage { get; set; }
        public Nullable<System.DateTime> ServiceDeliveryOnUtc { get; set; }
        public Nullable<int> ServiceDeliveryStatusID { get; set; }
        public Nullable<int> LoginID { get; set; }
        public string Login { get; set; }
        public Nullable<System.DateTime> DeletedOnUtc { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public Nullable<System.DateTime> ModifiedOnUtc { get; set; }
    }
}
