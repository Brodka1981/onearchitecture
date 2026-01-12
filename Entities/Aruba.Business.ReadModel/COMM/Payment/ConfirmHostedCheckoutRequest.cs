using System;

namespace Aruba.Business.ReadModel.COMM
{
    public class ConfirmHostedCheckoutRequest
    {
        public string PaymentTypeCode { get; set; }
        public string Token { get; set; }
        public string PayerID { get; set; }
        public Guid TransactionItemID { get; set; }
        public Guid CorrelationID { get; set; }
    }
}
