using System;

namespace Aruba.Business.DTO
{
    public class ProductInReprice
    {
        public string ProductCode { get; set; }
        public decimal ActualPrice { get; set; }
        public decimal FuturePrice { get; set; }
        public DateTime DateReprice { get; set; }
    }
}
