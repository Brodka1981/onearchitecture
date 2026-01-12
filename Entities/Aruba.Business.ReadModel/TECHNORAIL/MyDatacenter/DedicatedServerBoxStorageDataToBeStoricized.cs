using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageDataToBeStoricized
    {
        public int? UsedSpaceHistoryID { get; set; }
        public int BoxStorageID { get; set; }
        public int ArticleID { get; set; }
        public int StorageTotalSpaceAmountGB { get; set; }
        public string BoxStorageName { get; set; }

        public DedicatedServerBoxStorageDataToBeStoricized() { }

        public DedicatedServerBoxStorageDataToBeStoricized(USP_MyDatacenter_GetBoxStorageDataToBeStoricized_Result dbItem) 
        { 
            BoxStorageID = dbItem.IdServerDedicatiBoxStorage;
            ArticleID = dbItem.IdArticolo;
            StorageTotalSpaceAmountGB = dbItem.MaxGBStorageSpace.HasValue ? dbItem.MaxGBStorageSpace.Value : 0;
            BoxStorageName = dbItem.NomeBoxStorage;
            UsedSpaceHistoryID = dbItem.IdUsedSpaceHistory;
        }
    }
}
