namespace Aruba.Business.DTO.Enums
{
    public enum FiberXboxGamePassVoucherStatus
    {
        WaitingForParentService = 1,
        WaitingForPayment = 2,
        Generating = 3,
        Generated = 4,
        Revoked = 5
    }
}