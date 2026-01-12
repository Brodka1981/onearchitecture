using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ArubaPayment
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
