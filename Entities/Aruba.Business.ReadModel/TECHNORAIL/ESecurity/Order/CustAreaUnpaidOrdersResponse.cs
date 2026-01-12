using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustAreaUnpaidOrdersResponse
    {
        public bool Succeeded { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }
        public List<int> UnpaidOrders  { get; set; }
        public int? ServiceId { get; set; }
    }
}
