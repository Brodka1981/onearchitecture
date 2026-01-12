SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutResource')
	DROP PROCEDURE [dbo].[USP_Notifications_PutResource]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutResource]
	@ResourceID INT,
	@ResourceName VARCHAR(50),
	@ResourceUrl NVARCHAR(1000),
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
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


	BEGIN TRANSACTION

	BEGIN TRY

		UPDATE   Resources
		   SET   ResourceName = @ResourceName
			   , ResourceUrl = @ResourceUrl
			   , ModifiedBy = @UserName
			   , ModifiedOnUtc = GETUTCDATE()
		 WHERE   ResourceID = @ResourceID


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetResourceActiveReleasesXML](@ResourceName);
		EXEC [dbo].[USP_Notifications_SetDevelopingReleases] @UserName, @UpdatedReleases OUTPUT;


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
