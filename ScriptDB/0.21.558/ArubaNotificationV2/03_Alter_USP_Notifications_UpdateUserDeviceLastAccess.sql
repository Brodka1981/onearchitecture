SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_UpdateUserDeviceLastAccess')
	DROP PROCEDURE [dbo].[USP_Notifications_UpdateUserDeviceLastAccess]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_UpdateUserDeviceLastAccess]
	@ServiceTypeID INT,
	@DeviceID NVARCHAR(255),
	@UserName NVARCHAR(50)
AS
BEGIN
	
	DECLARE @Now DATETIME = GETUTCDATE();
	
	  UPDATE [UserDevices]
		 SET [LastAccessDateUtc] = @Now
			,[ModifiedOnUtc] = @Now
			,[ModifiedBy] = @UserName
	   WHERE [ServiceTypeID] = @ServiceTypeID
		 AND [DeviceID] = @DeviceID
		 AND [Connected] = 1

END
GO

COMMIT TRAN
GO
