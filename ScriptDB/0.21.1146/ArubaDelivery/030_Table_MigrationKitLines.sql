USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.MigrationKitLines') AND type = N'U')
BEGIN

	CREATE TABLE dbo.MigrationKitLines
	(
		MigrationKitLineId INT IDENTITY(1, 1) NOT NULL,
		MigrationKitListId INT NOT NULL,
		
		FiberServiceId INT NOT NULL,
		WorkOrderId INT NULL,
		
		RegionId INT NOT NULL,
		ProvinceCode VARCHAR(64) NOT NULL,
		Pop VARCHAR(100) NOT NULL,
		
		SourceKit VARCHAR(100) NOT NULL,
		SourceSvlan INT NOT NULL,
		SourceCvlan INT NOT NULL,
		
		TargetKit VARCHAR(100) NULL,
		TargetSvlan INT NULL,
		TargetCvlan INT NULL,

		CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE(),
		CreatedByUser VARCHAR(50) NOT NULL,
		LastModifiedOnUtc DATETIME NULL,
		LastModifiedByUser VARCHAR(50) NULL

		CONSTRAINT PK_MigrationKitLines PRIMARY KEY CLUSTERED (MigrationKitLineId ASC),

		CONSTRAINT FK_MigrationKitLines_MigrationKitListId FOREIGN KEY (MigrationKitListId) REFERENCES MigrationKitLists(MigrationKitListId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLines_FiberServiceId FOREIGN KEY (FiberServiceId) REFERENCES FiberServices(ServiceId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLines_WorkOrderId FOREIGN KEY (WorkOrderId) REFERENCES FiberServiceWorkOrders(FiberServiceWorkOrderId) ON UPDATE CASCADE ON DELETE NO ACTION,

		CONSTRAINT FK_MigrationKitLines_Pop FOREIGN KEY (Pop) REFERENCES FiberServicePops(Pop) ON UPDATE CASCADE ON DELETE NO ACTION,

		CONSTRAINT FK_MigrationKitLines_SourceKit FOREIGN KEY (Pop, SourceKit) REFERENCES FiberServiceKits(Pop, Kit) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLines_SourceSvlan FOREIGN KEY (Pop, SourceKit, SourceSvlan) REFERENCES FiberServiceSvlans(Pop, Kit, Svlan) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLines_SourceCvlan FOREIGN KEY (Pop, SourceKit, SourceSvlan, SourceCvlan) REFERENCES FiberServiceCvlans(Pop, Kit, Svlan, Cvlan) ON UPDATE CASCADE ON DELETE NO ACTION, 

		CONSTRAINT FK_MigrationKitLines_TargetKit FOREIGN KEY (Pop, TargetKit) REFERENCES FiberServiceKits(Pop, Kit) ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLines_TargetSvlan FOREIGN KEY (Pop, TargetKit, TargetSvlan) REFERENCES FiberServiceSvlans(Pop, Kit, Svlan) ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_MigrationKitLines_TargetCvlan FOREIGN KEY (Pop, TargetKit, TargetSvlan, TargetCvlan) REFERENCES FiberServiceCvlans(Pop, Kit, Svlan, Cvlan) ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO