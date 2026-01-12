SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteReleaseNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteReleaseNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteReleaseNotification]
	@ReleaseNotificationID INT
AS
BEGIN
	
	DECLARE @ReleaseID INT, @StatusID INT;

	SELECT @ReleaseID = [ReleaseID] FROM [ReleaseNotifications] WHERE [ReleaseNotificationID] = @ReleaseNotificationID

	IF (@ReleaseID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RELEASE_NOTIFICATION|Release notification does not exist.', 16, 1);
		RETURN;
	END
	
	SELECT @StatusID = [StatusID] FROM [Releases] WHERE [ReleaseID] = @ReleaseID
	
	IF (@StatusID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RELEASE|Release does not exist.', 16, 1);
		RETURN;
	END

	IF (@StatusID != 1 /*Developing*/)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOT_ALLOWED_RELEASE_STATUS|Release must be in "Developing" status.', 16, 1);
		RETURN;
	END


	BEGIN TRY

		DELETE FROM [ReleaseNotifications] WHERE [ReleaseNotificationID] = @ReleaseNotificationID

	END TRY
	BEGIN CATCH

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO

COMMIT TRAN
GO
