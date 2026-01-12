using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageInfo
    {
        public List<int> SizeList {  get; set; }
        public Enums.DedicatedServerBoxStorageStatus Status { get; set; }
        public int Size { get; set; }

        public DedicatedServerBoxStorageInfo() 
        {
            Status = Enums.DedicatedServerBoxStorageStatus.Unavailable;
            SizeList = new List<int>();
            Size = 0;
        }

        public DedicatedServerBoxStorageInfo(Enums.DedicatedServerBoxStorageStatus status)
        {
            Status = status;
            SizeList = new List<int>();
            Size = 0;
        }
    }
}
