using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeUploadFile
    {
        public string UploadId { get; set; }
        public string Name { get; set; }
        public byte[] File { get; set; }
    }
}
