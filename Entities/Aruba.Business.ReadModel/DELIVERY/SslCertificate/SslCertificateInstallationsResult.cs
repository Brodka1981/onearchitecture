using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel.SslCertificate
{
    [Serializable]
    public class SslCertificateInstallationsResult
    {
        public SslCertificateInstallationsResult()
        {
            this.ProcessId = Guid.NewGuid().ToString();
            this.Timings = new List<Timing>();
            this.InstallServiceErrorsMessages = new Dictionary<string, string>();
        }

        public string ProcessId { get; set; }
        public Dictionary<string, string> InstallServiceErrorsMessages { get; set; }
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