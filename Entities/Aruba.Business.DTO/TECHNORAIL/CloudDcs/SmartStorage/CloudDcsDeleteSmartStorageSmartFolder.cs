using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsDeleteSmartStorageSmartFolder
    {
        public int Id { get; set; }

        public string SmartFolderId { get; set; }

        public CloudDcsDeleteSmartStorageSmartFolder() { }

        public MyDatacenterBoxStorageDeleteDatasetParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageDeleteDatasetParameter()
            {
                IdBoxStorage = this.Id,
                DatasetId = this.SmartFolderId
            };

            return result;
        }
    }
}
