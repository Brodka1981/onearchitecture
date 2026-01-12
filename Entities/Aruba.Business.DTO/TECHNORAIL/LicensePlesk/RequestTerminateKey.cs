using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestTerminateKey
    {
        public string LicenseCode { get; set; }
        public string NameTabService { get; set; }
        public string OperatorTermination { get; set; }
        public int? ServiceID { get; set; }
        public bool IsCustomerRequest { get; set; }
    }
}
