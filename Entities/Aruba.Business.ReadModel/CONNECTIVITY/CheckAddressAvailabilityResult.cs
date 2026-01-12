using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CheckAddressAvailabilityResult
    {
        public bool IsAvailable { get; set; }
        public string AddressNumberCode { get; set; }
        public string AddressNumberName { get; set; }
        public string AddressCode { get; set; }
        public string AddressName { get; set; }
    }
}
