using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterMOService
    {
        public string ServiceName { get; set; }
        public string ArticleDescription { get; set; }

        public OperatorAreaMyDatacenterMOService()
        {
            ServiceName = string.Empty;
            ArticleDescription = string.Empty;
        }

        public OperatorAreaMyDatacenterMOService(Technorail.DAL.USP_OperatorArea_GetMultiOrderInfo_Result dbService)
        {
            ServiceName = dbService.ServiceName;
            ArticleDescription = dbService.ArticleDescription;
        }
    }
}
