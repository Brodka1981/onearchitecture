using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.ProcedureInterne
{
    public class RequestAttachmentToProcessDocFly
    {
        public Guid RequestId { get; set; }
        public string PracticeId { get; set; }
        public RequestChangeDataNoAuthType RequestType { get; set; }

        public List<RequestAttachmentToProcessDocFlyAttachment> Attachments { get; set; }        
    }

    public class RequestAttachmentToProcessDocFlyAttachment
    {
        public string Name { get; set; }
        public string PathShare { get; set; }
        public string PdaId { get; set; }
        public string IdObjectStorage { get; set; }
    }
}
