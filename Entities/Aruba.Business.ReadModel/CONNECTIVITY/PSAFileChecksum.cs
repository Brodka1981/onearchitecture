using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PSAFileChecksum
    {
        public string Type { get; set; }
        public string Checksum { get; set; }
        public DateTime LastUpdateOnUtc { get; set; }
    }
}
