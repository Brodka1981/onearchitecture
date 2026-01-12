USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceVoucherTypes WHERE Code = 'OpenFiberWhiteArea2024')
BEGIN
    INSERT INTO FiberServiceVoucherTypes (FiberServiceVoucherTypeId, Code)
    VALUES (3, 'OpenFiberWhiteArea2024')
END