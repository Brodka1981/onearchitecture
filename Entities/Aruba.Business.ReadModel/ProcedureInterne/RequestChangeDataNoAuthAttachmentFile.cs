using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthAttachmentFile
    {
        public int IdAttachment { get; set; }
        public string Name { get; set; }
        public byte[] Content { get; set; }
    }
}
