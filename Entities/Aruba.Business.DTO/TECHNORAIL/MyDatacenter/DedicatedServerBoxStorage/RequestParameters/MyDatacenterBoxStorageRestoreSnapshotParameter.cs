using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterBoxStorageRestoreSnapshotParameter
    {
        public int IdBoxStorage { get; set; }
        public string SnapshotId { get; set; }

        public MyDatacenterBoxStorageRestoreSnapshotParameter() { }
    }
}
