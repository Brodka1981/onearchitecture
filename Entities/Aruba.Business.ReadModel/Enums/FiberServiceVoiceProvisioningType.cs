namespace Aruba.Business.ReadModel.Enums
{
    public enum FiberServiceVoiceProvisioningType
    {
        FiberActivated = 1,
        FiberMigration_VoiceProvisionReady = 2,
        VoiceActivating = 3,
        VoiceActivated = 4,
        VoiceToBeDeactivate = 5,
        VoiceDocumentValidation = 6,
        VoiceNPStatusChange = 7,

        VoiceManualActivation = 90
    }
}
