using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class QueueBase
    {
        public int QueueID { get; set; }
        public string QueueName { get; set; }
        public string Description { get; set; }
    }
}
