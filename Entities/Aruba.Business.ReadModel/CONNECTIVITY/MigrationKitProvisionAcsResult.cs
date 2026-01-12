using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitProvisionAcsResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<MigrationKitProvisionAcsLineDetail> Details { get; set; }
    }

    public class MigrationKitProvisionAcsLineDetail
    {
        public int ListId { get; set; }
        public int LineId { get; set; }
        public int ServiceId { get; set; }
        public int WorkOrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public string ProcessingFail { get; set; }
    }

}
