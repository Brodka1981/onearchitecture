using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberXboxGamePassVoucherProcessingState
    {
        public FiberXboxGamePassVoucherStatus VoucherStatus { get; set; }
        public string SerialNumber { get; set; }
        public string PinCode { get; set; }
        public DateTime? GeneratedOnUtc { get; set; }
        public DateTime? RevokedOnUtc { get; set; }
        public bool IsProcessed { get; set; }
        public bool? IsProcessing { get; set; }
        public bool? IsAborted { get; set; }
        public FiberXboxGamePassVoucherProcessingStatus? ProcessingStatus { get; set; }
        public string GenerationTransactionId { get; set; }
        public string ReversalTransactionId { get; set; }
        public int ProcessingAttempt { get; set; }
        public int GenerationAttempt { get; set; }
        public int ReversalAttempt { get; set; }
        public DateTime? ProcessingLockedUntilUtc { get; set; }
    }
}