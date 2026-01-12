using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Spid
{
    public class SpidServiceToRevoke
    {
        public bool IsIdentity { get; set; }
        public int? ParentServiceId { get; set; }
        public List<int> ServiceIds { get; set; }

        public SpidServiceToRevoke(bool isIdentity, int? parentServiceId, List<int> serviceIds)
        {
            IsIdentity = isIdentity;
            ParentServiceId = parentServiceId;
            ServiceIds = serviceIds;
        }
    }
}
