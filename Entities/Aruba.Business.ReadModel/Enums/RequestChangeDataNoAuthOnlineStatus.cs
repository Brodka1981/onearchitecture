using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{

    public enum RequestChangeDataNoAuthOnlineStatus
    {
        Draft,
        [Description("Identification pending")]
        Identification_pending,
        Processing
    }

}