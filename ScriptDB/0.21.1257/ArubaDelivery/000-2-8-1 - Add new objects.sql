USE [ArubaDelivery]
GO

-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes')
BEGIN
	ALTER TABLE FiberServiceProfiles WITH CHECK ADD CONSTRAINT FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes FOREIGN KEY(ExtraBandwidthAdditionalServiceTypeId)
	REFERENCES FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId)

	ALTER TABLE FiberServiceProfiles CHECK CONSTRAINT FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes
END