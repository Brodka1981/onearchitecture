using System;

namespace Aruba.Business.ReadModel
{
    public class GetPaymentTypeRedirectUrlResult
    {
        public Guid? TransactionId { get; set; }
        public string Url { get; set; }
    }
}
