namespace Aruba.Business.ReadModel.Enums
{
    public enum FiberServiceVoiceProvisioningStatus
    {
        Waiting = 0,
        Activating = 1,
        ActivationSuccess = 2,
        ActivationError = 3,
        DocumentsValidating = 4,
        DocumentsValid = 5,
        DocumentsNotValid = 6,
        ActivationCanceled = 7,
        Deactivating = 8,
        DeactivationSuccess = 9,
        DeactivationError = 10,

        ManualActivation = 99
    }
}
