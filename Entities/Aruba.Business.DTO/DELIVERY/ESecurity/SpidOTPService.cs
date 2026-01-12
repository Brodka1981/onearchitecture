using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SpidOTPService
    {
        public int ServiceId { get; set; }
        public string OTPTypeProductCode { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
    }
}
