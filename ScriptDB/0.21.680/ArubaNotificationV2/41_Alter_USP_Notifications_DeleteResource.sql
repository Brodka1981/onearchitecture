SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteResource')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteResource]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteResource]
	@ResourceID INT,
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM [Resources] WHERE [ResourceID] = @ResourceID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RESOURCE|Resource does not exist.', 16, 1);
		RETURN;
	END


	DECLARE @ResourceName VARCHAR(50)
	SELECT @ResourceName = [ResourceName] FROM [Resources] WHERE [ResourceID] = @ResourceID
	

	BEGIN TRANSACTION

	BEGIN TRY

		DELETE [Resources] WHERE [ResourceID] = @ResourceID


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
