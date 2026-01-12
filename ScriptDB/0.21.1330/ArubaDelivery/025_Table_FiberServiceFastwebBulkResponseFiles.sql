USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceFastwebBulkResponseFiles') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceFastwebBulkResponseFiles
	(
		FiberServiceFastwebBulkResponseFileId INT NOT NULL IDENTITY(1, 1),
		FiberServiceFastwebBulkFileTypeId INT NOT NULL,

		FileName VARCHAR(100) NOT NULL,
		FileNamePrefix VARCHAR(100) NOT NULL,
		DownloadedAtUtc DATETIME NOT NULL DEFAULT (GETUTCDATE()),
		ProcessedAtUtc DATETIME NULL,
		ArchivedAtUtc DATETIME NULL,
		DeletedAtUtc DATETIME NULL,

		CONSTRAINT PK_FiberServiceFastwebBulkResponseFiles PRIMARY KEY CLUSTERED (FiberServiceFastwebBulkResponseFileId ASC),

		CONSTRAINT FK_FiberServiceFastwebBulkResponseFiles_FiberServiceFastwebBulkFileTypeId FOREIGN KEY (FiberServiceFastwebBulkFileTypeId) REFERENCES FiberServiceFastwebBulkFileTypes(FiberServiceFastwebBulkFileTypeId)
	) ON [PRIMARY]

END
GO
