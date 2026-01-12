using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthCustomerIds
    {
        public Guid RequestId { get; set; }
        public int CustomerId { get; set; }
        public int? LoginId { get; set; }
        public string Login { get; set; }
    }
}
