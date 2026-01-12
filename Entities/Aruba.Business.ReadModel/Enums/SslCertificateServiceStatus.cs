
namespace Aruba.Business.ReadModel.Enums
{
    public enum SslCertificateServiceStatus
    {
        Generating = 1,
        Generated = 2,
        Revoking = 5,
        Revoked = 6,
        Suspending = 7,
        Suspended = 8,
        Reactivating = 9,
        Reactivated = 10,
        Cancelled = 12,
        ToBeRevoke = 13,
        GeneratingError = 14,
        RevokingError = 15,
        GeneratingErrorBlackList = 16,
        Renewing = 17,
        Renewed = 18,
        RenewingError = 19,
        RenewingErrorBlackList = 20,
    }
}
