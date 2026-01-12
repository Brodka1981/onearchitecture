using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailForSetDcServiceAutoRenewParameter
    {
        public NotificationType NotificationType { get; set; }
        public string UserName { get; set; }        
        public int CustomerID { get; set; }
        public DcServiceType ServiceType { get; set; }
        public int ServiceID { get; set; }
    }
}
