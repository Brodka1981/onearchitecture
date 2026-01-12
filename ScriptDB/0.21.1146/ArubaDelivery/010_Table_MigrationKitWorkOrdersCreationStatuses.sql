USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.MigrationKitWorkOrdersCreationStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.MigrationKitWorkOrdersCreationStatuses
	(
		MigrationKitWorkOrdersCreationStatusId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_MigrationKitWorkOrdersCreationStatuses PRIMARY KEY CLUSTERED (MigrationKitWorkOrdersCreationStatusId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.MigrationKitWorkOrdersCreationStatuses (MigrationKitWorkOrdersCreationStatusId, [Name]) VALUES
		(0, 'WorkOrdersNotCreated'),
		(1, 'WorkOrdersInCreation'),
		(2, 'WorkOrdersCreated');

END
GO