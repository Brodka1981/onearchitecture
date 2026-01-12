SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteRelease')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteRelease]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteRelease]
	@ReleaseID INT
AS
BEGIN
	
	IF NOT EXISTS(SELECT 1 FROM [Releases] WHERE [ReleaseID] = @ReleaseID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RELEASE|Release does not exist.', 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY

		DELETE FROM [ReleaseNotifications] WHERE [ReleaseID] = @ReleaseID
		DELETE FROM [Releases] WHERE [ReleaseID] = @ReleaseID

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
