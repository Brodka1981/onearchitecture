using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificationResource
    {
        public string Cid { get; set; }
        public string FileName { get; set; }
        public string CheckSum { get; set; }
        public string MimeType { get; set; }
        public int Size { get; set; }
        public string FileExtension { get; set; }
        public byte[] Content { get; set; }
    }
}
