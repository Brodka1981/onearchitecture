using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceSvlanInfoToOrderResult
    {
        public List<FiberServiceSvlanInfoToOrder> Svlans { get; set; }
    }

    public class FiberServiceSvlanInfoToOrder
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
    }
}