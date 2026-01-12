using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudRechargeDetail
    {
        public int IdCloudComputing { get; set; }
        public int IdItem { get; set; }
        public CloudRechargeState CloudRechargeState { get; set; }
}
}
