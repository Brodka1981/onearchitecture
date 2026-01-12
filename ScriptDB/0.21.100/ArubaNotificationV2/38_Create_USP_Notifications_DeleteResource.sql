SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteResource')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteResource]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteResource]
	@ResourceID INT
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM [Resources] WHERE [ResourceID] = @ResourceID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RESOURCE|Resource does not exist.', 16, 1);
		RETURN;
	END


	DELETE [Resources] WHERE [ResourceID] = @ResourceID

END
GO

COMMIT TRAN
GO
