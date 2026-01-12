USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 1)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (1, 'AntiFraudNewPurchaseForbidden', 'Prevents customer from placing a new fiber order')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 2)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (2, 'AntiFraudSameAddressGracePeriodDisabled', 'Grace period won''t be required when customer activates a new fiber under the same address that it was done in the past')
END