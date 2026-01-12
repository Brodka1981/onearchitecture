USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceFastwebBulkRequestFiles') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceFastwebBulkRequestFiles
	(
		FiberServiceFastwebBulkRequestFileId INT NOT NULL IDENTITY(1, 1),

		FileName VARCHAR(100) NOT NULL,
		FileNamePrefix VARCHAR(100) NOT NULL,
		ExportedAtUtc DATETIME NOT NULL DEFAULT (GETUTCDATE()),
		UploadedAtUtc DATETIME NULL,
		ArchivedAtUtc DATETIME NULL,
		DeletedAtUtc DATETIME NULL,

		CONSTRAINT PK_FiberServiceFastwebBulkRequestFiles PRIMARY KEY CLUSTERED (FiberServiceFastwebBulkRequestFileId ASC)
	) ON [PRIMARY]

END
GO
