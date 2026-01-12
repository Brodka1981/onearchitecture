SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationEventParameters]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationEventParameters] (
		[NotificationEventID] [INT] NOT NULL, 
		[ParameterName] [VARCHAR] (50) NOT NULL, 
		[ParameterValue] [NVARCHAR] (MAX) NULL,
		[ToObfuscate] [BIT] NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL, 
		[CreatedBy] [NVARCHAR] (50) NOT NULL,
		CONSTRAINT [PK_NotificationEventParameters] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC, [ParameterName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	   ALTER TABLE [dbo].[NotificationEventParameters] WITH CHECK 
	ADD CONSTRAINT [FK_NotificationEventParameters_NotificationEvents] 
	   FOREIGN KEY ([NotificationEventID])
		REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])

	   ALTER TABLE [dbo].[NotificationEventParameters]
  CHECK CONSTRAINT [FK_NotificationEventParameters_NotificationEvents] 

END
GO

COMMIT
GO
