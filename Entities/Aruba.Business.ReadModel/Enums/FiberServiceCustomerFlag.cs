namespace Aruba.Business.ReadModel.Enums
{
    public enum FiberServiceCustomerFlag
    {
        AntiFraudNewPurchaseForbidden = 1,
        AntiFraudSameAddressGracePeriodDisabled = 2,
        PianetaFibraPurchaseAccount = 3,
        AntiFraudNewPurchaseAllowed = 4,
        AntiFraudSameAddressGracePeriodViolated = 5,
        IdentityDocumentSelfVerificationDisabled = 6,
        IdentityDocumentSelfVerificationFakeOtpCodeEnabled = 7,
        SalesOperatorAccount = 8
    }
}