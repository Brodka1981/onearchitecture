using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Office365LicenseResult
    {
        public int TotRec { get; set; }
        public int? CurrentPage { get; set; }
        public List<Office365LicenseInfo> Items { get; set; }
    }
}
