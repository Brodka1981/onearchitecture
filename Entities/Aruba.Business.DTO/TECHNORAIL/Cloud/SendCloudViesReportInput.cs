using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.SslCertificate;

namespace Aruba.Business.DTO
{
    public class SendCloudViesReportInput
    {
        public List<ViesReportElement> ElementsToValidate { get; set; }
        public string RecipientEmailAddress { get; set; }
        public int MaxViesRetry { get; set; }
        public string SenderEmailAddress { get; set; }

        public SendCloudViesReportInput()
        {
            this.ElementsToValidate = new List<ViesReportElement>();
        }
    }
}
