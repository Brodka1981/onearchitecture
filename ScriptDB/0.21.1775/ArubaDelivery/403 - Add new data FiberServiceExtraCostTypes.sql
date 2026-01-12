USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceExtraCostTypes WHERE FiberServiceExtraCostTypeId = 6)
BEGIN
    INSERT INTO FiberServiceExtraCostTypes (FiberServiceExtraCostTypeId, [Description], ProductCode, ApplyDuration, IsAccountable, ParentProductCode)
    VALUES (6, 'Router buyout', 'FIBER_EXTRA_ROUTERBUYOUT', 0, 1, NULL)
END