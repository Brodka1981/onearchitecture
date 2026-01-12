namespace Aruba.Business.ReadModel.Enums
{
    public enum ServiceStatuses
    {
        Activating = 1,
        Active = 2,
        Suspending = 3,
        Suspended = 4,
        Deactivating = 5,
        Deactivated = 6,
        Created = 7,
        ToBeActivated = 8,
        ToBeUpgraded = 9,
        Deleted = 10,
        ActivatingError = 11,
        DeactivatingError = 12,
        Renewing = 13,
        RenewingError = 14,
        Renewed = 15,
        Importing = 16,
        NotActive = 17,
        ActivationSuspension = 18,
        ActivationStopping = 19,
        ActivationCanceled = 20,
        SuspendingError = 21,
        ToBeDeactivated = 22,
        WaitingForDocuments = 23,
        ActivationNotStarted = 24,
        UserCreation = 25,
        ProvisioningReady = 26,
        Provisioning = 27,
        InApproval = 28,
        Linked = 29,
        Unknown = 99
    }
}
