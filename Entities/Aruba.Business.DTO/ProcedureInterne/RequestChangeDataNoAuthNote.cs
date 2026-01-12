using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthNote
    {
        public Guid RequestId { get; set; }
        public string Text { get; set; }
        public string Operator { get; set; }
        public string OperatorCompany { get; set; }
    }
}
