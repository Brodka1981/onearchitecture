using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ServiceToNotifyRepriceRequest
    {
        public int DayReminder { get; set; }
        public List<int> ServiceStatues  { get; set; }
        public List<ProductInReprice> ProductsInReprice { get; set; }
    }
}
