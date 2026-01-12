USE [ArubaNotification]
GO
/****** Object:  StoredProcedure [dbo].[GetNotificationTemplate]    Script Date: 13/05/2016 10:57:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationTemplateAttachments')
	DROP PROCEDURE [dbo].[GetNotificationTemplateAttachments]
GO

CREATE PROCEDURE [dbo].[GetNotificationTemplateAttachments]
	@NotificationID int, 
	@LanguageID int,
	@ChannelID int
AS 
BEGIN

   SELECT 
       [NotificationTemplateAttachmentsID]
      ,[NotificationID]
      ,[LanguageID]
      ,[ChannelID]
      ,[AttachmentFileName]
  FROM [dbo].[NotificationTemplateAttachments]
    WHERE NotificationID = @NotificationID
	AND LanguageID = @LanguageID
	AND ChannelID = @ChannelID
END

GO

COMMIT TRAN
