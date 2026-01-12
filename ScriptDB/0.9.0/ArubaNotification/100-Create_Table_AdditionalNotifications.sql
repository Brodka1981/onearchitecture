SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AdditionalNotifications]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[AdditionalNotifications](
	[AdditionalNotificationsID] [int] IDENTITY(1,1) NOT NULL,
	[MasterNotificationID] [int] NOT NULL,
	[AdditionalNotificationID] [int] NOT NULL,
	[MustHavePrvCons] [bit] NOT NULL,
	[ValidIf] [varchar](50) NULL,
	[NotValidIf] [varchar](50) NULL,
	[StartDate] [datetime] NOT NULL,
	[EndDate] [datetime] NOT NULL,
 CONSTRAINT [PK_AdditionalNotifications] PRIMARY KEY CLUSTERED 
(
	[AdditionalNotificationsID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_AdditionalNotifications_Notification_Additional')
BEGIN
    ALTER TABLE [dbo].[AdditionalNotifications]  WITH CHECK ADD  CONSTRAINT [FK_AdditionalNotifications_Notification_Additional] FOREIGN KEY([AdditionalNotificationID])
    REFERENCES [dbo].[Notification] ([NotificationID])

    ALTER TABLE [dbo].[AdditionalNotifications] CHECK CONSTRAINT [FK_AdditionalNotifications_Notification_Additional]
END 
GO

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_AdditionalNotifications_Notification_Master')
BEGIN
    ALTER TABLE [dbo].[AdditionalNotifications]  WITH CHECK ADD  CONSTRAINT [FK_AdditionalNotifications_Notification_Master] FOREIGN KEY([MasterNotificationID])
    REFERENCES [dbo].[Notification] ([NotificationID])

    ALTER TABLE [dbo].[AdditionalNotifications] CHECK CONSTRAINT [FK_AdditionalNotifications_Notification_Master]
END 
GO

COMMIT
GO
