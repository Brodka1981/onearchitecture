using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberToAutoRenew
    {
        public int ServiceId { get; set; }
        public DateTime ExpireDate { get; set; }
        public int FrequencyDuration { get; set; }
        public int? PendingRenewOrderId { get; set; }
        public int CustomerId { get; set; }
        public int? LoginId { get; set; }
        public string Login { get; set; }
    }
}
