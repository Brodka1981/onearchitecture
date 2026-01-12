using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmsAutomaticDisableResult
    {
        public bool IsSuccess { get; set; }
        public bool IsDeactivationMade { get; set; }

        public int idSMSMobyt { get; set; }

    }
}
