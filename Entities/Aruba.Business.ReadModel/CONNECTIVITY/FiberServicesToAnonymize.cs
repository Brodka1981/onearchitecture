using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServicesToAnonymize
    {
        public int ServiceId { get; set; }
        public int Orderid { get; set; }
        public ReadModel.Enums.ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string ContactPhoneNumber { get; set; }
    }
}
