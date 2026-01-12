using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL.Entities
{
    public class ReverseDns
    {
        public int DomainId { get; set; }
        public string Domain { get; set; }
        public DomainStatuses Status { get; set; }
        public string IPAddress { get; set; }
        public string[] HostNames { get; set; }
    }
}
