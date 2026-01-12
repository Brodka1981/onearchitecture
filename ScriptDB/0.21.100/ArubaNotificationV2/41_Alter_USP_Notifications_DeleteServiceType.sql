SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteServiceType')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteServiceType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteServiceType]
	@ServiceTypeID INT
AS
BEGIN
	
	IF(@ServiceTypeID = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_CANNOT_DELETE_COMMON_SERVICE_TYPE|Cannot delete "_COMMON_" Service Type.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

    IF EXISTS(SELECT * FROM [ServiceTypeUsers] WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
         RAISERROR('VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_SERVICE_TYPE_USER_EXIST|Cannot delete Service Type because Service Type User still exists.', 16, 1);
         RETURN;
    END

	IF EXISTS(SELECT * FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
         RAISERROR('VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_NOTIFICATION_EXIST|Cannot delete Service Type because notifications with this service type still exist.', 16, 1);
         RETURN;
    END

	BEGIN TRANSACTION
	BEGIN TRY
		DELETE [ServiceTypeProviders] WHERE [ServiceTypeID] = @ServiceTypeID
		DELETE [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID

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
