using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CancelExpiredDcServicesOrdersParameter
    {
        public int NumDaysBefore { get; set; }
        public int? NumRecMax { get; set; }
    }
}
