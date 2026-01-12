using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class EnqueueSslCertificatesRenewBulkFileResult
    {
        public EnqueueSslCertificatesRenewBulkFileResult()
        {
            this.ProcessId = Guid.NewGuid().ToString();
            this.DomainErrorMessages = new Dictionary<string, string>();
            this.Timings = new List<Timing>();
        }

        public string ProcessId { get; set; }
        public Dictionary<string, string> DomainErrorMessages { get; set; }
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