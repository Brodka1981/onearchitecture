using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class PostResourceResult
    {
        public int InsertedId { get; set; }
        public List<UpdatedRelease> UpdatedReleases { get; set; }
    }
}
