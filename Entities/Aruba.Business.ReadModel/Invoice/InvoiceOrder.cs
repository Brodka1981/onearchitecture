using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InvoiceOrder
    {
        public int OrderId { get; set; }
        public string RejectedReason { get; set; }
        public string Name { get; set; }
    }
}
