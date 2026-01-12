using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthAttachmentDeleteRequest
    {
        public Guid RequestId { get; set; }
        public string Name { get; set; }
        public string Token { get; set; }
        public string TenantName { get; set; }
        public string BaseUrlApi { get; set; }

    }
}
