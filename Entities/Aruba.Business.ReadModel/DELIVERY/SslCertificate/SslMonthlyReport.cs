using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslMonthlyReport
    {
        public DateTime Month { get; set; }
        public int NumberOfActivations { get; set; }
        public int NumberOfDeactivations { get; set; }
    }
}
