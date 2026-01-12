using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomRecaptchaRequest
    {
        public string token { get; set; }
        public GoogleRecaptchaVersionEnum version {get; set; }
        public string nameId { get; set; }
    }
}
