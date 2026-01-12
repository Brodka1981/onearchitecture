USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetTemplateDetails')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetTemplateDetails]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetTemplateDetails]	
	@NotificationId INT,
	@LanguageId INT,
	@ChannelId INT
AS
BEGIN

	SELECT [NotificationID],[LanguageID],[ChannelID],[TemplateContent],[TemplateTitle],[MailFormat],
				[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy]
      FROM [NotificationTemplate]
	 WHERE [NotificationID] = @NotificationId 
			AND [LanguageID] = @LanguageId 
			AND [ChannelID] = @ChannelId

END
GO

COMMIT TRAN
