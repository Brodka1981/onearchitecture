SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostResource')
	DROP PROCEDURE [dbo].[USP_Notifications_PostResource]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostResource]
	@ResourceName VARCHAR(50),
	@ResourceUrl NVARCHAR(1000),
	@UserName NVARCHAR(50),
	@ID INT OUTPUT,
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	IF EXISTS(SELECT * FROM Resources WHERE ResourceName = @ResourceName)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RESOURCE_ALREADY_EXISTS|Resource already exists.', 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY
	
		INSERT INTO Resources (ResourceName, ResourceUrl, CreatedBy, CreatedOnUtc)
			 VALUES (@ResourceName, @ResourceUrl, @UserName, GETUTCDATE())

		SELECT @ID = SCOPE_IDENTITY()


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
