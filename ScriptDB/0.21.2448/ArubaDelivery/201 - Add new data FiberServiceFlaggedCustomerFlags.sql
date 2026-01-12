USE [ArubaDelivery]
GO


IF NOT EXISTS(SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 8)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (8, 'SalesOperatorAccount', 'Used to prepare configured offers by selling operators')
END
