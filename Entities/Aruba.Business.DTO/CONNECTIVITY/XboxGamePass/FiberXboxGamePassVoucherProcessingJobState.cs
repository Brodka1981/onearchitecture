using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberXboxGamePassVoucherProcessingJobState
    {
        public int? ProcessingMessageId { get; set; }
        public DateTime? StartedOnUtc { get; set; }
        public DateTime? FinishedOnUtc { get; set; }
        public DateTime? UpdatedOnUtc { get; set; }
        public int? ProcessingAttempt { get; set; }
        public FiberXboxGamePassVoucherProcessingStatus? InitialProcessingStatus { get; set; }
        public FiberXboxGamePassVoucherProcessingStatus? ResultProcessingStatus { get; set; }
        public string GenerationTransactionId { get; set; }
        public int? GenerationAttempt { get; set; }
        public string ReversalTransactionId { get; set; }
        public int? ReversalAttempt { get; set; }
        public bool IsStale { get; set; }
        public bool IsCompleted { get; set; }
        public string ApiCommLog { get; set; }
        public string ErrorLog { get; set; }
    }
}