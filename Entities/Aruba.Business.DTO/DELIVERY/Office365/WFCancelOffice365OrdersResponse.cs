using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class WFCancelOffice365OrdersResponse
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<WFCancelOffice365OrdersResponseDetail> ProcessedOrders { get; set; }
    }

    public class WFCancelOffice365OrdersResponseDetail
    {
        public int OrderId { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }

}
