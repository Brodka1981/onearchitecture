using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendCloudViesReportOutput
    {
        public List<ViesReportElement> ProcessedItems { get; set; }

        public SendCloudViesReportOutput()
        {
            this.ProcessedItems = new List<ViesReportElement>();
        }
    }
}
