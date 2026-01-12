using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ADSLToAutoRenew
    {        
        public int ServiceId { get; set; }
        public DateTime ExpireDate { get; set; }
        public int FrequencyDuration { get; set; }
        public int? OrderIdNotPaid { get; set; }        
        public string UserName { get; set; }
        public int CustomerId { get; set; }
    }
}
