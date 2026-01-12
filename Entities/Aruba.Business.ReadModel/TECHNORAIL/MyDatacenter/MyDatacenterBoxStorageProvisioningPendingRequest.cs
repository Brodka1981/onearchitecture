using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterBoxStorageProvisioningPendingRequest
    {
        public int RequestId { get; set; }
        public int ServiceId { get; set; }
        public Enums.DedicatedServerBoxStorageProvisioningType ProvisioningType { get; set; }
        public int? IDItems { get; set; }
        public int? OrderId { get; set; }
        public int? ArticleId { get; set; }
        public string Login { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime ToBeProcessedDate { get; set; }
        public DateTime? BoxStorageCurrentExpiryDate { get; set; }

        public string ApiRequestJson { get; set; }

    }
}
