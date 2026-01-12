SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostRelease')
	DROP PROCEDURE [dbo].[USP_Notifications_PostRelease]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostRelease]
	@ReleaseName VARCHAR(100),
	@StatusID INT = NULL,
	@Description NVARCHAR(255),
	@ReleaseCode VARCHAR(50),
	@ExternalUrl NVARCHAR(1000),

	@UserName NVARCHAR(50),

	@ID INT OUTPUT
AS
BEGIN
	
	IF EXISTS(SELECT 1 FROM [Releases] WHERE [ReleaseName] = @ReleaseName)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RELEASE_NAME_ALREADY_EXISTS|Release already exists for the same name.', 16, 1);
		RETURN;
	END

	BEGIN TRY

		INSERT INTO  [Releases] (
				     [ReleaseName]
					,[StatusID]
				    ,[Description]
				    ,[ReleaseCode]
				    ,[ExternalUrl]
					,[ScriptVersion]
				    ,[ReleasedOnUtc]
				    ,[CreatedOnUtc]
				    ,[CreatedBy]
				    ,[ModifiedOnUtc]
				    ,[ModifiedBy]
				    )
			 VALUES (@ReleaseName
					,ISNULL(@StatusID, 1 /* Developing */)
				    ,@Description
				    ,@ReleaseCode
				    ,@ExternalUrl
					,0 --ScriptVersion
				    ,NULL --ReleasedOnUtc
				    ,GETUTCDATE() --CreatedOnUtc
				    ,@UserName --CreatedBy
				    ,NULL --ModifiedOnUtc
				    ,NULL --ModifiedBy
				    )

		SELECT @ID = SCOPE_IDENTITY()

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
