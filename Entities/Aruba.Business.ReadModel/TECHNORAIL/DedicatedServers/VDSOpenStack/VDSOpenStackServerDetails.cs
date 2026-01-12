using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    /// <summary>
    /// ReadModel for Technorail VDS OpenStack server data
    /// </summary>
    public class VDSOpenStackServerDetails
    {
        public int  IDServerDedicato { get; set; }

        public int? CloudDatacenterId { get; set; }
        public int? CloudServerId { get; set; }
        public string   CloudServerName         { get; set; }
        public string   CloudServerUniqueName   { get; set; }
        public string   CloudServerIPAddress    { get; set; }
        public string   CloudUsername           { get; set; }
        public int?     CloudUserId             { get; set; }

        public int? FlavorId { get; set; }
        public string ArubaUserName { get; set; }
    }
}
