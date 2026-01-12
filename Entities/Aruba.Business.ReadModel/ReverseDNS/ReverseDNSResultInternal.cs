using System;

namespace Aruba.Business.ReadModel.ReverseDNS
{
    public class ReverseDNSResultInternal
    {
        public string IPAddress { get; set; }
        public string[] HostNames { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool ToInsert { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
    }
}
