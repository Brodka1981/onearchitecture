using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ReverseDNS
{
    public class SetReverseDNSInternal
    {
        public string IPAddress { get; set; }

        public List<string> HostNames { get; set; }

        public SetReverseDNSInternal()
        {
        }

        public SetReverseDNSInternal(SetReverseDNS entity)
        {
            IPAddress = entity.IPAddress;
            HostNames = entity.HostNames;
        }
    }
}