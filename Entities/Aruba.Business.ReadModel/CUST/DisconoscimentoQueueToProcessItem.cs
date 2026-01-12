using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DisconoscimentoQueueToProcessItem
    {
        public int CustomerDisconoscimentoQueueItemId { get; set; }
        public Guid GuidChange { get; set; }
        public DateTime DataInsert { get; set; }
        public int OldCustomerLogId { get; set; }
    }
}
