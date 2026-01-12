USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceOrderCustomerTypes WHERE FiberServiceOrderCustomerTypeId = 3)
BEGIN
    INSERT INTO FiberServiceOrderCustomerTypes(FiberServiceOrderCustomerTypeId, [Name])
    VALUES (3, 'PianetaFibra')
END