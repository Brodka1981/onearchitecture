using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmsProfileOfNaturalPerson
    {
        public string ProfileName { get; set; }
        public int IdSmsMobyt { get; set; }
        public string MobytIdentifier { get; set; }
        public DateTime? LastClearCreditDate { get; set; }
        public bool IsTrendoo { get; set; }
        public int? IdSubAccount { get; set; }
    }
}
