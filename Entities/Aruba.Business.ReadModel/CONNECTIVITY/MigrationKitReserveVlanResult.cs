using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitReserveVlanResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<MigrationKitReserveVlanLineDetail> Details { get; set; }
    }

    public class MigrationKitReserveVlanLineDetail
    {
        public int ListId { get; set; }
        public int LineId { get; set; }
        public int ServiceId { get; set; }
        public int WorkOrderId { get; set; }

        public string ReservedKit { get; set; }
        public int ReservedSvlan { get; set; }
        public int ReservedCvlan { get; set; }

        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public string ProcessingFail { get; set; }
    }

}
