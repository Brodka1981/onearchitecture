SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutResource')
	DROP PROCEDURE [dbo].[USP_Notifications_PutResource]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutResource]
	@ResourceID INT,
	@ResourceName VARCHAR(50),
	@ResourceUrl NVARCHAR(1000),
	@UserName NVARCHAR(50)
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM Resources WHERE ResourceID = @ResourceID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RESOURCE|Resource does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT * FROM Resources WHERE ResourceName = @ResourceName AND ResourceID != @ResourceID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RESOURCE_ALREADY_EXISTS|Resource already exists.', 16, 1);
		RETURN;
	END


	UPDATE   Resources
	   SET   ResourceName = @ResourceName
		   , ResourceUrl = @ResourceUrl
		   , ModifiedBy = @UserName
		   , ModifiedOnUtc = GETUTCDATE()
	 WHERE   ResourceID = @ResourceID

END
GO

COMMIT TRAN
GO
