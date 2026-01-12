USE [ArubaDelivery]
GO


DECLARE @NewPurchaseForbiddenFlagId INT = (SELECT FlagId FROM FiberServiceFlaggedCustomerFlags WHERE Code = 'AntiFraudNewPurchaseForbidden')

IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomers WHERE FlagId = @NewPurchaseForbiddenFlagId AND FiscalCode = 'FTCNTN%')
BEGIN
    INSERT INTO FiberServiceFlaggedCustomers(FlagId, Reason, ActiveToUtc, CustomerId, VatNumber, FiscalCode)
    VALUES (@NewPurchaseForbiddenFlagId, 'Fraud customer ANTONIO FATICATO', NULL, NULL, NULL, 'FTCNTN%')
END