using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.DELIVERY.SslCertificate
{
    public class SslCertificateSendingMail
    {
        public string CompanyCode { get; set; }

        public string CustomerCode { get; set; }

        public int ServiceID { get; set; }

        public string DomainName { get; set; }

        public string OldCertificateExpiryDate { get; set; }
        public string CurrentCertificateExpiryDate { get; set; }

        public NotificationType NotificationTypeId { get; set; }
        public SslCertificateInstallServiceHostingType HostingType { get; set; }

    }
}
