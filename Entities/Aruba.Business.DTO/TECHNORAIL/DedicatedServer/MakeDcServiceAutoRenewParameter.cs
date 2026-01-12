using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MakeDcServiceAutoRenewParameter
    {
        public DcServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public bool? SendOrderMail { get; set; }
        public int DurationRenew { get; set; }
        public int? OrderIdRenew { get; set; }
        public DateTime NextRenewDate { get; set; }
    }
}
