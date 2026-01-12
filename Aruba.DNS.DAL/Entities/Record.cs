using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL.Entities
{
    public class Record
    {
        public int domain_id { get; set; }
        public string host { get; set; }
        public string type { get; set; }
        public string val { get; set; }
        public long record_id { get; set; }
    }
}