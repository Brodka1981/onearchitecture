using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceConventionProduct
    {
        public int ProductCategoryID { get; set; }
        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public Nullable<System.DateTime> ConventionActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ConventionExpiresOnUtc { get; set; }
    }
}
