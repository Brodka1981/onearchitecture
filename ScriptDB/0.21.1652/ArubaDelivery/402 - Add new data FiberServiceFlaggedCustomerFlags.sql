USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 3)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (3, 'PianetaFibraPurchaseAccount', 'Used to create purchase orders for Pianeta Fibra')
END