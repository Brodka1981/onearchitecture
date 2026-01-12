SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_CheckUserScope')
	DROP PROCEDURE [dbo].[USP_Notifications_CheckUserScope]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_CheckUserScope]
	@Username NVARCHAR(50),
	@ServiceTypeID INT
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [ServiceTypeUsers] WHERE [Username] = @Username AND [ServiceTypeID] = @ServiceTypeID) BEGIN
		RAISERROR('VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE|Service type not allowed for current user.', 16, 1)
		RETURN 0;
	END

	RETURN 1;
END
GO

COMMIT TRAN
GO
