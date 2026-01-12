using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class  SslCertificateRevocationScheduleStepMessage
    {
        public string Operation { get; set; }
        public string Message { get; set; }
    }
    public class SslCertificateRevocationScheduleResult
    {
        public int ID { get; set; }
        public string DomainName { get; set; }
        public DateTime? RequestInsertOnUtc { get; set; }
        public int? SslCertificateServiceStatusID { get; set; }

        public Nullable<System.DateTime> SchedulerEnqueueTime { get; set; }
        public int ServiceID { get; set; }
        public int SslCertificateInstallServiceHostingTypeID { get; set; }
        public int ServiceID_Uninstalling { get; set; }
        public string DomainName_Uninstalling { get; set; }
        public List<SslCertificateRevocationScheduleStepMessage> ProcessMessages { get; set; } 
        public SslCertificateServiceStatus Status { get; set; }

        public SslCertificateRevocationScheduleResult()
        {
            Status = SslCertificateServiceStatus.Revoking;
            ProcessMessages = new List<SslCertificateRevocationScheduleStepMessage>();
        }
    }
}
