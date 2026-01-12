using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailForSetCloudAutoRechargeParameter
    {
        public NotificationType NotificationType { get; set; }
        public string UserName { get; set; }        
        public int CustomerID { get; set; }
        public int CloudComputingID { get; set; }
    }
}
