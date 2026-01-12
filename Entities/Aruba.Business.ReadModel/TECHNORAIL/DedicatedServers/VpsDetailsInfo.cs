using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class VpsDetailsInfo : VpsServerBaseInfo
    {
        public VpsDetailsInfo()
        {
            Attributes = new List<ServerDetailsInfoElement>();
        }

        public List<ServerDetailsInfoElement> Attributes { get; set; }
        public bool IsAutomaticallyRenewed { get; set; }
        public bool IsPowerPack { get; set; }

        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }

        public int? ControlPanelBaseID { get; set; }

    }
}
