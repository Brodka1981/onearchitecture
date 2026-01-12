using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PartsOfFile
    {
        public int partNumber { get; set; }
        public string status { get; set; }
        public long inputSize { get; set; }
        public string checksumSha256 { get; set; } 

    }
}
