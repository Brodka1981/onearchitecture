namespace Aruba.Business.ReadModel.Enums
{
    public enum PiracyShieldAgentProcessingStatuses
    {
        Pending = 1,
        Processing = 2,
        Processed = 3,
        UnprocessedAlredyBlocked = 4,
        UnprocessedUndefined = 5,
        UnprocessedUnknow = 6,
        AgcomSetStatusFailed = 7,
        ArubaBlockItemFailed = 8,
        SuspensionRevoked = 9,
        FormalCheckFailed = 10,
        Skipped = 11
    }
}
