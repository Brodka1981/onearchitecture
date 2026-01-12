using System;
using System.Linq;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.SslCertificate
{
    [Serializable]
    public class SslCertificateRenewBulkResult
    {
        public SslCertificateRenewBulkResult()
        {
            this.Timings = new List<Timing>();
        }

        public string ProcessId { get; set; }
        public int ServiceCount { get; set; }
        public int ServiceRenewingCount { get; set; }
        public int ServiceErrorCount { get; set; }
        public int InstallationServiceNotExistsCount { get; set; }
        public int DomainExpiredOrNotValidOrderCount { get; set; }
        public bool EmailSent { get; set; }
        public string ErrorMessage { get; set; }
        public List<Timing> Timings { get; set; }

        public void AddTiming(string domainName)
        {
            var currentTime = this.Timings.Where(x => string.Equals(x.DomainName, domainName)).FirstOrDefault();
            if (currentTime != null)
            {
                currentTime.Times.Add(DateTime.Now);
                this.Timings.Add(currentTime);
            }
            else
            {
                var _time = new Timing() { DomainName = domainName };
                _time.Times.Add(DateTime.Now);
            }
        }
    }
}
