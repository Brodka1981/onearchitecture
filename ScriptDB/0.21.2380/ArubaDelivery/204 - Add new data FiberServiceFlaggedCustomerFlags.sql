USE [ArubaDelivery]
GO


IF NOT EXISTS(SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 6)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (6, 'IdentityDocumentSelfVerificationDisabled', 'Disables identity document data self verification requirement and persistence when saving order and treats any verification attempt as completed without performing the OTP check')
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 7)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (7, 'IdentityDocumentSelfVerificationFakeOtpCodeEnabled', 'Enables a fake configurable OTP code which will be always recognized as valid during identity document data self verification process')
END
