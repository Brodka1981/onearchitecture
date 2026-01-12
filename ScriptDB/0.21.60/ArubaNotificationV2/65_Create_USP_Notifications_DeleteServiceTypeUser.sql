SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteServiceTypeUser')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteServiceTypeUser]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteServiceTypeUser]
	@ServiceTypeUserID INT
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [ServiceTypeUsers] WHERE [ServiceTypeUserID] = @ServiceTypeUserID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_USER|Service Type User does not exist.', 16, 1);
		RETURN;
	END

	DELETE [ServiceTypeUsers] WHERE [ServiceTypeUserID] = @ServiceTypeUserID
END
GO

COMMIT TRAN
GO
