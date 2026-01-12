using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PayDcServiceAutoRenewParameter
    {        
        public DcServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }        
        public int LoginId { get; set; }
        public DateTime NextRenewDate { get; set; }
    }
}
