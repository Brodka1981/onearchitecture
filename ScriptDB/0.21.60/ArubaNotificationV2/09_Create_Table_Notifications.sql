SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Notifications]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[Notifications](
		[NotificationID] [INT] IDENTITY(1,1) NOT NULL, 
		[ServiceTypeID] [INT] NOT NULL,
		[NotificationTypeID] [INT] NOT NULL,
		[Description] [NVARCHAR] (255) NOT NULL,
		[Priority] [int] NOT NULL,
		[MaxRetries] [int] NOT NULL,
		[Sender] [VARCHAR] (255) NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL, 
		[CreatedBy] [NVARCHAR] (50) NOT NULL, 
		[ModifiedOnUtc] [DATETIME] NULL, 
		[ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([NotificationID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY],
		CONSTRAINT [UK_Notifications] UNIQUE NONCLUSTERED ([ServiceTypeID] ASC, [NotificationTypeID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]

       ALTER TABLE [dbo].[Notifications] WITH CHECK 
	ADD CONSTRAINT [FK_Notifications_ServiceTypes] 
	   FOREIGN KEY ([ServiceTypeID])
		REFERENCES [dbo].[ServiceTypes] ([ServiceTypeID])

	   ALTER TABLE [dbo].[Notifications]
  CHECK CONSTRAINT [FK_Notifications_ServiceTypes] 

       ALTER TABLE [dbo].[Notifications] WITH CHECK 
	ADD CONSTRAINT [FK_Notifications_NotificationTypes] 
	   FOREIGN KEY ([NotificationTypeID])
		REFERENCES [dbo].[NotificationTypes] ([NotificationTypeID])

	   ALTER TABLE [dbo].[Notifications]
  CHECK CONSTRAINT [FK_Notifications_NotificationTypes] 

END
GO

COMMIT
GO
