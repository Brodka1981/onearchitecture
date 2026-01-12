using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers
{
    public class DedicatedServerBundle
    {
        public int? PacchettoId { get; set; }
        public int? BundleArticleId { get; set; }

        public DedicatedServerBundle() { }

        public DedicatedServerBundle(int? bundleArticleID, int? pacchettoId)
        {
            BundleArticleId = bundleArticleID;
            PacchettoId = pacchettoId;
        }
    }
}
