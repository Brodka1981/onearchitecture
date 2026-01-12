SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteNotificationTemplateDraft]
	@NotificationTemplateDraftID INT,

	@UserName NVARCHAR(50),
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @NotificationID INT, @CurrentStatus INT

	SELECT @NotificationID = [NotificationID], @CurrentStatus = [StatusID]
	  FROM [NotificationTemplateDrafts] 
	 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID


	IF (@NotificationID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT|Notification Template Draft does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


	IF (@CurrentStatus = 3 /* Approving */ OR @CurrentStatus = 4 /* Approved */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_NOT_ALLOWED|Notification Template Draft Status not allowed.', 16, 1);
		RETURN;
	END


	DELETE [NotificationTemplateDrafts] WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID

END
GO

COMMIT TRAN
GO
