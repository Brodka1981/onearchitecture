SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplateVersions')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateVersions]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateVersions]
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID

		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END
	
	SELECT
		 [NotificationTemplateHistoryID]
		,[NotificationID]
		,[LanguageID]
		,[ChannelID]
		,[FormatID]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy]
		,[StatusID]
		,[Note]
	FROM [NotificationTemplateHistory]
	WHERE
		 [NotificationID] = @NotificationID AND 
		 [LanguageId] = @LanguageID AND 
		 [ChannelID] = @ChannelID
	ORDER BY [NotificationTemplateHistoryID] DESC

END
GO

COMMIT TRAN
GO
