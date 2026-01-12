USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceConnectionTypeVariantId')
BEGIN
	ALTER TABLE FiberServices ADD FiberServiceConnectionTypeVariantId INT NULL
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceConnectionTypeVariants')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceConnectionTypeVariants FOREIGN KEY(FiberServiceConnectionTypeVariantId)
	REFERENCES FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceConnectionTypeVariants
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'EstimatedDownloadSpeed')
BEGIN
	ALTER TABLE FiberServices ADD EstimatedDownloadSpeed NVARCHAR(50) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'EstimatedUploadSpeed')
BEGIN
	ALTER TABLE FiberServices ADD EstimatedUploadSpeed NVARCHAR(50) NULL
END
