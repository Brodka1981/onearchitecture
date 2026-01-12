using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceSourceOrderRequest
    {
        public int ServiceId { get; set; }
        public FiberServiceOrderCustomerType FiberServiceOrderCustomerTypeId { get; set; }
    }
}
