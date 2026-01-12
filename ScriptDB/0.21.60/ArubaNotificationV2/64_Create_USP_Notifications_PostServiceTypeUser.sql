SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostServiceTypeUser')
	DROP PROCEDURE [dbo].[USP_Notifications_PostServiceTypeUser]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostServiceTypeUser]
	@ServiceTypeID INT,
	@UserName NVARCHAR(50),
	@CreatedBy NVARCHAR(50),
	@ID INT OUTPUT
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT * FROM [ServiceTypeUsers] WHERE Username = @UserName AND ServiceTypeID = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_USER_ALREADY_EXISTS|Service type user already exists.', 16, 1);
		RETURN;
	END

	INSERT INTO ServiceTypeUsers(ServiceTypeID, Username, CreatedOnUtc, CreatedBy)
	     VALUES (@ServiceTypeID, @UserName, GETUTCDATE(), @CreatedBy)

	SELECT @ID = SCOPE_IDENTITY()
END
GO

COMMIT TRAN
GO
