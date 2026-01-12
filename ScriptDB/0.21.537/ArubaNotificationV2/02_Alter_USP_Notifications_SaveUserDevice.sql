SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_SaveUserDevice')
	DROP PROCEDURE [dbo].[USP_Notifications_SaveUserDevice]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_SaveUserDevice]
	@ServiceTypeCode VARCHAR(50),
	@User NVARCHAR(100),
	@DeviceID NVARCHAR(255),
	@ExternalReference NVARCHAR(50),
	@OsType NVARCHAR(50),
	@OsVersion NVARCHAR(50),
	@LanguageIsoCode VARCHAR(8),
	@AppVersion NVARCHAR(50),
	@UserAgent NVARCHAR(MAX),
	@UserName NVARCHAR(50)
AS
BEGIN
	
	DECLARE @UserDeviceID INT = NULL,
			@Connected BIT = NULL,
			@ServiceTypeID INT = NULL,
			@LanguageID INT = NULL,
			@Now DATETIME = GETUTCDATE();


	SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END


	DECLARE @RC INT
	EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
	IF(@RC=0) RETURN;


	SELECT TOP 1 @LanguageID = [LanguageID] FROM [Languages] WHERE [IsoCode] = @LanguageIsoCode
	IF (@LanguageID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_LANGUAGE|Language does not exist.', 16, 1);
		RETURN;
	END


	SELECT TOP 1 @UserDeviceID = [UserDeviceID], @Connected = [Connected] FROM [UserDevices] WHERE [ServiceTypeID] = @ServiceTypeID AND [User] = @User AND [DeviceID] = @DeviceID
	IF (@UserDeviceID IS NULL)
	BEGIN
		
		INSERT INTO [UserDevices]
				   ([ServiceTypeID]
				   ,[User]
				   ,[DeviceID]
				   ,[ExternalReference]
				   ,[OsType]
				   ,[OsVersion]
				   ,[LanguageID]
				   ,[Connected]
				   ,[LastAccessDateUtc]
				   ,[AppVersion]
				   ,[UserAgent]
				   ,[CreatedOnUtc]
				   ,[CreatedBy])
			 VALUES
				   (@ServiceTypeID
				   ,@User
				   ,@DeviceID
				   ,@ExternalReference
				   ,@OsType
				   ,@OsVersion
				   ,@LanguageID
				   ,1
				   ,@Now
				   ,@AppVersion
				   ,@UserAgent
				   ,@Now
				   ,@UserName)
	END
	ELSE
	BEGIN
		
		UPDATE [UserDevices]
		   SET [ExternalReference] = @ExternalReference
			  ,[OsType] = @OsType
			  ,[OsVersion] = @OsVersion
			  ,[LanguageID] = @LanguageID
			  ,[Connected] = 1
			  ,[LastAccessDateUtc] = @Now
			  ,[AppVersion] = @AppVersion
			  ,[UserAgent] = @UserAgent
			  ,[CreatedOnUtc] = CASE WHEN @Connected = 0 THEN @Now ELSE [CreatedOnUtc] END
			  ,[CreatedBy] = CASE WHEN @Connected = 0 THEN @UserName ELSE [CreatedBy] END
			  ,[ModifiedOnUtc] = @Now
			  ,[ModifiedBy] = @UserName
		 WHERE [UserDeviceID] = @UserDeviceID
	END

END
GO

COMMIT TRAN
GO
