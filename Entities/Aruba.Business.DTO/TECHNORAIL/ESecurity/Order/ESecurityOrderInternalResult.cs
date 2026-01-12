using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ESecurityOrderInternalResult
    {
        public List<ServiceOrderToProcess> ServiceOrdersToProcess { get; set; }
        public List<int> OrdersInserted { get; set; }
        public bool SendMail { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public decimal TotalDiscount { get; set; }
        public bool IsFirstOrder { get; set; }
        public int MainOrderId { get; set; }
        public int MainServiceId { get; set; }
        public List<ESecurityOrderItemInternal> OrderItems { get; set; }
        public DTO.Voucher.VoucherDiscountUsed VoucherUsed { get; set; }
        public string Login { get; set; }
    }

    //Spid
    public class ESecuritySpidOrderInternalResult : ESecurityOrderInternalResult
    {
        public int IdentityOrderId { get; set; }
        public string IdentityType { get; set; }
        public int IdentityDuration { get; set; }
        public decimal IdentityPrice { get; set; }
        public string ProductCode { get; set; }
        public List<ESecuritySpidOtpOrderInternalResult> OTPs { get; set; }
        public List<ESecuritySpidL3OrderInternalResult> L3s { get; set; }
        public ESecuritySpidIdentificationOrderInternalResult Identification { get; set; }
        public string IdentificationType { get; set; }
        public ShipmentDetail ShipmentDetail { get; set; }
        public decimal? ShippingPrice { get; set; }
      
       // public int? DeVisuOrderId { get; set; }
       // public decimal? DeVisuPrice { get; set; }

        public Dictionary<string,string> IDItems_OrderID { get; set; }

        public int? IdentificationOrderId { get
            {
                if (Identification == null ) return null;
                return Identification.OrderId;
            } 
        }
        public decimal? IdentificationPrice
        {
            get
            {
                if (Identification == null) return null;
                return Identification.Price;
            }
        }
        public string IdentificationCode
        {
            get
            {
                if (Identification == null) return null;
                return Identification.ProductCode;
            }
        }
    }

    public class ESecuritySpidOtpOrderInternalResult
    {
        public int OtpOrderId { get; set; }
        public string OtpType { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public decimal ShippingPrice { get; set; }
        public DateTime? ParentExpirationDate { get; set; }
    }

    public class ESecuritySpidL3OrderInternalResult
    {
        public int L3OrderId { get; set; }
        public string L3Type { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public DateTime? ParentExpirationDate { get; set; }
    }
    public class ESecuritySpidIdentificationOrderInternalResult
    {
        public int OrderId { get; set; }
        public string Type { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
    }

    //SubConservation
    public class ESecuritySubConservationOrderInternalResult : ESecurityOrderInternalResult
    {        
        public int NumberOfClass { get; set; }
        public int NumberOfArchives { get; set; }
        public int NumberOfGB { get; set; }
        public decimal DocFlyYearlyTotal { get; set; }
        public decimal DocFlyUnaTantumTotal { get; set; }
    }

  
}
