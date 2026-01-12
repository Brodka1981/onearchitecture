SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DisconnectDevice')
	DROP PROCEDURE [dbo].[USP_Notifications_DisconnectDevice]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DisconnectDevice]
	@ServiceTypeID INT = NULL,
	@ServiceTypeCode VARCHAR(50) = NULL,
	@User NVARCHAR(100) = NULL,
	@DeviceID NVARCHAR(255) = NULL,
	@UserName NVARCHAR(50),
	@CheckScope BIT = 0
AS
BEGIN


	IF(@ServiceTypeID IS NULL)
	BEGIN
		SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
		IF (@ServiceTypeID IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
			RETURN;
		END
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END

	IF(@User IS NULL AND @DeviceID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_BAD_DEVICE_ID|Device id cannot be null or empty.', 16, 1);
		RETURN;
	END
	

	UPDATE  [UserDevices]
	   SET  [Connected] = 0
		   ,[ModifiedOnUtc] = GETUTCDATE()
		   ,[ModifiedBy] = @UserName
	 WHERE  [ServiceTypeID] = @ServiceTypeID
	   AND (@User IS NULL OR [User] = @User)
	   AND (@DeviceID IS NULL OR [DeviceID] = @DeviceID)

END
GO

COMMIT TRAN
GO
