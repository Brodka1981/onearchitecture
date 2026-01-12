SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_InsertNotificationTemplateHistory')
	DROP PROCEDURE [dbo].[USP_Notifications_InsertNotificationTemplateHistory]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_InsertNotificationTemplateHistory]
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT
AS
BEGIN
	
	DECLARE @attachments NVARCHAR(MAX)

	/*
	Get Attachments XML for AttachmentsCollection object
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/AttachmentsCollection.cs)
	*/
	SELECT @attachments = (
		SELECT TOP 1 (
			SELECT [AttachmentPath] [Path]
			FROM [NotificationTemplateAttachments]
			WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @channelID
			FOR XML PATH('Attachment'), TYPE
		) FOR XML PATH('Items'), ROOT('AttachmentsCollection')
	);


   INSERT INTO [NotificationTemplateHistory] (
			   [NotificationID],
			   [LanguageID],
			   [ChannelID],
			   [FormatID],
			   [TemplateTitle],
			   [TemplateContent],
			   [CreatedOnUtc],
			   [CreatedBy],
			   [ModifiedOnUtc],
			   [ModifiedBy],
			   [StatusID],
			   [Note],
			   [Attachments],
			   [MasterTemplateID])
		SELECT
			   [NotificationID],
			   [LanguageID],
			   [ChannelID],
			   [FormatID],
			   [TemplateTitle],
			   [TemplateContent],
			   [CreatedOnUtc],
			   [CreatedBy],
			   [ModifiedOnUtc],
			   [ModifiedBy],
			   [StatusID],
			   [Note],
			   @attachments,
			   [MasterTemplateID]
		  FROM [NotificationTemplates]
		 WHERE [NotificationID] = @NotificationID
		   AND [LanguageID] = @LanguageID
		   AND [ChannelID] = @ChannelID


	RETURN 1;

END
GO

COMMIT TRAN
GO
