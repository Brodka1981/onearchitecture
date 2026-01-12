USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceExtraCostTypes WHERE FiberServiceExtraCostTypeId = 5)
BEGIN
    INSERT INTO FiberServiceExtraCostTypes (FiberServiceExtraCostTypeId, [Description], ProductCode, ApplyDuration, IsAccountable, ParentProductCode)
    VALUES (5, 'Xbox Game Pass Ultimate 3 months', 'FIBER_VOUCHER_XBOX3M', 0, 1, NULL)
END