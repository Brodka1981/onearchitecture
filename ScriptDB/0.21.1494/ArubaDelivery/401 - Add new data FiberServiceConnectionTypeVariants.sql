USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypeVariants WHERE Code = 'XGSPON_OF_FTTH')
BEGIN
    INSERT INTO FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId, Code, [Name])
    VALUES (5, 'XGSPON_OF_FTTH', 'XGSPON (OpenFiber FTTH)')
END