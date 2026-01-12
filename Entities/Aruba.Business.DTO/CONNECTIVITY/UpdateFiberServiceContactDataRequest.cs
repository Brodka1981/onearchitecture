using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.CONNECTIVITY
{
    public class UpdateFiberServiceContactDataRequest
    {
        public int ServiceID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumberCountryCode { get; set; }
        public string Login { get; set; } 
        public string IpAddress { get; set; }

        public bool NotifyToCustomer { get; set; } = false;
    }
}
