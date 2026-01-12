SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplateDrafts')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateDrafts]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateDrafts]
	@NotificationID INT,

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


	SELECT d.[NotificationTemplateDraftID]
		  ,d.[NotificationID]
		  ,d.[LanguageID]
		  ,d.[ChannelID]
		  ,d.[FormatID]
		  ,d.[CreatedOnUtc]
		  ,d.[CreatedBy]
		  ,d.[ModifiedOnUtc]
		  ,d.[ModifiedBy]
		  ,d.[StatusID]
		  ,d.[Note]
		  ,d.[PostponedToUtc]
		  ,CAST(ISNULL((SELECT 1 FROM  fnSplitter(d.[UsedResources], '|') ur
				LEFT JOIN [Resources] r ON r.[ResourceName] = ur.[ID]
				WHERE r.[ResourceID] IS NULL)
		  , 0) As BIT) As [WrongResources]
		  ,CAST(ISNULL((SELECT 1 FROM fnSplitter(d.[UsedParameters], '|') up
				LEFT JOIN [Parameters] p ON p.[NotificationID] = d.[NotificationID] AND p.[ParameterName] = up.[ID]
				WHERE p.[NotificationID] IS NULL)
		  , 0) As BIT) As [WrongParameters]
	  FROM [NotificationTemplateDrafts] d
	 WHERE d.[NotificationID] = @NotificationID
  ORDER BY d.[NotificationID], d.[LanguageID], d.[ChannelID]


END
GO

COMMIT TRAN
GO
