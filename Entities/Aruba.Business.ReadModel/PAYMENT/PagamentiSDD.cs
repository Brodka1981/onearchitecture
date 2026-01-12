using System;

namespace Aruba.Business.ReadModel.PAYMENT
{
    public class PagamentiSDD
    {
        public long IDPagamentoSDD { get; set; }
        public string EndToEndSDDPaymentId { get; set; }
        public int? IDMandato { get; set; }
        public string IDMultiordine { get; set; }
        public int? IDOrdine { get; set; }
        public int? IDPagamento { get; set; }
        public string State { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public DateTime? RejectedDate { get; set; }
        public DateTime? CancelledDate { get; set; }
        public int? ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
