USE [ArubaDelivery]
GO

-- FiberServiceAdditionalServiceTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServiceTypes') AND [name] = 'IsExtraBandwidth')
BEGIN
	ALTER TABLE FiberServiceAdditionalServiceTypes ADD IsExtraBandwidth BIT NOT NULL DEFAULT(0)
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'ExtraBandwidthAdditionalServiceTypeId')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD ExtraBandwidthAdditionalServiceTypeId INT NULL
END