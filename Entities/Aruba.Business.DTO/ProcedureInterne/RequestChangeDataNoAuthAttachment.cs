using System;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthAttachment
    {
        public Guid RequestId { get; set; }
        public string Name { get; set; }
        public int Size { get; set; }
        public string PathShare { get; set; }
        public SecureBinary SecureContent { get; set; }
        public string PdaId { get; set; }
        public string IdObjectStorage { get; set; }
    }
}
