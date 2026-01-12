SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationSenders')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationSenders]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationSenders]
	@NotificationID INT
AS
BEGIN
	
	SELECT
		 [NotificationSenderID]
		,[NotificationID]
		,[ProviderTypeID]
		,[Sender]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy]
	FROM [NotificationSenders]
	WHERE 	
		[NotificationID] = @NotificationID

END
GO

COMMIT TRAN
GO
