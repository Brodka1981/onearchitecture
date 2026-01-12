using System;

namespace Aruba.Business.ReadModel
{
    public class PiracyShieldAgentFileChecksum
    {
        public string Type { get; set; }
        public string Checksum { get; set; }
        public DateTime LastUpdateOnUtc { get; set; }
    }
}
