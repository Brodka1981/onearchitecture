SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteNotificationTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteNotificationTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteNotificationTemplate]
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT,
	@Note NVARCHAR(250),
	@UserName NVARCHAR(50),
	@CheckScope BIT = 0,
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	IF NOT EXISTS(SELECT TOP 1 1 FROM [NotificationTemplates] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID AND [StatusID] != 4 /* Deleted */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
		RETURN;
	END


	DECLARE @ServiceTypeID INT, @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50)
	SELECT    @ServiceTypeID = n.[ServiceTypeID]
		  ,   @ServiceTypeCode = s.[ServiceTypeCode]
		  ,   @NotificationTypeCode = nt.[NotificationTypeCode]
	  FROM    [Notifications] n
INNER JOIN    [ServiceTypes] s
		ON  s.[ServiceTypeID] = n.[ServiceTypeID]
INNER JOIN    [NotificationTypes] nt
		ON nt.[NotificationTypeID] = n.[NotificationTypeID]
	 WHERE  n.[NotificationID] = @NotificationID


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY
		
		DELETE [UsedParameters] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
		DELETE [UsedResources] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
		DELETE [UsedSnippets] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID

		UPDATE [NotificationTemplates]
		   SET [StatusID] = 4 /* Deleted */
			 , [Note] = @Note
			 , [ModifiedBy] = @UserName
		   	 , [ModifiedOnUtc] = GETUTCDATE()
		 WHERE [NotificationID] = @NotificationID
		   AND [LanguageID] = @LanguageID
		   AND [ChannelID] = @ChannelID
		

		/* Insert record in History */
		EXEC [dbo].[USP_Notifications_InsertNotificationTemplateHistory] @NotificationID, @LanguageID, @ChannelID;

		DELETE [NotificationTemplateAttachments] WHERE [NotificationID] = @NotificationID AND [LanguageId] = @LanguageID AND [ChannelID] = @ChannelID


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetActiveReleasesXML](@ServiceTypeCode,@NotificationTypeCode);
		EXEC [dbo].[USP_Notifications_SetDevelopingReleases] @UserName, @UpdatedReleases OUTPUT;


		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO

COMMIT TRAN
GO
