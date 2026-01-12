using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    [Obsolete("Not used anymore")]
    public class CloudDcsSmartStorageInfo
    {
        public List<int> SizeList { get; set; }
        public Enums.SmartStorageInternalStatus Status { get; set; }
        public int Size { get; set; }

        public CloudDcsSmartStorageInfo()
        {
            Status = Enums.SmartStorageInternalStatus.Unavailable;
            SizeList = new List<int>();
            Size = 0;
        }

        public CloudDcsSmartStorageInfo(Enums.SmartStorageInternalStatus status)
        {
            Status = status;
            SizeList = new List<int>();
            Size = 0;
        }

    }
}
