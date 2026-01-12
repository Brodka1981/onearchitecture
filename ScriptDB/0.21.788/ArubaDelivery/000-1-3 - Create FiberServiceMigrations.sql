USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceMigrations')
BEGIN

	CREATE TABLE FiberServiceMigrations(
		FiberServiceMigrationId INT IDENTITY(1,1) NOT NULL,
		FiberServiceMigrationTypeId INT NOT NULL,
		CreatedOnUtc DATETIME NOT NULL,
		ModifiedOnUtc DATETIME NOT NULL,
		FiberServiceId INT NULL,
		OrderId INT NULL,
		CowCode VARCHAR(3) NULL,
		CorCode VARCHAR(12) NULL,
		CosCode VARCHAR(3) NULL,
		MigrationCodeChecksum CHAR(1) NULL,
		DirectoryNumbers VARCHAR(255) NULL,
		RequestOrderCode VARCHAR(18) NULL,
		SessionCode VARCHAR(255) NULL,
		OppositeOperatorCode VARCHAR(3) NULL,
		OppositeOperatorName NVARCHAR(255) NULL,
		RequestedOnUtc DATETIME NULL,
		VerificationDeadlineOnUtc DATETIME NULL,
		StateReasonCode VARCHAR(50) NULL,
		StateReasonMessage NVARCHAR(255) NULL,
		FiberServiceWorkOrderId INT NULL,
		MigrationAppointmentDate DATETIME NULL
	CONSTRAINT [PK_FiberServiceMigrations] PRIMARY KEY CLUSTERED (FiberServiceMigrationId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE FiberServiceMigrations WITH CHECK ADD CONSTRAINT FK_FiberServiceMigrations_FiberServiceMigrationTypes FOREIGN KEY(FiberServiceMigrationTypeId)
	REFERENCES FiberServiceMigrationTypes(FiberServiceMigrationTypeId)

	ALTER TABLE FiberServiceMigrations CHECK CONSTRAINT FK_FiberServiceMigrations_FiberServiceMigrationTypes


	ALTER TABLE FiberServiceMigrations WITH CHECK ADD CONSTRAINT FK_FiberServiceMigrations_FiberServices FOREIGN KEY(FiberServiceId)
	REFERENCES FiberServices(ServiceId)

	ALTER TABLE FiberServiceMigrations CHECK CONSTRAINT FK_FiberServiceMigrations_FiberServices


	ALTER TABLE FiberServiceMigrations WITH CHECK ADD CONSTRAINT FK_FiberServiceMigrations_FiberServiceWorkOrders FOREIGN KEY(FiberServiceWorkOrderId)
	REFERENCES FiberServiceWorkOrders(FiberServiceWorkOrderId)

	ALTER TABLE FiberServiceMigrations CHECK CONSTRAINT FK_FiberServiceMigrations_FiberServiceWorkOrders

END