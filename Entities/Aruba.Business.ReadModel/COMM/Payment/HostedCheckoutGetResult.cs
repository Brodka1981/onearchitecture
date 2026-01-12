using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class HostedCheckoutGetResult
    {
        public IngenicoPaymentStatus PaymentStatus { get; set; }

        public decimal? AmountPaid { get; set; }
        public int? StatusCode { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatusCategory { get; set; }

        public string Message { get; set; }

        public bool TransactionResult { get; set; }
        public string TransactionState { get; set; }
        public IEnumerable<string> TransactionCustomInfo { get; set; }
        public TransactionInfo TransactionInfo { get; set; }
    }
}
