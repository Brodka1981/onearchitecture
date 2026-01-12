using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365StatisticResult
    {

        public GetOffice365StatisticResult()
        {
            StatisticItems = new List<Office365StatisticItem>();
        }

        public List<Office365StatisticItem> StatisticItems { get; set; }
    }
}