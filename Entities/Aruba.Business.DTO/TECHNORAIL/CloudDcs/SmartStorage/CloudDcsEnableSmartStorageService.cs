using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsEnableSmartStorageService
    {
        public bool Enable { get; set; }

        public int Id { get; set; }

        public DedicatedServerBoxStorageServiceType ServiceType { get; set; }

        public object AdditionalData { get; set; }

        public CloudDcsEnableSmartStorageService() { }

        public MyDatacenterBoxStorageEnableServiceParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageEnableServiceParameter()
            {
                Enable = this.Enable,
                IdBoxStorage = this.Id,
                AdditionalData = this.AdditionalData,
                ServiceType = this.ServiceType
            };

            return result;
        }


    }
}
