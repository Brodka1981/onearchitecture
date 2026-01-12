
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateProvisioningResult
    {
        public SslCertificateProvisioningResult()
        {
            this.Messages = new List<SslCertificateProvisioningMessage>();
        }

        public List<SslCertificateProvisioningMessage> Messages { get; set; }
    }

    public class SslCertificateProvisioningMessage
    {
        public SslCertificateProvisioningMessage()
        {
            this.TimeStamp = DateTime.Now;
        }

        public SslCertificateProvisioningMessageType Type { get; set; }
        public string Message { get; set; }
        public DateTime TimeStamp { get; private set; }
    }

    public enum SslCertificateProvisioningMessageType
    {
        INFO = 0,
        WARNING = 1,
        ERROR = 2
    }
}
