
namespace Aruba.Voucher
{
    public enum VoucherDiscountType
    {
        Fixed,
        Percentage
    }

    public enum VoucherPurchaseType
    {
        FirstPurchase,
        Renew
    }

    //public enum VoucherDiscountFailedReason
    //{
    //    NotAllowed,      
    //}


    public enum VoucherDiscountItemFailedReason
    {
        NotAllowed,
        MaxNumberOfUsesReached,
        MaxDiscountExceeded,
        MinDiscountedReached,
    }

    public enum VoucherDiscountThresholdAction
    {
        Fail,
        Limit,
    }
}