USE [ArubaDelivery]
GO

-- FiberServiceAdditionalServiceTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServiceTypes') AND [name] = 'IsExtraUpload')
BEGIN
	ALTER TABLE FiberServiceAdditionalServiceTypes ADD IsExtraUpload BIT NOT NULL DEFAULT(0)
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'MultiCos')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD MultiCos VARCHAR(50) NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'IsActive')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD IsActive BIT NOT NULL DEFAULT(1)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'ExtraUploadAdditionalServiceTypeId')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD ExtraUploadAdditionalServiceTypeId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes')
BEGIN
	ALTER TABLE FiberServiceProfiles WITH CHECK ADD CONSTRAINT FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes FOREIGN KEY(ExtraUploadAdditionalServiceTypeId)
	REFERENCES FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId)

	ALTER TABLE FiberServiceProfiles CHECK CONSTRAINT FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes
END