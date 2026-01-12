using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class VDSOpenStackServerResult
    {
        public int IDServerDedicato { get; set; }
        public string CloudServerName { get; set; }
        public string CloudServerIPAddress { get; set; }
        public string ArubaUserName { get; set; }
        public VDSOpenStackServerStatus CloudServerStatus { get; set; } = VDSOpenStackServerStatus.None;

    }
}
