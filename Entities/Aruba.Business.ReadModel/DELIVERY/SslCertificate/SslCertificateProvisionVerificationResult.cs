using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateProvisionVerificationResult
    {
        public SslCertificateProvisionVerificationResult()
        {
            this.Messages = new List<string>();
            this.Exceptions = new List<string>();
            this.StatusCodes = new List<KeyValuePair<DateTime, int>>();
        }

        public List<string> Messages { get; set; }
        public List<string> Exceptions { get; set; }
        public List<KeyValuePair<DateTime, int>> StatusCodes { get; set; }
    }
}
