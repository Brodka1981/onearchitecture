using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsCreateSmartStorageFolder
    {
        public int Id { get; set; }

        public string SmartFolderName { get; set; }

        public CloudDcsCreateSmartStorageFolder() { }

        public MyDatacenterBoxStorageCreateDatasetParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageCreateDatasetParameter()
            {
                IdBoxStorage = this.Id,
                DatasetName = SmartFolderName
            };

            return result;
        }
    }
}
