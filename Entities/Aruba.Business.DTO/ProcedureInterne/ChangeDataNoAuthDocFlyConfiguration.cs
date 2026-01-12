using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ChangeDataNoAuthDocFlyConfiguration
    {
        public string ApiUrl { get; set; }
        public int? RequestTimeoutSec { get; set; }
        public string ServiceUsername { get; set; }
        public string ServicePassword { get; set; }
        public string Owner { get; set; }
        public string DocClass { get; set; }
        public string Prod { get; set; }
    }
}
