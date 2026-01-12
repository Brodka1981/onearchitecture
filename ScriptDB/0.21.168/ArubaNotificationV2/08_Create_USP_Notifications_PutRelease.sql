SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutRelease')
	DROP PROCEDURE [dbo].[USP_Notifications_PutRelease]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutRelease]
	@ReleaseID INT,
	@ReleaseName VARCHAR(100),
	@StatusID INT = NULL,
	@ReleaseNumber VARCHAR(50),
	@Description NVARCHAR(255),
	@TestQueue INT,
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

	IF (@ReleaseNumber IS NOT NULL) AND EXISTS(SELECT 1 FROM [Releases] WHERE [ReleaseNumber] = @ReleaseNumber AND [ReleaseID] != @ReleaseID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RELEASE_NUMBER_ALREADY_EXISTS|Release already exists for the same release number.', 16, 1);
		RETURN;
	END


	BEGIN TRY
		
		UPDATE [Releases]
		   SET [ReleaseName] = @ReleaseName
		      ,[StatusID] = ISNULL(@StatusID, [StatusID])
			  ,[ReleaseNumber] = @ReleaseNumber
			  ,[Description] = @Description
			  ,[TestQueue] = @TestQueue
			  ,[ExternalUrl] = @ExternalUrl
			  --,[ReleasedOnUtc] = NULL
			  --,[CreatedOnUtc] = 
			  --,[CreatedBy] = 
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
