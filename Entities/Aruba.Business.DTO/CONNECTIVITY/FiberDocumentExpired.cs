using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberDocumentExpired
    {
        public int ServiceID { get; set; }
        public Nullable<int> OrderID { get; set; }
        public System.DateTime OrderDate { get; set; }
        public string ReminderCode { get; set; }
    }
}
