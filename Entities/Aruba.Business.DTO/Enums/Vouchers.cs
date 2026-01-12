namespace Aruba.Business.DTO.Enums
{
    public enum VoucherDiscountFilterType
    {
        OrderTotal = 0,
        OrderDuration = 1,
    }

    public enum VoucherDiscountType
    {
        Fixed = 0,
        Percentage = 1,
        Duration = 2
    }

    public enum VoucherDiscountFailedReason
    {
        NotAllowed = 0,
        MaxNumberOfUsesReached = 1,
        MaxDiscountExceeded = 2,
        MinDiscountedReached = 3,
    }

    public enum VoucherDiscountThresholdAction
    {
        Fail = 0,
        Limit = 1,
    }

    public enum VoucherPeriodCount
    {
        Month = 0,
        Year = 1,
    }

    public enum VoucherHistoryAction
    {
        Added = 0,
        Updated = 1,
        Deleted = 2,
    }
}
