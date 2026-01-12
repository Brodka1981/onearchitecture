using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailForESecurityOrderInfo
    {
        public bool IsFirstOrder { get; set; }
        public string OrderID { get; set; }
        public int MainOrderID { get; set; }
        public int ServiceID { get; set; }        
        public int CustomerID { get; set; }
        public decimal Total { get; set; }
        public decimal TotalDiscount { get; set; }
        public DateTime OrderDate { get; set; }
        public NotificationType NotificationType { get; set; }
        public string PaymentTypeCode { get; set; }        
        public ESecuritySubConservationOrderInternalResult SubConservationOrderResult { get; set; }
        public ESecuritySpidOrderInternalResult SpidOrderResult { get; set; }
        public decimal? ShippingPrice { get; set; }
        public int? DeVisuOrderId { get; set; }
        public decimal? DeVisuPrice { get; set; }
    }
}
