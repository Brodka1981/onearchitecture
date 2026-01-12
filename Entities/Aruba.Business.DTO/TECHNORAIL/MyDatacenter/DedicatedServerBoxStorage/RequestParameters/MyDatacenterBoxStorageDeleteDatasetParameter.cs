using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterBoxStorageDeleteDatasetParameter
    {
        public int IdBoxStorage { get; set; }
        public string DatasetId { get; set;}

        public MyDatacenterBoxStorageDeleteDatasetParameter() { }
    }
}
