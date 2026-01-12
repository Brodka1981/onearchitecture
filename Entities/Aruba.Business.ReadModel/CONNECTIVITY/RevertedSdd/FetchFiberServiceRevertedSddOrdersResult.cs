using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FetchFiberServiceRevertedSddOrdersResult
    {
        public List<FetchFiberServiceRevertedSddOrderResult> Results { get; set; }
    }

    public class FetchFiberServiceRevertedSddOrderResult
    {
        public int? OrderId { get; set; }
        public int? ServiceId { get; set; }
        public string Type { get; set; }
        public string Details { get; set; }
    }
}