USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceFastwebBulkProvisionings') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceFastwebBulkProvisionings
	(
		ServiceId INT NOT NULL,
		OLORequestId VARCHAR(100) NOT NULL,

		WorkOrderId INT NOT NULL,

		FiberServiceFastwebBulkRequestFileId INT NULL,
		FiberServiceFastwebBulkResponseFileId INT NULL,

		CONSTRAINT PK_FiberServiceFastwebBulkProvisionings PRIMARY KEY CLUSTERED (ServiceId ASC, OLORequestId ASC),

		CONSTRAINT FK_FiberServiceFastwebBulkProvisionings_ServiceId FOREIGN KEY (ServiceId) REFERENCES FiberServices(ServiceId),
		CONSTRAINT FK_FiberServiceFastwebBulkProvisionings_FiberServiceFastwebBulkRequestFileId FOREIGN KEY (FiberServiceFastwebBulkRequestFileId) REFERENCES FiberServiceFastwebBulkRequestFiles(FiberServiceFastwebBulkRequestFileId),
		CONSTRAINT FK_FiberServiceFastwebBulkProvisionings_FiberServiceFastwebBulkResponseFileId FOREIGN KEY (FiberServiceFastwebBulkResponseFileId) REFERENCES FiberServiceFastwebBulkResponseFiles(FiberServiceFastwebBulkResponseFileId),
	) ON [PRIMARY];
	
END
GO
