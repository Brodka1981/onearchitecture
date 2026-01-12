using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterBoxStorageEnableSnapshotTaskParameter
    {
        public bool Enable { get; set; }

        public int IdBoxStorage { get; set; }

        public int SnapshotTaskId { get; set; }

    }
}
