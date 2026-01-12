using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class VDSOpenStackDeprovisioningParameter
    {
        public int DaysFromExpirationToServerOFFLINE { get; set; }
        public int DaysFromOfflineToServerDELETION { get; set; }

    }
}
