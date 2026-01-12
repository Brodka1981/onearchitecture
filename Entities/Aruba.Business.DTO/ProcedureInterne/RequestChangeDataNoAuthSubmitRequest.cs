using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthSubmitRequest
    {
        public Guid RequestId { get; set; }
        public DateTime? InsOTPSMSValidDate { get; set; }
        public string InsOTPSMSValidIP { get; set; }
        public DateTime? InsOTPEmailValidDate { get; set; }
        public string InsOTPEmailValidIP { get; set; }
        public int? CustomerID { get; set; }
        public DateTime? InsOTPDisplayValidDate { get; set; }
        public string InsOTPDisplayValidIP { get; set; }
    }
}
