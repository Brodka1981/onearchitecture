using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOrdersResult
    {
        public string MultiOrderId { get; set; }
        public int PaymentId { get; set; }
        public bool SendNotification { get; set; }
        public CommercialContractCalendarSpan OrdersDuration { get; set; }
        public DateTime? NewDateItemFineCompetenza { get; set; }
        public int LoginId { get; set; }
        public List<int> OrderIds { get; set; }
    }
}
