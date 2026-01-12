using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterBoxStorageUsedSpaceHistory
    {
        public int? UsedSpaceHistoryID { get; set; }
        public int BoxStorageID { get; set; }
        public int ArticleID { get; set; }
        public DateTime HistoryDate { get; set; }
        public long StorageTotalSpaceAmountGB { get; set; }
        public Decimal StorageUsedSpaceAmountGB { get; set; }
        public string Error { get; set; }

    }
}
