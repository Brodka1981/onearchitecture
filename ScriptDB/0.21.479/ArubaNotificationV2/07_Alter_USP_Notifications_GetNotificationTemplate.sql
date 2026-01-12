SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplate]
	@NotificationID INT,
	@LanguageID INT, 
	@ChannelID INT,
	@CheckScope BIT = 0,
	@UserName NVARCHAR(50) = NULL
AS
BEGIN
	
	IF NOT EXISTS(SELECT TOP 1 1 FROM Notifications WHERE NotificationID = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM NotificationTemplates WHERE NotificationID = @NotificationID AND LanguageID = @LanguageID AND ChannelID = @ChannelID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
		RETURN;
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = ServiceTypeID FROM [Notifications] WHERE [NotificationID] = @NotificationID
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


	DECLARE @attachments NVARCHAR(MAX)
	/*
	Get Attachments XML for AttachmentsCollection object
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/AttachmentsCollection.cs)
	*/
	SELECT @attachments = (
		SELECT TOP 1 (
			SELECT [AttachmentPath] [Path]
			FROM [NotificationTemplateAttachments]
			WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
			FOR XML PATH('Attachment'), TYPE
		) FOR XML PATH('Items'), ROOT('AttachmentsCollection')
	);


	SELECT  [NotificationID]
		  , [LanguageID]
		  , [ChannelID]
		  , [FormatID]
		  , [TemplateTitle]
		  , [TemplateContent]
		  , @attachments Attachments
		  , [CreatedOnUtc]
		  , [CreatedBy]
		  , [ModifiedOnUtc]
		  , [ModifiedBy]
		  , [StatusID]
		  , [Note]
		  , [MasterTemplateID]
		  , CAST(
			 ISNULL(
				(SELECT TOP 1 1 FROM    [UsedResources] ur
						   LEFT JOIN    [Resources] r
								  ON  r.[ResourceName] = ur.[ResourceName]
							   WHERE ur.[NotificationID] = @NotificationID
								 AND ur.[LanguageID] = @LanguageID
								 AND ur.[ChannelID] = @ChannelID
								 AND  r.[ResourceID] IS NULL)
				, 0) 
			As BIT) As [WrongResources]
		  , CAST(
			 ISNULL(
				(SELECT TOP 1 1 FROM    [UsedParameters] up
						   LEFT JOIN    [Parameters] p 
								  ON  p.[NotificationID] = up.[NotificationID] 
								 AND  p.[ParameterName] = up.[ParameterName]
								 AND    (       up.[ParameterTypeID] = 0 
											AND  p.[ParameterTypeID] IN (1 /* String */, 2 /* Int */, 3 /* DateTime */, 4 /* Decimal */)
									  		 OR up.[ParameterTypeID] = p.[ParameterTypeID]
									    )
							   WHERE up.[NotificationID] = @NotificationID
								 AND up.[LanguageID] = @LanguageID
								 AND up.[ChannelID] = @ChannelID
								 AND  p.[NotificationID] IS NULL)
				, 0)
			As BIT) As [WrongParameters]
		  , CAST(
			 ISNULL(
				(SELECT TOP 1 1 FROM    [UsedSnippets] us
				    	   LEFT JOIN    [Snippets] s 
				    			  ON  s.[SnippetName] = us.[SnippetName]
								 AND  s.[Deleted] = 0
				    		   WHERE us.[NotificationID] = @NotificationID
								 AND us.[LanguageID] = @LanguageID
								 AND us.[ChannelID] = @ChannelID
				    			 AND (s.[SnippetID] IS NULL
								  OR  s.[Parameters] != us.[Parameters])
						)
				, 0)
			As BIT) As [WrongSnippets]
	  FROM  [NotificationTemplates]
	 WHERE  [NotificationID] = @NotificationID 
	   AND  [LanguageID] = @LanguageID 
	   AND  [ChannelID] = @ChannelID
END
GO

COMMIT TRAN
GO
