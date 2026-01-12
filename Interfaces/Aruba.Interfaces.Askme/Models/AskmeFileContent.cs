using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeFileContent
    {
        public byte[] Body { get; set; }
        public string Encoding { get; set; }
        public long Length { get; set; }
        public string Type { get; set; }        
    }
}
