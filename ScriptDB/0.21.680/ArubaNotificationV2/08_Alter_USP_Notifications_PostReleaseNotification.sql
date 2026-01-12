SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostReleaseNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_PostReleaseNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostReleaseNotification]
	@ReleaseID INT,
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50),

	@UserName NVARCHAR(50),

	@ID INT OUTPUT
AS
BEGIN

	DECLARE @StatusID INT;
	SELECT @StatusID = [StatusID] FROM [Releases] WHERE [ReleaseID] = @ReleaseID
	
	IF (@StatusID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RELEASE|Release does not exist.', 16, 1);
		RETURN;
	END

	IF (@StatusID != 1 /*Developing*/)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOT_ALLOWED_RELEASE_STATUS|Release must be in "Developing" status.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [NotificationTypes] WHERE [NotificationTypeCode] = @NotificationTypeCode)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT TOP 1 1 FROM [ReleaseNotifications] WHERE [ReleaseID] = @ReleaseID AND [ServiceTypeCode] = @ServiceTypeCode AND [NotificationTypeCode] = @NotificationTypeCode)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RELEASE_NOTIFICATION_ALREADY_EXISTS|Release notification already exists for the same service type and notification type.', 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT    TOP 1 1 
				 FROM    [ReleaseNotifications] rn 
		   INNER JOIN    [Releases] r ON r.[ReleaseID] = rn.[ReleaseID]
			    WHERE  r.[ReleaseID] != @ReleaseID
				  AND  r.[StatusID] != 4 /* Released */
				  AND  r.[StatusID] != 5 /* Aborted */
				  AND rn.[ServiceTypeCode] = @ServiceTypeCode 
				  AND rn.[NotificationTypeCode] = @NotificationTypeCode)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_RELEASE_NOTIFICATION_ALREADY_IN_UNRELEASED_RELEASE|There is already a release notification with the same service type and notification type in another unreleased release.', 16, 1);
		RETURN;
	END


	BEGIN TRY
		
		INSERT INTO  [ReleaseNotifications] (
				     [ReleaseID]
				    ,[ServiceTypeCode]
				    ,[NotificationTypeCode]
				    ,[CreatedOnUtc]
				    ,[CreatedBy]
				    )
			 VALUES (@ReleaseID
				    ,@ServiceTypeCode
				    ,@NotificationTypeCode
				    ,GETUTCDATE() --CreatedOnUtc
				    ,@UserName --CreatedBy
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
