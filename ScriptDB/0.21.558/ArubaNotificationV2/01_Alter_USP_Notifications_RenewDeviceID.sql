SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_RenewDeviceID')
	DROP PROCEDURE [dbo].[USP_Notifications_RenewDeviceID]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_RenewDeviceID]
	@ServiceTypeCode VARCHAR(50),
	@DeviceID NVARCHAR(255),
	@NewDeviceID NVARCHAR(255),
	@UserName NVARCHAR(50)
AS
BEGIN
	
	DECLARE @ServiceTypeID INT = NULL,
			@Now DATETIME = GETUTCDATE();

	SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [UserDevices] WHERE [ServiceTypeID] = @ServiceTypeID AND [DeviceID] = @DeviceID AND [Connected] = 1)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CONNECTED_USERDEVICES|There are no connected User Devices.', 16, 1);
		RETURN;
	END

	UPDATE [UserDevices]
	   SET [DeviceID] = @NewDeviceID
		  ,[Connected] = 1
		  ,[LastAccessDateUtc] = @Now
		  ,[ModifiedOnUtc] = @Now
		  ,[ModifiedBy] = @UserName
	 WHERE [DeviceID] = @DeviceID
	   AND [ServiceTypeID] = @ServiceTypeID

END
GO

COMMIT TRAN
GO
