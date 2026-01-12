using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SendMailForSmsOrderInfo
    {
        public int OrderId { get; set; }
        public string Login { get; set; }
        public int CustomerId { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }

        public int SmsQuantity { get; set; }
        public decimal Price { get; set; }
        public int? SmsProfileId { get; set; }
    }
}