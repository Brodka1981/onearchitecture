using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class TypePleskLicenseDetail
    {
        public string Description { get; set; }
        public int IdTypeLicense { get; set; }
        public string LicenseDescription { get; set; }
        public string ExsclusiveGroup { get; set; }
        public int IdLicenseCategory { get; set; }
        public string CategoryDescription { get; set; }
        public bool IsLease { get; set; }
        public string Supplier { get; set; }
        public string KeyType { get; set; }
        public string KeyLicense { get; set; }

    }
}
