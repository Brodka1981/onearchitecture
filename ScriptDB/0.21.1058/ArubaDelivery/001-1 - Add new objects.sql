USE [ArubaDelivery]
GO

-- FiberServiceSvlansProvisioning

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceSvlansProvisioning') AND [name] = 'FiberServiceSvlanProvisioningId')
BEGIN
	ALTER TABLE FiberServiceSvlansProvisioning ADD FiberServiceSvlanProvisioningId INT NULL
END