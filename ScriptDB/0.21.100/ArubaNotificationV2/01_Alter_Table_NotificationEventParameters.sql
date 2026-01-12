SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO


/*
	Alter Table [NotificationEventParameters] 
	Add Column [ParameterTypeID] in specific position
*/

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationEventParameters'
	AND COLUMN_NAME = 'ParameterTypeID')
BEGIN
	
	ALTER TABLE [dbo].[NotificationEventParameters]
	DROP CONSTRAINT [FK_NotificationEventParameters_NotificationEvents];

	
	CREATE TABLE [dbo].[Tmp_NotificationEventParameters] (
		[NotificationEventID] [INT] NOT NULL, 
		[ParameterName] [VARCHAR] (50) NOT NULL, 
		[ParameterValue] [NVARCHAR] (MAX) NULL,
		[ParameterTypeID] [INT] NOT NULL,
		[ToObfuscate] [BIT] NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL, 
		[CreatedBy] [NVARCHAR] (50) NOT NULL
	) ON [PRIMARY]



	IF EXISTS(SELECT * FROM [dbo].[NotificationEventParameters])
	BEGIN
		INSERT INTO [dbo].[Tmp_NotificationEventParameters] ([NotificationEventID],[ParameterName],[ParameterValue],[ParameterTypeID],[ToObfuscate],[CreatedOnUtc],[CreatedBy])
		SELECT [NotificationEventID],[ParameterName],[ParameterValue],1,[ToObfuscate],[CreatedOnUtc],[CreatedBy] FROM [dbo].[NotificationEventParameters]
	END
	
	DROP TABLE [dbo].[NotificationEventParameters];
	
	EXECUTE sp_rename N'dbo.Tmp_NotificationEventParameters', N'NotificationEventParameters';


	ALTER TABLE [dbo].[NotificationEventParameters] ADD CONSTRAINT [PK_NotificationEventParameters] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC, [ParameterName] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]



	ALTER TABLE [dbo].[NotificationEventParameters] WITH CHECK ADD CONSTRAINT [FK_NotificationEventParameters_NotificationEvents]
	FOREIGN KEY ([NotificationEventID]) REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])
	ALTER TABLE [dbo].[NotificationEventParameters] CHECK CONSTRAINT [FK_NotificationEventParameters_NotificationEvents]


	ALTER TABLE [dbo].[NotificationEventParameters] WITH CHECK ADD CONSTRAINT [FK_NotificationEventParameters_ParameterTypes]
	FOREIGN KEY ([ParameterTypeID]) REFERENCES [dbo].[ParameterTypes] ([ParameterTypeID])
	ALTER TABLE [dbo].[NotificationEventParameters] CHECK CONSTRAINT [FK_NotificationEventParameters_ParameterTypes]

END
GO


COMMIT
GO
