using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365ServiceByUserIDResult
    {
        public int Count { get; set; }
        public List<Office365LicenseInfo> Items { get; set; }
    }
}
