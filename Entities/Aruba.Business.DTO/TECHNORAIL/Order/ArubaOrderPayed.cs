using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ArubaOrderPayed
    {
        public string OrderId { get; set; }
        public string TransactionId { get; set; }
        public bool SendMail { get; set; }
        public decimal CommissionsPrice { get; set; }
        public ArubaPaymentTypes PaymentType { get; set; }
        public ArubaPaymentSubTypes? PaymentSubType { get; set; }
    }
}
