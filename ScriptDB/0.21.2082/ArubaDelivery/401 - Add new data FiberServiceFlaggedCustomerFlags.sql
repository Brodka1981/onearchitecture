USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 4)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (4, 'AntiFraudNewPurchaseAllowed', 'Used to selectively override a more generic AntiFraudNewPurchaseForbidden flag')
END