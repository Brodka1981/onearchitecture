SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutRelease')
	DROP PROCEDURE [dbo].[USP_Notifications_PutRelease]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutRelease]
	@ReleaseID INT,
	@ReleaseName VARCHAR(100),
	@StatusID INT = NULL,
	@Description NVARCHAR(255),
	@ReleaseCode VARCHAR(50),
	@ExternalUrl NVARCHAR(1000),

	@UserName NVARCHAR(50)
AS
BEGIN
	
	IF NOT EXISTS(SELECT 1 FROM [Releases] WHERE [ReleaseID] = @ReleaseID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RELEASE|Release does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT 1 FROM [Releases] WHERE [ReleaseName] = @ReleaseName AND [ReleaseID] != @ReleaseID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RELEASE_NAME_ALREADY_EXISTS|Release already exists for the same name.', 16, 1);
		RETURN;
	END

	BEGIN TRY
		
		UPDATE [Releases]
		   SET [ReleaseName] = @ReleaseName
		      ,[StatusID] = ISNULL(@StatusID, [StatusID])
			  ,[Description] = @Description
			  ,[ReleaseCode] = @ReleaseCode
			  ,[ExternalUrl] = @ExternalUrl
			  ,[ModifiedOnUtc] = GETUTCDATE()
			  ,[ModifiedBy] = @UserName
		 WHERE [ReleaseID] = @ReleaseID

	END TRY
	BEGIN CATCH

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO

COMMIT TRAN
GO
