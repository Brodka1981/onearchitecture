
USE [ArubaNotificationV2];
PRINT 'Updating to manage HMS provider';

DECLARE @TransactionName nvarchar(100) = 'Script_PushProviders' ;
DECLARE @RetErrorMsg	nvarchar(1000) ; 

BEGIN TRANSACTION @TransactionName
BEGIN TRY
---------------- TRY -------------------
--- Create PushProviders table

	IF (EXISTS (SELECT * 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_NAME = 'PushProviders'))
		BEGIN
			PRINT ' - PushProviders table already exists'
		END
	ELSE
		BEGIN
			PRINT ' - Creating PushProviders table'
			CREATE TABLE PushProviders (
				PushProviderID INT PRIMARY KEY,
				PushProviderName  VARCHAR (255)
			)
		END

		
--- Insert values in PushProviders table

	IF EXISTS (SELECT * FROM PushProviders WHERE PushProviderID = 1 )
			PRINT ' - Value 1 - FCM already exists'
	ELSE
		BEGIN 
			PRINT ' - Inserting value 1 - FCM '
			INSERT INTO PushProviders([PushProviderID],[PushProviderName]) 
			VALUES (1,'FCM')
		END
	IF EXISTS (SELECT * FROM PushProviders WHERE PushProviderID = 2 )
			PRINT ' - Value 2 - HMS already exists'
	ELSE
		BEGIN 
			PRINT ' - Inserting value 2 - HMS '
			INSERT INTO PushProviders([PushProviderID],[PushProviderName]) 
			VALUES (2,'HMS')
		END


--- Insert PushProviderID column in Userdevices

	IF EXISTS(SELECT 1 FROM sys.columns 
			  WHERE NAME = N'PushProviderID'
			  AND Object_ID = Object_ID(N'UserDevices'))
		BEGIN
			PRINT 'PushProviderID column already exists in Userdevices table'
		END
	ELSE
		BEGIN
			PRINT 'Adding PushProviderID column in Userdevices table'
			ALTER TABLE [UserDevices] 
			ADD PushProviderID INT NOT NULL DEFAULT(1) FOREIGN KEY REFERENCES PushProviders(PushProviderID)
		END
		
--- Update DeliveryProviderTypes ProviderName
	IF (EXISTS (SELECT * FROM [DeliveryProviderTypes] WHERE ProviderName = 'FCM' ))      
		BEGIN
			PRINT 'Updating ProviderName value from FCM to Push'
			UPDATE DeliveryProviderTypes SET ProviderName = 'Push' WHERE ProviderName = 'FCM'
		END 
	ELSE
		BEGIN
			PRINT 'Delivery provider with name FCM was not found'
		END	

--- Update UserDevices Constraints 

	PRINT 'UserDevices add constraint PushProviderID.'
	ALTER TABLE [UserDevices] DROP CONSTRAINT [UK_UserDevices];
	ALTER TABLE [dbo].[UserDevices] ADD  CONSTRAINT [UK_UserDevices] UNIQUE NONCLUSTERED 
	(
		[ServiceTypeID] ASC,
		[User] ASC,
		[DeviceID] ASC,
		[PushProviderID] ASC
	)
--- Update DeliveryProvider ProviderConfig

	
	
	DECLARE @Header NVARCHAR(255) = N'{"FCM":{"Enabled": true,'
	DECLARE @Footer NVARCHAR(255) = N',"HMS":{"Enabled":false}}'
	
	PRINT 'Updating ProviderConfig values in DeliveryProviders'
	UPDATE DeliveryProviders 
		SET 
			DeliveryProviders.ProviderConfig = temp.ProviderConfig
		FROM DeliveryProviders RIGHT JOIN
		(
			SELECT  ProviderID AS ID,
				@Header+								-- Header
				SUBSTRING(
					ProviderConfig,
					CHARINDEX('{',ProviderConfig) +1,	-- Get ProviderConfig without the first '{'
					LEN(ProviderConfig) -1 
					)+
				@Footer									-- Footer
				as  ProviderConfig 
			FROM DeliveryProviders
			WHERE 1 = 1
				AND ProviderTypeID = 3 
				AND ProviderConfig NOT LIKE '%"HMS"%'
		) temp
			ON DeliveryProviders.ProviderID = temp.ID





	
---------------- END TRY -------------------

COMMIT TRANSACTION @TransactionName ;
END TRY
BEGIN CATCH 
	ROLLBACK TRANSACTION @TransactionName
	SET @RetErrorMsg = ' > ' + ERROR_MESSAGE()
	PRINT @RetErrorMsg
END CATCH 

GO


--- Update USP_Notifications_SaveUserDevice
PRINT 'Updating [USP_Notifications_SaveUserDevice]';
GO

ALTER PROCEDURE [dbo].[USP_Notifications_SaveUserDevice]
	@ServiceTypeCode VARCHAR(50),
	@User NVARCHAR(100),
	@DeviceID NVARCHAR(255),
	@ExternalReference NVARCHAR(50),
	@OsType NVARCHAR(50),
	@OsVersion NVARCHAR(50),
	@LanguageIsoCode VARCHAR(8),
	@AppVersion NVARCHAR(50),
	@UserAgent NVARCHAR(MAX),
	@UserName NVARCHAR(50),
	@ProviderName NVARCHAR(50)
AS
BEGIN
	
	DECLARE @UserDeviceID INT = NULL,
			@Connected BIT = NULL,
			@ServiceTypeID INT = NULL,
			@LanguageID INT = NULL,
			@Now DATETIME = GETUTCDATE(),
			@PushProviderId INT = NULL;


	SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] 
		FROM [ServiceTypes] 
		WHERE [ServiceTypeCode] = @ServiceTypeCode;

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

	DECLARE @ProviderNameLen INT;
	SET @ProviderNameLen = LEN(ISNULL(LTRIM(RTRIM(@ProviderName)), ''));
	IF (@ProviderNameLen = 0)
		BEGIN
			SET @PushProviderId = 1;
		END
	ELSE
		BEGIN
			SELECT TOP 1 @PushProviderId = [PushProviderID] FROM [PushProviders] WHERE [PushProviderName] = @ProviderName
			IF (@PushProviderId IS NULL)
			BEGIN
				RAISERROR('VLD_NOTIFICATION_NON_EXISTING_PUSH_PROVIDER|Provider name does not exist.', 16, 1);
				RETURN;
			END
		END

	SELECT TOP 1 @UserDeviceID = [UserDeviceID], @Connected = [Connected] 
		FROM [UserDevices] 
		WHERE [ServiceTypeID] = @ServiceTypeID 
			AND [User] = @User 
			AND [DeviceID] = @DeviceID
			AND [PushProviderID] = @PushProviderId;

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
				   ,[CreatedBy]
				   ,[PushProviderID])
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
				   ,@UserName
				   ,@PushProviderId)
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

--- Update USP_Notifications_RenewDeviceID
PRINT 'Updating [USP_Notifications_RenewDeviceID]';
GO
ALTER PROCEDURE [dbo].[USP_Notifications_RenewDeviceID]
	@ServiceTypeCode VARCHAR(50),
	@DeviceID NVARCHAR(255),
	@NewDeviceID NVARCHAR(255),
	@UserName NVARCHAR(50),
	@ProviderName NVARCHAR(50)

AS
BEGIN
	
	DECLARE @ServiceTypeID INT = NULL,
			@Now DATETIME = GETUTCDATE(),
			@PushProviderId INT = NULL;

	SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END
	
	DECLARE @ProviderNameLen INT;
	SET @ProviderNameLen = LEN(ISNULL(LTRIM(RTRIM(@ProviderName)), ''));
	IF (@ProviderNameLen = 0)
		BEGIN
			SET @PushProviderId = 1;
		END
	ELSE
		BEGIN
			SELECT TOP 1 @PushProviderId = [PushProviderID] FROM [PushProviders] WHERE [PushProviderName] = @ProviderName
			IF (@PushProviderId IS NULL)
			BEGIN
				RAISERROR('VLD_NOTIFICATION_NON_EXISTING_PUSH_PROVIDER|Provider name does not exist.', 16, 1);
				RETURN;
			END
		END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [UserDevices] WHERE [ServiceTypeID] = @ServiceTypeID AND [DeviceID] = @DeviceID AND [Connected] = 1 AND [PushProviderID] = @PushProviderId)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CONNECTED_USERDEVICES|There are no connected User Devices.', 16, 1);
		RETURN;
	END

	UPDATE [UserDevices]
	   SET [DeviceID] = @NewDeviceID
		  ,[Connected] = 1
		  ,[LastAccessDateUtc] = @Now
		  ,[ModifiedOnUtc] = @Now
		  ,[ModifiedBy] = @UserName
	 WHERE [DeviceID] = @DeviceID		
	   AND [ServiceTypeID] = @ServiceTypeID		
	   AND [PushProviderID] = @PushProviderId

END
GO

--- Update USP_Notifications_DisconnectDevice
PRINT 'Updating [[USP_Notifications_DisconnectDevice]]';
GO
ALTER PROCEDURE [dbo].[USP_Notifications_DisconnectDevice]
	@ServiceTypeID INT = NULL,
	@ServiceTypeCode VARCHAR(50) = NULL,
	@User NVARCHAR(100) = NULL,
	@DeviceID NVARCHAR(255) = NULL,
	@UserName NVARCHAR(50),
	@CheckScope BIT = 0,
	@ProviderName NVARCHAR(50),
	@ConnectedUserDevices INT OUTPUT
AS
BEGIN
	SET @User = LTRIM(RTRIM(@User))
	SET @DeviceID = LTRIM(RTRIM(@DeviceID))
	DECLARE @userLength int= Len(ISNULL(@User, '')),
			@deviceIdLength int= Len(ISNULL(@DeviceID, '')),
			@PushProviderId INT = NULL;

	IF(@ServiceTypeID IS NULL)
	BEGIN
		SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] 
			FROM [ServiceTypes] 
			WHERE [ServiceTypeCode] = @ServiceTypeCode
		IF (@ServiceTypeID IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
			RETURN;
		END
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END
		
	IF(@userLength = 0 AND @deviceIdLength = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_BAD_DEVICE_ID|Device id cannot be null or empty.', 16, 1);
		RETURN;
	END	

	DECLARE @ProviderNameLen INT;
	SET @ProviderNameLen = LEN(ISNULL(LTRIM(RTRIM(@ProviderName)), ''));
	IF (@ProviderNameLen = 0)
		BEGIN
			SET @PushProviderId = 1;
		END
	ELSE
		BEGIN
			SELECT TOP 1 @PushProviderId = [PushProviderID] FROM [PushProviders] WHERE [PushProviderName] = @ProviderName
			IF (@PushProviderId IS NULL)
			BEGIN
				RAISERROR('VLD_NOTIFICATION_NON_EXISTING_PUSH_PROVIDER|Provider name does not exist.', 16, 1);
				RETURN;
			END
		END

	DECLARE @found INT = NULL,
		@filters NVARCHAR(MAX) = N'',
		@parameters NVARCHAR(MAX) = N'
			@_ServiceTypeID INT = NULL,
			@_User NVARCHAR(100) = NULL,
			@_DeviceID NVARCHAR(255) = NULL,
			@_PushProviderId INT = NULL,
			@_found INT = NULL OUTPUT
			';

	DECLARE @query NVARCHAR(MAX) = N'
		SELECT TOP 1 @_found = 1 FROM [UserDevices] 
			WHERE [ServiceTypeID] = @_ServiceTypeID
				AND [Connected] = 1
				{FILTERS}';

	/* Set filters */
	IF(@userLength > 0)		SET @filters = @filters + N' AND [User] = @_User';
	IF(@deviceIdLength > 0)		SET @filters = @filters + N' AND [DeviceID] = @_DeviceID';
	IF(@PushProviderId IS NOT NULL)		SET @filters = @filters + N' AND [PushProviderID] = @_PushProviderId';
	
	/* Parse query filters */
	SELECT @query = REPLACE(@query, N'{FILTERS}', @filters);

	EXEC sp_executesql @query
		,@parameters
		,@_ServiceTypeID = @ServiceTypeID
		,@_User 		 = @User
		,@_DeviceID		 = @DeviceID
		,@_PushProviderId= @PushProviderId
		,@_found		 = @found OUT
		;
		

	IF(@found IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CONNECTED_USERDEVICES|There are no connected User Devices.', 16, 1);
		RETURN;
	END
	

	SET @query = N'
	UPDATE  [UserDevices]
	   SET  [Connected] = 0
		   ,[ModifiedOnUtc] = GETUTCDATE()
		   ,[ModifiedBy] = @_UserName
	 WHERE  [ServiceTypeID] = @_ServiceTypeID
	 {FILTERS}
	';

	/* Parse query filters */
	SELECT @query = REPLACE(@query, N'{FILTERS}', @filters);

	SET @parameters = N'
			@_ServiceTypeID INT = NULL,
			@_User NVARCHAR(100) = NULL,
			@_DeviceID NVARCHAR(255) = NULL,
			@_UserName NVARCHAR(50),
			@_PushProviderId INT = NULL
			';

	EXEC sp_executesql @query
		,@parameters
		,@_ServiceTypeID = @ServiceTypeID
		,@_User 		 = @User
		,@_DeviceID		 = @DeviceID
		,@_UserName		 = @UserName
		,@_PushProviderId= @PushProviderId
		;

	SET @ConnectedUserDevices = 0
	IF(@User IS NOT NULL)
	BEGIN
		SELECT @ConnectedUserDevices = COUNT(*) FROM [UserDevices] WHERE [ServiceTypeID] = @ServiceTypeID AND [User] = @User AND [Connected] = 1
	END

END
