SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ReleaseNotifications]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[ReleaseNotifications] (
		[ReleaseNotificationID] [INT] IDENTITY(1,1) NOT NULL,
		[ReleaseID] [INT] NOT NULL,
		[ServiceTypeCode] [VARCHAR](50) NOT NULL,
		[NotificationTypeCode] [VARCHAR](50) NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		CONSTRAINT [PK_ReleaseNotifications] PRIMARY KEY CLUSTERED ([ReleaseNotificationID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_ReleaseNotifications] UNIQUE NONCLUSTERED ([ReleaseID] ASC, [ServiceTypeCode] ASC, [NotificationTypeCode] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[ReleaseNotifications] WITH CHECK ADD CONSTRAINT [FK_ReleaseNotifications_Releases] FOREIGN KEY ([ReleaseID])
	REFERENCES [dbo].[Releases] ([ReleaseID])
	ALTER TABLE [dbo].[ReleaseNotifications] CHECK CONSTRAINT [FK_ReleaseNotifications_Releases]
END
GO

COMMIT
GO
