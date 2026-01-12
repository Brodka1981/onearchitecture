using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudUserCredit
    {
        public decimal AvailableBalance { get; set; }
        public decimal? LowCreditAmountAlert { get; set; }
        public decimal OverdraftLimit { get; set; }
        
    }
}
