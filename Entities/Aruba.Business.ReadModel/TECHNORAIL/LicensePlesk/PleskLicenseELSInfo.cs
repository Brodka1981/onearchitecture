using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicenseELSInfo
    {
        public string OwnerId { get; set; }
        public int KeyId { get; set; }
        public object ParentKeyId { get; set; }
        public bool IsEls { get; set; }
        public string LastReportingOs { get; set; }
    }
}
