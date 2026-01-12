using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class GetRequestAttachmentRequest
    {
        public Guid RequestId { get; set; }
        public string Name { get; set; }
    }
}
