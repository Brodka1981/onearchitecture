using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PostOrderMyDatacenterResult
    {
        public string MultiOrderId { get; set; }
        public int? ProjectID { get; set; }
        public string BundleCode { get; set; }
        public string BundleCustomerName { get; set; }

        public PostOrderMyDatacenterResult() { }


        public PostOrderMyDatacenterResult(string multiOrderID, int? projectID)
        {
            MultiOrderId = multiOrderID;
            ProjectID = projectID;
            BundleCode = string.Empty;
            BundleCustomerName = string.Empty;
        }
    }
}
