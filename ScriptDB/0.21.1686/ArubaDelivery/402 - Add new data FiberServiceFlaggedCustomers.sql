USE [ArubaDelivery]
GO


DECLARE @NewPurchaseForbiddenFlagId INT = (SELECT FlagId FROM FiberServiceFlaggedCustomerFlags WHERE Code = 'AntiFraudNewPurchaseForbidden')

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @NewPurchaseForbiddenFlagId AND VatNumber = '02338780691')
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber)
    VALUES (@NewPurchaseForbiddenFlagId, 'Fraud reseller LINK SRL', NULL, NULL, '02338780691')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @NewPurchaseForbiddenFlagId AND VatNumber = '2338780691')
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber)
    VALUES (@NewPurchaseForbiddenFlagId, 'Fraud reseller LINK SRL', NULL, NULL, '2338780691')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @NewPurchaseForbiddenFlagId AND VatNumber = 'IT02338780691')
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber)
    VALUES (@NewPurchaseForbiddenFlagId, 'Fraud reseller LINK SRL', NULL, NULL, 'IT02338780691')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @NewPurchaseForbiddenFlagId AND VatNumber = 'IT2338780691')
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber)
    VALUES (@NewPurchaseForbiddenFlagId, 'Fraud reseller LINK SRL', NULL, NULL, 'IT2338780691')
END