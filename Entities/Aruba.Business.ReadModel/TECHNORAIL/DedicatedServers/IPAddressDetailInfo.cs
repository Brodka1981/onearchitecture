using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class IPAddressDetailInfo : IPAddressInfoBase
    {
        public List<string> Hosts { get; set; }
    }
}