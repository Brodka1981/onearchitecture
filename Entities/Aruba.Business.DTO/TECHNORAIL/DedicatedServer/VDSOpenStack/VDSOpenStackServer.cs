using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class VDSOpenStackServer
    {
        public VDSOpenStackServer(ReadModel.CloudOpenStackServerDetails vdsOpenStackDetail, int dedicatedServerId, string cloudUsername)
        {

            ServerId = dedicatedServerId;
            CloudDatacenterId = vdsOpenStackDetail.DataCenterID;
            CloudServerId = vdsOpenStackDetail.ServerId;
            CloudServerName = vdsOpenStackDetail.Name;
            CloudServerUniqueName = vdsOpenStackDetail.UniqueName;
            CloudServerIPAddress = vdsOpenStackDetail.IPAddress;
            CloudUsername = cloudUsername;
            CloudUserId = vdsOpenStackDetail.UserId;
            IDArtFlavor = vdsOpenStackDetail.FlavorId;
        }

        public int ServerId { get; set; }
        public int? CloudDatacenterId { get; set; }
        public int? CloudServerId { get; set; }
        public string CloudServerName { get; set; }
        public string CloudServerUniqueName { get; set; }
        public string CloudServerIPAddress { get; set; }
		public string CloudUsername { get; set; }
		public int? CloudUserId { get; set; }
        public int? IDArtFlavor { get; set; }
    }
}
