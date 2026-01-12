USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FiberServiceConnectionTypeVariantId')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD FiberServiceConnectionTypeVariantId INT NULL
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FK_FiberServiceProfiles_FiberServiceConnectionTypeVariants')
BEGIN
	ALTER TABLE FiberServiceProfiles WITH CHECK ADD CONSTRAINT FK_FiberServiceProfiles_FiberServiceConnectionTypeVariants FOREIGN KEY(FiberServiceConnectionTypeVariantId)
	REFERENCES FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId)

	ALTER TABLE FiberServiceProfiles CHECK CONSTRAINT FK_FiberServiceProfiles_FiberServiceConnectionTypeVariants
END
