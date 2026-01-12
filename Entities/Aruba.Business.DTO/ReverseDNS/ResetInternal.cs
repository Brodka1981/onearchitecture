using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ReverseDNS
{
    public class ResetInternal
    {
        public List<string> IPAddresses { get; set; }

        public ResetInternal()
        {
        }

        public ResetInternal(Reset entity)
        {
            IPAddresses = entity.IPAddresses;
        }
    }
}