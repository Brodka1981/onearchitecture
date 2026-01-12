using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetFiberServiceMiseVoucherInfoRequest
    {
        public int ServiceId { get; set; }
        public string Code { get; set; }
        public DateTime RequestDate { get; set; }
        public string Note { get; set; }
        public string OperatorName { get; set; }
        public bool SkipNote { get; set; }
    }
}
