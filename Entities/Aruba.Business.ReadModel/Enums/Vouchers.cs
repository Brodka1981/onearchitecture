namespace Aruba.Business.ReadModel.Enums
{
    public enum VoucherDiscountType
    {
        Fixed = 0,
        Percentage = 1
    }

    public enum VoucherDiscountFailedReason
    {
        NotFound = -1,
        NotAllowed = 0,
        MaxNumberOfUsesReached = 1,
        MaxDiscountExceeded = 2,
        MinDiscountedReached = 3,
        MaxOrderAmountExceeded = 4,
        MaxOrderDurationExceeded = 5,
        MinOrderAmountNotReached = 6,
        MinOrderDurationNotReached = 7
    }

    public enum VoucherDiscountItemFailedReason
    {
        NotAllowed = 0,
    }

    public enum VoucherUsedFailedReason
    {
        VersionChanged = 0,
        MaxNumberOfUsesReached = 1,
    }


    public enum VoucherDiscountThresholdAction
    {
        Fail = 0,
        Limit = 1,
    }
}
