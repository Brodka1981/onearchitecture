using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthAttachmentInternal
    {
        public string SourceFileName { get; set; }
        public SecureBinary SecureContent { get; set; }
        public int Size { get; set; }
    }
}
