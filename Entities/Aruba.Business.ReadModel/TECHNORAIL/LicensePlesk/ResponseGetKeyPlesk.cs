using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ResponseGetKeyPlesk
    {
        public int IdLicense { get; set; }
        public string LicenseCode { get; set; }
        public string AttivationCode { get; set; }
    }
}
