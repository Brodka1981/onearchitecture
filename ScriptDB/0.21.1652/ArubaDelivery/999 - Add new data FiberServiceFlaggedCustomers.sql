USE [ArubaDelivery]
GO


DECLARE @SameAddressGracePeriodDisabledFlagId INT = (SELECT FlagId FROM FiberServiceFlaggedCustomerFlags WHERE Code = 'AntiFraudSameAddressGracePeriodDisabled')

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @SameAddressGracePeriodDisabledFlagId AND CustomerId = 3042097)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber)
    VALUES (@SameAddressGracePeriodDisabledFlagId, 'Pianeta Fibra PROD account', NULL, 3042097, NULL)
END


DECLARE @PianetaFibraPurchaseAccountFlagId INT = (SELECT FlagId FROM FiberServiceFlaggedCustomerFlags WHERE Code = 'PianetaFibraPurchaseAccount')

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @PianetaFibraPurchaseAccountFlagId AND CustomerId = 3042097)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber)
    VALUES (@PianetaFibraPurchaseAccountFlagId, 'Pianeta Fibra PROD account', NULL, 3042097, NULL)
END