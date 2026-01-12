using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthAcceptRequestManual
    {
        public Guid RequestId { get; set; }
        public int CustomerId { get; set; }
        public string OldEmail { get; set; }
        public string Operator { get; set; }
        public string OperatorCompany { get; set; }
        public string OptionalTextMail { get; set; }
    }
}
