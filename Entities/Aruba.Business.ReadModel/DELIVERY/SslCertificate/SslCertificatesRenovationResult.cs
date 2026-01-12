using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificatesRenovationResult
    {
        public SslCertificatesRenovationResult()
        {
            this.ProcessId = Guid.NewGuid().ToString();
            this.Timings = new List<Timing>();
        }

        public string ProcessId { get; set; }
        public int ServiceCount { get; set; }
        public bool EmailSent { get; set; }
        public string ErrorMessage { get; set; }
        public List<Timing> Timings { get; set; }

        public void AddTiming(string domainName)
        {
            var currentTime = this.Timings.Where(x => string.Equals(x.DomainName, domainName)).FirstOrDefault();
            if (currentTime != null)
            {
                currentTime.Times.Add(DateTime.Now);
            }
            else
            {
                var _time = new Timing() { DomainName = domainName, Times = new List<DateTime>() { DateTime.Now } };
                this.Timings.Add(_time);
            }
        }
    }
}