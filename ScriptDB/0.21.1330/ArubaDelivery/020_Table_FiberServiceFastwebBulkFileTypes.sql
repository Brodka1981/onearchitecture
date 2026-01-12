USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceFastwebBulkFileTypes') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceFastwebBulkFileTypes
	(
		FiberServiceFastwebBulkFileTypeId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_FiberServiceFastwebBulkFileTypes PRIMARY KEY CLUSTERED (FiberServiceFastwebBulkFileTypeId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.FiberServiceFastwebBulkFileTypes (FiberServiceFastwebBulkFileTypeId, [Name]) VALUES
		(1, 'OrderSendSuccess'),
		(2, 'OrderError'),
		(3, 'OrderSendError');
			
END
GO
