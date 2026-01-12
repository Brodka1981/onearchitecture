USE [ArubaDelivery]
GO

DECLARE @ofConnectionTypeId INT = (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH')

-- FiberServices

UPDATE FiberServices
SET FiberServiceConnectionTypeId = @ofConnectionTypeId
WHERE FiberServiceConnectionTypeId IS NULL

UPDATE FiberServices
SET CosCode = 'OFA'
WHERE OFResourceId IS NOT NULL AND CosCode IS NULL


-- FiberServicePops

UPDATE FiberServicePops
SET FiberServiceConnectionTypeId = @ofConnectionTypeId
WHERE FiberServiceConnectionTypeId IS NULL


-- FiberServiceProfiles

UPDATE FiberServiceProfiles
SET FiberServiceConnectionTypeId = @ofConnectionTypeId,
    UserVlan = 835
WHERE FiberServiceConnectionTypeId IS NULL


-- FiberServiceEventTypes

UPDATE FiberServiceEventTypes
SET [Source] = 'ARU'
WHERE [Source] = 'OLO'

UPDATE FiberServiceEventTypes
SET [Source] = 'WHS'
WHERE [Source] = 'OF'