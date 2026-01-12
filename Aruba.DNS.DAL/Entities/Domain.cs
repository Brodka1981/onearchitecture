using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL.Entities
{
    public class Domain
    {
        public DateTime? last_modify { get; set; }
        public int domain_id { get; set; }
        public string domain { get; set; }
        public int? owner_id { get; set; }
        public string type_zone { get; set; }
        public string status { get; set; }
        public string path_zone { get; set; }
        public ulong? serial { get; set; }
        public string dns1 { get; set; }
        public string dns2 { get; set; }
        public string dns3 { get; set; }
        public long? last_pid { get; set; }
        public string last_filezone_ok { get; set; }
        public string mod_from { get; set; }
        public DateTime ts { get; set; }
        public long? terzoliv_id { get; set; }
        public string dns4 { get; set; }
    }
}