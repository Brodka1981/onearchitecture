using System;

namespace Aruba.Business.DTO
{

    public class RequestIdsTransactionStatus
    {
        public int? TransactionId { get; set; }
        public string TransactionStatus { get; set; }
        public string TransactionType { get; set; } = string.Empty;
    }
}