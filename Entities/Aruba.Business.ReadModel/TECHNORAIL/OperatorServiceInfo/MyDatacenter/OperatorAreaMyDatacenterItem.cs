using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterItem
    {
        public int ItemID { get; set; }
        public int? ArticleID { get; set; }
        public bool Processed { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string Description { get; set; }

        public OperatorAreaMyDatacenterItem() { }

        public OperatorAreaMyDatacenterItem(Technorail.DAL.USP_OperatorArea_GetServiceDetail_Result dbService)
        {
            ItemID = dbService.ItemID;
            ArticleID = dbService.ItemArticleID;
            Description = dbService.ItemArticleDescription;
            Processed = dbService.ItemProcessedFlag;
            ProcessedDate = dbService.ItemProcessedDate;
        }

        public OperatorAreaMyDatacenterItem(Technorail.DAL.USP_OperatorArea_GetServicesToEnable_Result dbService)
        {
            ItemID = dbService.ItemID;
            ArticleID = dbService.ItemArticleID;
            Description = dbService.ItemArticleDescription;
            Processed = dbService.ItemProcessedFlag;
            ProcessedDate = dbService.ItemProcessedDate;
        }

    }
}
