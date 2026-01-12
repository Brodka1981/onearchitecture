using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractArubaPayment
    {
        public List<string> OrderIds { get; set; }
        public List<int> ItemIds { get; set; }
        public ArubaPaymentTypes PaymentType { get; set; }
        public ArubaPaymentSubTypes? PaymentSubType { get; set; }
        public bool SendMail { get; set; }
        public decimal Price { get; set; }
        public decimal CommissionsPrice { get; set; }
        public string TransactionId { get; set; }
        public bool SetInvoicingClosedFlagForFreeDiscountArticles { get; set; }
    }
}