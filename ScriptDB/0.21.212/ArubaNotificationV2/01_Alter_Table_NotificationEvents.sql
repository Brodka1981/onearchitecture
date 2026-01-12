SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO


/*
	Alter Table [NotificationEvents] 
	Add Columns [ContractCode] and [UniqueContextCode] in specific position
*/

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationEvents'
	AND COLUMN_NAME = 'ContractCode')
BEGIN
	
	BEGIN TRANSACTION
	
		CREATE TABLE [dbo].[Tmp_NotificationEvents]
			(
			[NotificationEventID] int NOT NULL IDENTITY (1, 1),
			[ServiceTypeCode] varchar(50) NOT NULL,
			[NotificationTypeCode] varchar(50) NOT NULL,
			[Priority] int NOT NULL,
			[MaxRetries] int NOT NULL,
			[CompanyID] int NULL,
			[CustomerID] int NULL,
			[OrderID] varchar(50) NULL,
			[ServiceID] int NULL,
			[ContractCode] varchar(50) NULL,
			[UniqueContextCode] varchar(50) NULL,
			[CustomInfo] nvarchar(MAX) NULL,
			[CreatedOnUtc] datetime NOT NULL,
			[CreatedBy] nvarchar(50) NOT NULL
			)  ON [PRIMARY]
			 TEXTIMAGE_ON [PRIMARY]
	
		ALTER TABLE [dbo].[Tmp_NotificationEvents] SET (LOCK_ESCALATION = TABLE)
	
		SET IDENTITY_INSERT [dbo].[Tmp_NotificationEvents] ON
	
		IF EXISTS(SELECT * FROM [dbo].[NotificationEvents])
		BEGIN
			INSERT INTO [dbo].[Tmp_NotificationEvents]
				  ([NotificationEventID], [ServiceTypeCode], [NotificationTypeCode], [Priority], [MaxRetries], [CompanyID], [CustomerID], [OrderID], [ServiceID], [CustomInfo], [CreatedOnUtc], [CreatedBy])
			SELECT [NotificationEventID], [ServiceTypeCode], [NotificationTypeCode], [Priority], [MaxRetries], [CompanyID], [CustomerID], [OrderID], [ServiceID], [CustomInfo], [CreatedOnUtc], [CreatedBy]
			FROM [dbo].[NotificationEvents] WITH (HOLDLOCK TABLOCKX)
		END
	
		SET IDENTITY_INSERT [dbo].[Tmp_NotificationEvents] OFF
	

		ALTER TABLE [dbo].[NotificationEventParameters]
		DROP CONSTRAINT [FK_NotificationEventParameters_NotificationEvents]
	
		ALTER TABLE [dbo].[DeliveryData]
		DROP CONSTRAINT [FK_DeliveryData_NotificationEvents]
	
		DROP TABLE [dbo].[NotificationEvents]
	
		EXECUTE sp_rename N'dbo.Tmp_NotificationEvents', N'NotificationEvents'
	
		ALTER TABLE [dbo].[NotificationEvents] ADD CONSTRAINT [PK_NotificationEvents] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC)
		WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	
	COMMIT


	BEGIN TRANSACTION
	
		ALTER TABLE [dbo].[DeliveryData] ADD CONSTRAINT [FK_DeliveryData_NotificationEvents]
		FOREIGN KEY ([NotificationEventID]) REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])
		ON UPDATE NO ACTION
		ON DELETE NO ACTION

		ALTER TABLE [dbo].[DeliveryData] SET (LOCK_ESCALATION = TABLE)
	
	COMMIT


	BEGIN TRANSACTION
	
		ALTER TABLE [dbo].[NotificationEventParameters] ADD CONSTRAINT [FK_NotificationEventParameters_NotificationEvents]
		FOREIGN KEY ([NotificationEventID]) REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])
		ON UPDATE NO ACTION
		ON DELETE NO ACTION

		ALTER TABLE [dbo].[NotificationEventParameters] SET (LOCK_ESCALATION = TABLE)
	
	COMMIT
END
GO


COMMIT
GO
