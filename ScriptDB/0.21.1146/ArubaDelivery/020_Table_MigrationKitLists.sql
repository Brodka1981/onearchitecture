USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.MigrationKitLists') AND type = N'U')
BEGIN

	CREATE TABLE dbo.MigrationKitLists
	(
		MigrationKitListId INT IDENTITY(1, 1) NOT NULL,
		
		[Name] VARCHAR(100) NOT NULL,
		FiberServiceProviderId INT NOT NULL,
		[Description] VARCHAR(100) NOT NULL,
		WorkOrdersCreationStatusId INT NOT NULL DEFAULT 0,
		SourceFileName VARCHAR(100) NOT NULL,
		
		CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE(),
		CreatedByUser VARCHAR(50) NOT NULL,
		LastModifiedOnUtc DATETIME NULL,
		LastModifiedByUser VARCHAR(50) NULL,
		IsDeleted BIT NOT NULL DEFAULT 0,

		CONSTRAINT PK_MigrationKitLists PRIMARY KEY CLUSTERED (MigrationKitListId ASC),

		CONSTRAINT FK_MigrationKitLists_FiberServiceProviderId FOREIGN KEY (FiberServiceProviderId) REFERENCES FiberServiceProviders(FiberServiceProviderId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLists_WorkOrdersCreationStatusId FOREIGN KEY (WorkOrdersCreationStatusId) REFERENCES MigrationKitWorkOrdersCreationStatuses(MigrationKitWorkOrdersCreationStatusId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO