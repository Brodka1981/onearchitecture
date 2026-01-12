using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmartStorageInfo
    {
        public List<int> SizeList { get; set; }
        public Enums.SmartStorageInternalStatus Status { get; set; }
        public int Size { get; set; }

        public SmartStorageInfo()
        {
            Status = Enums.SmartStorageInternalStatus.Unavailable;
            SizeList = new List<int>();
            Size = 0;
        }

        public SmartStorageInfo(Enums.SmartStorageInternalStatus status)
        {
            Status = status;
            SizeList = new List<int>();
            Size = 0;
        }

    }
}
