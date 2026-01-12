using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PutPleskTuxCareQueueRequest
    {
        public int QueueID { get; set; }
        public string Status { get; set; }
        public string Error { get; set; }
    }
}
