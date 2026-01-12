using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class EnqueueSslCertificatesRenovationResult
    {
        public List<Timing> Timings;

        public EnqueueSslCertificatesRenovationResult()
        {
            this.Timings = new List<Timing>();
        }

        public bool DomainBlocked { get; set; }
        public bool InstallationServiceNotExists{ get; set; }
        public bool DomainExpiredOrNotValidOrder { get; set; }       
        public string ErrorMessage { get; set; }

        public string InsertRenewLogError { get; set; }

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