using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SmsOrder
    {
        public string Login { get; set; }
        public int CustomerId { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string ProductCode { get; set; }
        public int? SmsProfileId { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
    }
}