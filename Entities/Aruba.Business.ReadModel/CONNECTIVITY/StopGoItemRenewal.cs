using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel 
{ 
    public class StopGoItemRenewal
    {
        public int ServiceId { get; set; }
        public DateTime RenewContractDate { get; set; }
    }
}
