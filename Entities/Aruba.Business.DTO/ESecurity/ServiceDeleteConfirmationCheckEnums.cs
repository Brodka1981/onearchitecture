namespace Aruba.Business.DTO.ESecurity
{
    public enum Channel
    {
        ARUBASPA,
        PARTNER
    }

    public enum ServiceDeleteConfirmationMessage
    {
        ServiceTypeNotSupported,
        NotFound,
        InvalidChannel,
        PublicAdministration,
        InvalidStatus,
        InconsistentExpirationDate,
        UnderRevision
    }

    public enum TsApiFiscalType
    {
        PF = 1,
        LP = 2,
        AZ = 3,
        DI = 4,
        PA = 5
    }
}
