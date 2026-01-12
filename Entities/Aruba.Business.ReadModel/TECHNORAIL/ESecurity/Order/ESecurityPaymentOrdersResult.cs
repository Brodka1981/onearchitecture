using System.Linq;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order
{
    public class ESecurityPaymentOrdersResult
    {
        public string Message { get; set; }
        public IEnumerable<OrderToPay> ListOrdersElaborated { get; set; }
        public int CountTotal { get { return ListOrdersElaborated.Count(); } }
        public int CountSkipped { get { return ListOrdersElaborated.Where(g => g.Skipped).Count(); } }
        public int CountFailed { get { return ListOrdersElaborated.Where(g => g.Failed).Count(); } }
        public int CountProcessed { get { return ListOrdersElaborated.Where(g => g.Processed).Count(); } }

    }
}
