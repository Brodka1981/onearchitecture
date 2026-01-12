using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterBoxStorageEnableServiceParameter
    {
        public bool Enable { get; set; }

        public int IdBoxStorage { get; set; }

        public DedicatedServerBoxStorageServiceType ServiceType { get; set; }

        public object AdditionalData { get; set; }
    }
}
