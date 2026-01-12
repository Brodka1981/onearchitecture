using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.SslCertificate
{
    [Serializable]
    public class Timing
    {
        public Timing()
        {
            this.Times = new List<DateTime>();
        }

        public string DomainName { get; set; }
        public List<DateTime> Times { get; set; }
    }
}
