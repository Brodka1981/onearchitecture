using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterSWAASDeprovisioningParameter
    {
        public int DaysFromExpirationToSwitchOFFLINE { get; set; }
        public int DaysFromOfflineToSwitchDELETION { get; set; }
    }
}
