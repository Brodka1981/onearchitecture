SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplates')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplates]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplates]
	@NotificationIDs VARCHAR(MAX)
AS
BEGIN
	SELECT [NotificationID], [LanguageID], [ChannelID], [FormatID], 
			[CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]
	  FROM [NotificationTemplates]
	 WHERE [NotificationID] IN (SELECT ID  FROM fnSplitter(@NotificationIDs, '|'))
  ORDER BY [NotificationID], [LanguageID], [ChannelID]
END
GO

COMMIT TRAN
GO
