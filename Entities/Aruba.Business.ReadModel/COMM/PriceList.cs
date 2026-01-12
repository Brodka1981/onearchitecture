using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PriceList : PriceListInfo
    {
        public GetPriceListElementsResult GetPriceListElementsResult { get; set; }
        public List<CustomerResult> PriceListCustomers { get; set; }
    }
}
