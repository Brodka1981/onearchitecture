SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostResource')
	DROP PROCEDURE [dbo].[USP_Notifications_PostResource]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostResource]
	@ResourceName VARCHAR(50),
	@ResourceUrl NVARCHAR(1000),
	@UserName NVARCHAR(50),
	@ID INT OUTPUT
AS
BEGIN
	
	IF EXISTS(SELECT * FROM Resources WHERE ResourceName = @ResourceName)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RESOURCE_ALREADY_EXISTS|Resource already exists.', 16, 1);
		RETURN;
	END

	INSERT INTO Resources (ResourceName, ResourceUrl, CreatedBy, CreatedOnUtc)
		 VALUES (@ResourceName, @ResourceUrl, @UserName, GETUTCDATE())

	SELECT @ID = SCOPE_IDENTITY()
END
GO

COMMIT TRAN
GO
