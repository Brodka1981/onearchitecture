USE [ArubaDelivery]
GO

-- FiberServiceSvlansProvisioning

DECLARE @index INT = 0

UPDATE FiberServiceSvlansProvisioning
SET @index = FiberServiceSvlanProvisioningId = @index + 1 
WHERE FiberServiceSvlanProvisioningId IS NULL
OPTION (MAXDOP 1)