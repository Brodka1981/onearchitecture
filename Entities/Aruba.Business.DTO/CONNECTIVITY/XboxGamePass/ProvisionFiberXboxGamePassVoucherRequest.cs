namespace Aruba.Business.DTO
{
    public class ProvisionFiberXboxGamePassVoucherRequest
    {
        public int VoucherId { get; set; }
        public int ProcessingJobId { get; set; }

        public ProvisioningMode Mode { get; set; }

        public bool IsAborted { get; set; }

        public enum ProvisioningMode
        {
            Unknown,
            Initial,
            Retry,
            Revoke
        }
    }
}