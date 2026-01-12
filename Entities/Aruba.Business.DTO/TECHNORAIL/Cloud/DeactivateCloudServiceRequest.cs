using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class DeactivateCloudServiceNote
    {
        public string Text { get; set; }
        public string Operator { get; set; }
    }

    public class DeactivateCloudServiceRequest
    {
        public int CloudComputingID { get; set; }
        public DeactivateCloudServiceNote Note { get; set; }

        public DeactivateCloudServiceRequest()
        {
            this.Note = new DeactivateCloudServiceNote();
        }
    }
}
