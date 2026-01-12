namespace Aruba.Business.ReadModel.Enums
{
    public enum ConnectivityServiceStatus
    {
        WaitingForPayment = 1,
        Activating = 2,
        ActivationCancelled = 3,
        ActivationFailed = 4,
        Active = 5,
        Suspended = 6,
        Deactivated = 7,
        ActivationSuspended = 8,
        WaitingForIdentityDocument = 9,
        WaitingForIdentityDocumentValidation = 10,
        IdentityDocumentValidationFailed = 11
    }
}