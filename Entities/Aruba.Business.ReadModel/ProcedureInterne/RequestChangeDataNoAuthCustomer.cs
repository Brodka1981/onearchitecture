using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthCustomer
    {
        public int CustomerId { get; set; }
        public List<RequestChangeDataNoAuthCustomerLogin> Logins { get; set; }
    }
}
