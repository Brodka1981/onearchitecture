USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Helper tables

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'SYST_Sequences')
BEGIN

	CREATE TABLE SYST_Sequences(
		SequenceName VARCHAR(255) NOT NULL,
		CurrentValue INT NOT NULL,
	CONSTRAINT [PK_SYST_Sequences] PRIMARY KEY (SequenceName ASC))

END

-- Service tables

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ConnectivityServiceStatuses')
BEGIN

	CREATE TABLE ConnectivityServiceStatuses(
		ConnectivityServiceStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
	CONSTRAINT [PK_ConnectivityServiceStatuses] PRIMARY KEY (ConnectivityServiceStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceProfiles')
BEGIN

	CREATE TABLE FiberServiceProfiles(
		FiberServiceProfileId INT NOT NULL,
		OFProfile VARCHAR(20) NOT NULL,
		RadiusProfile VARCHAR(20) NOT NULL,
	CONSTRAINT [PK_FiberServiceProfiles] PRIMARY KEY (FiberServiceProfileId ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceTypes')
BEGIN

	CREATE TABLE FiberServiceTypes(
		Id INT NOT NULL,
		Code NVARCHAR(50) NOT NULL,
		[Description] NVARCHAR(150) NULL,
		DefaultProfileId INT NOT NULL
	CONSTRAINT [PK_FiberServiceTypes] PRIMARY KEY (Id ASC))

	ALTER TABLE FiberServiceTypes WITH CHECK ADD CONSTRAINT FK_FiberServiceTypes_FiberServiceProfiles FOREIGN KEY(DefaultProfileId)
	REFERENCES FiberServiceProfiles (FiberServiceProfileId)

	ALTER TABLE FiberServiceTypes CHECK CONSTRAINT FK_FiberServiceTypes_FiberServiceProfiles

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceWorkOrderStatuses')
BEGIN

	CREATE TABLE FiberServiceWorkOrderStatuses(
		FiberServiceWorkOrderStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
	CONSTRAINT [PK_FiberServiceWorkOrderStatuses] PRIMARY KEY (FiberServiceWorkOrderStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceWorkOrderTypes')
BEGIN

	CREATE TABLE FiberServiceWorkOrderTypes(
		FiberServiceWorkOrderTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
	CONSTRAINT [PK_FiberServiceWorkOrderTypes] PRIMARY KEY (FiberServiceWorkOrderTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceEventTypes')
BEGIN

	CREATE TABLE FiberServiceEventTypes(
		FiberServiceEventTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		[Source] VARCHAR(3) NOT NULL,
		Operation VARCHAR(150) NOT NULL,
	CONSTRAINT [PK_FiberServiceEventTypes] PRIMARY KEY (FiberServiceEventTypeId ASC))

END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServices')
BEGIN

	CREATE TABLE [dbo].[FiberServices](
		[ServiceId] [int] NOT NULL,
		[FiberServiceType] [int] NOT NULL,
		[ConnectivityServiceStatusId] [int] NOT NULL,
		[ProfileId] INT NULL,
		[OFResourceId] VARCHAR(50) NULL,
		[OFServiceId] VARCHAR(50) NULL,
		[Duration] [int] NOT NULL,
		[SubjectType] [int] NOT NULL,
		[FirstName] [nvarchar](150) NULL,
		[LastName] [nvarchar](150) NULL,
		[BusinessName] [nvarchar](150) NULL,
		[FiscalCode] [varchar](50) NULL,
		[VatNumber] [varchar](50) NULL,
		[CountryCode] [varchar](10) NOT NULL,
		[ProvinceCode] [varchar](2) NOT NULL,
		[PostalCode] [varchar](10) NOT NULL,
		[City] [varchar](150) NOT NULL,
		[Address] [varchar](150) NOT NULL,		
		[PhoneNumber] [varchar](50) NULL,
		[MobilePhoneNumber] [varchar](50) NULL,
		[Email] [varchar](50) NOT NULL,
		[ActivationBuildingId] [varchar](150) NOT NULL,
		[ActivationCity] [varchar](50) NULL,
		[ActivationAddress] [varchar](150) NULL,
		[ActivationAddressNumber] [varchar](20) NULL,
		[ActivationZipCode] [varchar](5) NULL,
		[ActivationProvinceCode] [varchar](5) NULL,
		[ActivationLineAddressNumberSecondary] [varchar](10) NULL,
		[ActivationAppointmentDate] [datetime] NOT NULL,
		[IsActivationAppointmentDateConfirmed] [bit] NOT NULL,
		[MigrationCode] [varchar](150) NULL,
		[Pop] [varchar](10) NULL,
		[Kit] [varchar](10) NULL,
		[Uvlan] [int] NULL,
		[Svlan] [int] NULL,
		[Cvlan] [int] NULL,
		[AutoRenewFrequency] int NULL,
		[IsProvisioningLockSet] BIT NOT NULL,
		[ProvisioningLockId] INT NOT NULL,
		[ProvisioningLockExpiresOnUtc] DATETIME NULL,
		[RadiusUserId] INT NULL,
	CONSTRAINT [PK_FiberServices] PRIMARY KEY CLUSTERED 
	(
		[ServiceId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	
	
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_OFResourceId ON FiberServices(OFResourceId)
	WHERE OFResourceId IS NOT NULL;

	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_OFServiceId ON FiberServices(OFServiceId)
	WHERE OFServiceId IS NOT NULL;

	ALTER TABLE [dbo].[FiberServices] WITH CHECK ADD CONSTRAINT [FK_FiberServices_FiberServices] FOREIGN KEY([ServiceId])
	REFERENCES [dbo].[Services] ([ServiceID])

	ALTER TABLE [dbo].[FiberServices] CHECK CONSTRAINT [FK_FiberServices_FiberServices]

	ALTER TABLE [dbo].[FiberServices] WITH CHECK ADD CONSTRAINT [FK_FiberServices_FiberServiceTypes] FOREIGN KEY([FiberServiceType])
	REFERENCES [dbo].[FiberServiceTypes] ([Id])

	ALTER TABLE [dbo].[FiberServices] CHECK CONSTRAINT [FK_FiberServices_FiberServiceTypes]

	ALTER TABLE [dbo].[FiberServices] WITH CHECK ADD CONSTRAINT [FK_FiberServices_ConnectivityServiceStatuses] FOREIGN KEY([ConnectivityServiceStatusId])
	REFERENCES [dbo].[ConnectivityServiceStatuses] ([ConnectivityServiceStatusId])

	ALTER TABLE [dbo].[FiberServices] CHECK CONSTRAINT [FK_FiberServices_ConnectivityServiceStatuses]

	ALTER TABLE [dbo].[FiberServices] WITH CHECK ADD CONSTRAINT [FK_FiberServices_FiberServiceProfiles] FOREIGN KEY([ProfileId])
	REFERENCES [dbo].[FiberServiceProfiles] ([FiberServiceProfileId])

	ALTER TABLE [dbo].[FiberServices] CHECK CONSTRAINT [FK_FiberServices_FiberServiceProfiles]

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceWorkOrders')
BEGIN

	CREATE TABLE FiberServiceWorkOrders(
		FiberServiceWorkOrderId INT IDENTITY(1,1) NOT NULL,
		FiberServiceWorkOrderTypeId INT NOT NULL,
		FiberServiceId INT NOT NULL,
		OrderCodeOLO VARCHAR(18) NOT NULL,
		OrderId INT NULL,
		StartDateUtc DATETIME NOT NULL,
		UpdateDateUtc DATETIME NOT NULL,
		EndDateUtc DATETIME NULL,
		CompletionDateUtc DATETIME NULL,
		FiberServiceWorkOrderStatusId INT NOT NULL,
		IsFinalized BIT NOT NULL,
		IsRadiusProcessed BIT NULL,
		IsAcsProcessed BIT NULL,
	CONSTRAINT [PK_FiberServiceWorkOrders] PRIMARY KEY CLUSTERED (FiberServiceWorkOrderId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE FiberServiceWorkOrders WITH CHECK ADD CONSTRAINT FK_FiberServiceWorkOrders_FiberServiceWorkOrderStatuses FOREIGN KEY(FiberServiceWorkOrderStatusId)
	REFERENCES FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId)

	ALTER TABLE FiberServiceWorkOrders CHECK CONSTRAINT FK_FiberServiceWorkOrders_FiberServiceWorkOrderStatuses

	ALTER TABLE FiberServiceWorkOrders WITH CHECK ADD CONSTRAINT FK_FiberServiceWorkOrders_FiberServiceWorkOrderTypes FOREIGN KEY(FiberServiceWorkOrderTypeId)
	REFERENCES FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId)

	ALTER TABLE FiberServiceWorkOrders CHECK CONSTRAINT FK_FiberServiceWorkOrders_FiberServiceWorkOrderTypes

	ALTER TABLE FiberServiceWorkOrders WITH CHECK ADD CONSTRAINT FK_FiberServiceWorkOrders_FiberServices FOREIGN KEY(FiberServiceId)
	REFERENCES [FiberServices] (ServiceId)

	ALTER TABLE FiberServiceWorkOrders CHECK CONSTRAINT FK_FiberServiceWorkOrders_FiberServices

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceOperations')
BEGIN

	CREATE TABLE FiberServiceOperations(
		FiberServiceOperationId INT IDENTITY(1,1) NOT NULL,
		FiberServiceWorkOrderId INT NOT NULL,
		FiberServiceEventTypeId INT NOT NULL,
		RequestDateUtc DATETIME NOT NULL,
		RequestNotificationId NVARCHAR(100) NULL,
		RequestNotificationDateUtc DATETIME NULL,
		RequestReasonCode VARCHAR(10) NULL,
		RequestReasonMessage NVARCHAR(255) NULL,
		RequestPayload NVARCHAR(MAX) NOT NULL,
		ResponseSuccess BIT NOT NULL,
		ResponseReasonCode VARCHAR(10) NULL,
		ResponseReasonMessage NVARCHAR(255) NULL,
		ResponsePayload NVARCHAR(MAX) NULL,
		ProcessingSessionId VARCHAR(50) NULL,
		ProcessingMessageId INT NULL,
		ProcessingDetails NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_FiberServiceOperations] PRIMARY KEY CLUSTERED (FiberServiceOperationId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE FiberServiceOperations WITH CHECK ADD CONSTRAINT FK_FiberServiceOperations_FiberServiceWorkOrders FOREIGN KEY(FiberServiceWorkOrderId)
	REFERENCES FiberServiceWorkOrders (FiberServiceWorkOrderId)

	ALTER TABLE FiberServiceOperations CHECK CONSTRAINT FK_FiberServiceOperations_FiberServiceWorkOrders

	ALTER TABLE FiberServiceOperations WITH CHECK ADD CONSTRAINT FK_FiberServiceOperations_FiberServiceEventTypes FOREIGN KEY(FiberServiceEventTypeId)
	REFERENCES FiberServiceEventTypes (FiberServiceEventTypeId)

	ALTER TABLE FiberServiceOperations CHECK CONSTRAINT FK_FiberServiceOperations_FiberServiceEventTypes

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServicePops')
BEGIN

	CREATE TABLE FiberServicePops(
		Pop VARCHAR(10) NOT NULL,
		CreatedOnUtc DATETIME NOT NULL,
	CONSTRAINT [PK_FiberServicePops] PRIMARY KEY (Pop))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceKits')
BEGIN

	CREATE TABLE FiberServiceKits(
		Pop VARCHAR(10) NOT NULL,
		Kit VARCHAR(10) NOT NULL,
		CreatedOnUtc DATETIME NOT NULL,
	CONSTRAINT [PK_FiberServiceKits] PRIMARY KEY (Pop, Kit))

	ALTER TABLE FiberServiceKits WITH CHECK ADD CONSTRAINT FK_FiberServiceKits_FiberServicePops FOREIGN KEY(Pop)
	REFERENCES FiberServicePops (Pop)

	ALTER TABLE FiberServiceKits CHECK CONSTRAINT FK_FiberServiceKits_FiberServicePops

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceSvlans')
BEGIN

	CREATE TABLE FiberServiceSvlans(
		Pop VARCHAR(10) NOT NULL,
		Kit VARCHAR(10) NOT NULL,
		Svlan INT NOT NULL,
		IsActive BIT NOT NULL,
		[Priority] INT NOT NULL,
		CreatedOnUtc DATETIME NOT NULL,
	CONSTRAINT [PK_FiberServiceSvlans] PRIMARY KEY (Pop, Kit, Svlan))

	ALTER TABLE FiberServiceSvlans WITH CHECK ADD CONSTRAINT FK_FiberServiceSvlans_FiberServicePops FOREIGN KEY(Pop)
	REFERENCES FiberServicePops (Pop)

	ALTER TABLE FiberServiceSvlans CHECK CONSTRAINT FK_FiberServiceSvlans_FiberServicePops

	ALTER TABLE FiberServiceSvlans WITH CHECK ADD CONSTRAINT FK_FiberServiceSvlans_FiberServiceKits FOREIGN KEY(Pop, Kit)
	REFERENCES FiberServiceKits (Pop, Kit)

	ALTER TABLE FiberServiceSvlans CHECK CONSTRAINT FK_FiberServiceSvlans_FiberServiceKits

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceCvlans')
BEGIN

	CREATE TABLE FiberServiceCvlans(
		Pop VARCHAR(10) NOT NULL,
		Kit VARCHAR(10) NOT NULL,
		Svlan INT NOT NULL,
		Cvlan INT NOT NULL,
		IsAvailable BIT NOT NULL,
	CONSTRAINT [PK_FiberServiceCvlans] PRIMARY KEY (Pop, Kit, Svlan, Cvlan))

	ALTER TABLE FiberServiceCvlans WITH CHECK ADD CONSTRAINT FK_FiberServiceCvlans_FiberServicePops FOREIGN KEY(Pop)
	REFERENCES FiberServicePops (Pop)

	ALTER TABLE FiberServiceCvlans CHECK CONSTRAINT FK_FiberServiceCvlans_FiberServicePops

	ALTER TABLE FiberServiceCvlans WITH CHECK ADD CONSTRAINT FK_FiberServiceCvlans_FiberServiceKits FOREIGN KEY(Pop, Kit)
	REFERENCES FiberServiceKits (Pop, Kit)

	ALTER TABLE FiberServiceCvlans CHECK CONSTRAINT FK_FiberServiceCvlans_FiberServiceKits

	ALTER TABLE FiberServiceCvlans WITH CHECK ADD CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans FOREIGN KEY(Pop, Kit, Svlan)
	REFERENCES FiberServiceSvlans (Pop, Kit, Svlan)

	ALTER TABLE FiberServiceCvlans CHECK CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans

END


-- ALTER TABLES

ALTER TABLE FiberServiceOperations ALTER COLUMN RequestPayload NVARCHAR(MAX) NULL

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE [Name] = N'RequestSuccess' AND Object_ID = Object_ID(N'FiberServiceOperations'))
	ALTER TABLE FiberServiceOperations ADD RequestSuccess BIT NULL

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE [Name] = N'ProcessingSuccess' AND Object_ID = Object_ID(N'FiberServiceOperations'))
	ALTER TABLE FiberServiceOperations ADD ProcessingSuccess BIT NULL

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE [Name] = N'ProcessingManualExecution' AND Object_ID = Object_ID(N'FiberServiceOperations'))
	ALTER TABLE FiberServiceOperations ADD ProcessingManualExecution BIT NULL

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE [Name] = N'ProcessingAttempt' AND Object_ID = Object_ID(N'FiberServiceOperations'))
	ALTER TABLE FiberServiceOperations ADD ProcessingAttempt INT NULL

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE [Name] = N'RequestContent' AND Object_ID = Object_ID(N'FiberServiceOperations'))
	ALTER TABLE FiberServiceOperations ADD RequestContent NVARCHAR(MAX) NULL

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE [Name] = N'ResponseContent' AND Object_ID = Object_ID(N'FiberServiceOperations'))
	ALTER TABLE FiberServiceOperations ADD ResponseContent NVARCHAR(MAX) NULL

GO

UPDATE FiberServiceOperations
SET RequestSuccess = 1
WHERE RequestSuccess IS NULL

UPDATE FiberServiceOperations
SET ProcessingSuccess = 1
WHERE ProcessingSuccess IS NULL

UPDATE FiberServiceOperations
SET ProcessingManualExecution = 0
WHERE ProcessingManualExecution IS NULL
	
UPDATE FiberServiceOperations
SET ProcessingAttempt = 1
WHERE ProcessingAttempt IS NULL


ALTER TABLE FiberServiceOperations ALTER COLUMN RequestSuccess BIT NOT NULL
ALTER TABLE FiberServiceOperations ALTER COLUMN ProcessingSuccess BIT NOT NULL
ALTER TABLE FiberServiceOperations ALTER COLUMN ProcessingManualExecution BIT NOT NULL
ALTER TABLE FiberServiceOperations ALTER COLUMN ProcessingAttempt INT NOT NULL	