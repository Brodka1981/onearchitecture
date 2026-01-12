SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplates')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplates]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplates]
	@NotificationID INT
AS
BEGIN

	SELECT
		t.[NotificationID],
		t.[LanguageID],
		t.[ChannelID],
		t.[FormatID],
		t.[CreatedOnUtc],
		t.[CreatedBy],
		t.[ModifiedOnUtc],
		t.[ModifiedBy],
		t.[StatusID], 
		t.[Note],
		CAST(ISNULL((SELECT 1 FROM [UsedResources] ur
			LEFT JOIN [Resources] r ON r.[ResourceName] = ur.[ResourceName]
			WHERE ur.[NotificationID] = t.[NotificationID]
			AND ur.[LanguageID] = t.[LanguageID]
			AND ur.[ChannelID] = t.[ChannelID]
			AND r.[ResourceID] IS NULL)
		, 0) As BIT) As [WrongResources],
		CAST(ISNULL((SELECT 1 FROM [UsedParameters] up
			LEFT JOIN [Parameters] p ON p.[NotificationID] = up.[NotificationID] AND p.[ParameterName] = up.[ParameterName]
			WHERE up.[NotificationID] = t.[NotificationID]
			AND up.[LanguageID] = t.[LanguageID]
			AND up.[ChannelID] = t.[ChannelID]
			AND p.[NotificationID] IS NULL)
		, 0) As BIT) As [WrongParameters]
	FROM [NotificationTemplates] t
	WHERE [NotificationID] = @NotificationID
	ORDER BY t.[NotificationID], t.[LanguageID], t.[ChannelID]

END
GO

COMMIT TRAN
GO
