using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceCustomOrderProductsInfoResponse
    {
        public FiberServiceCustomOrderProductsInfoResponse()
        {
            ProductsInfo = new List<FiberServiceCustomOrderProductInfo>();
        }

        public List<FiberServiceCustomOrderProductInfo> ProductsInfo { get; set; }
        public bool CanAutoPay { get; set; }
    }

    public class FiberServiceCustomOrderProductInfo
    { 
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
