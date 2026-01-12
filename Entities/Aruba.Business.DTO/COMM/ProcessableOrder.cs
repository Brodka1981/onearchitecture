using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ProcessableOrder
    {
        public string OrderCode { get; set; }

        public decimal? AmountToCharge { get; set; }
    }
}
