using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SddDeviceInfoRequest
    {
        public Guid? Correlation_ID { get; set; }
        public int DeviceId { get; set; }
        public bool IsCustomerRequest { get; set; }
    }

}
