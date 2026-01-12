using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificationInfo
    {
        public int NotificationID { get; set; }
        public string Description { get; set; }
        public Nullable<int> CompanyID { get; set; }
        public int NotificationTypeID { get; set; }
        public Nullable<int> ProductFamilyID { get; set; }
        public Nullable<int> ProductID { get; set; }
        public Nullable<System.DateTime> CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<int> ServiceTypeID { get; set; }
        public int BrandID { get; set; }
        public string DefaultSender { get; set; }
    }



}
