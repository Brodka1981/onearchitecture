using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.DELIVERY
{
    public class SslCertificateRenewLog
    {
        public string ProcessId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int ServiceId { get; set; }
        public string DomainName { get; set; }
        public int OrderId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool HasInstallation { get; set; }
        public bool DomainExpiredOrNotValidOrder { get; set; }
        public string ObjectSerialized { get; set; }
        public bool HasError { get; set; }
        public string Error { get; set; }
        public bool Checked { get; set; }
        public string CheckMessage { get; set; }
        public string ActiveItemAddedWithoutInstallation { get; set; }
    }
}
