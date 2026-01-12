SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_PostNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostNotification]
	@ServiceTypeID INT,
	@NotificationTypeID INT,
	@Description NVARCHAR(255),
	@Priority INT,
	@MaxRetries INT,
	@CertificationTypeID INT,
	@Senders XML,
	@Parameters XML,

	@UserName NVARCHAR(50),
	@CheckScope BIT = 0,

	@ID INT OUTPUT,
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	DECLARE @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50)
	SELECT @ServiceTypeCode = [ServiceTypeCode] FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID
	SELECT @NotificationTypeCode = [NotificationTypeCode] FROM [NotificationTypes] WHERE [NotificationTypeID] = @NotificationTypeID

	IF (@ServiceTypeCode IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END
	
	IF (@NotificationTypeCode IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END

	IF EXISTS(SELECT TOP 1 1 FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOTIFICATION_ALREADY_EXISTS|Notification already exists for the same service type and notification type.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [CertificationTypes] WHERE [CertificationTypeID] = @CertificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE|Certification type does not exist.', 16, 1);
		RETURN;
	END


	/* 
	Parsing @Parameters 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/ParametersCollection.cs)
	*/
	DECLARE @Pars TABLE([ParameterName] VARCHAR(50), [ParameterTypeID] INT, [IsMandatory] BIT, [ToObfuscate] BIT, [Note] NVARCHAR(250))
	INSERT INTO @Pars ([ParameterName], [ParameterTypeID], [IsMandatory], [ToObfuscate], [Note])
	(SELECT
		UPPER(x.v.value('(ParameterName/text())[1]', 'varchar(50)')) [ParameterName],
		x.v.value('(ParameterTypeID/text())[1]', 'int') [ParameterTypeID],
		x.v.value('(IsMandatory/text())[1]', 'bit') [IsMandatory],
		x.v.value('(ToObfuscate/text())[1]', 'bit') [ToObfuscate],
		x.v.value('(Note/text())[1]', 'nvarchar(250)') [Note]
	FROM @Parameters.nodes('//ParametersCollection/Items/Parameter') x(v))


	IF EXISTS(SELECT p.[ParameterName] FROM @Pars p LEFT JOIN [ParameterTypes] pt ON p.[ParameterTypeID] = pt.[ParameterTypeID] WHERE pt.[ParameterTypeID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_PARAMETER_TYPE|One or more of specified parameter types does not exist.', 16, 1);
		RETURN;
	END


	/* 
	Parsing @Senders 
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev2/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/NotificationSendersCollection.cs)
	*/
	DECLARE @NotfSenders TABLE([ProviderTypeID] INT, [Sender] VARCHAR(255))
	INSERT INTO @NotfSenders ([ProviderTypeID], [Sender])
	(SELECT
		x.v.value('(ProviderTypeID/text())[1]', 'int') [ProviderTypeID],
		x.v.value('(Sender/text())[1]', 'varchar(255)') [Sender]
	FROM @Senders.nodes('//NotificationSendersCollection/Items/NotificationSender') x(v))


	IF EXISTS(SELECT ns.[ProviderTypeID] FROM @NotfSenders ns LEFT JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = ns.[ProviderTypeID] WHERE pt.[ProviderTypeID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT ns.[ProviderTypeID] FROM @NotfSenders ns
		GROUP BY ns.[ProviderTypeID]
		HAVING COUNT(ns.[Sender]) > 1)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SENDER_DUPLICATE|You can specify only one Sender for Delivery Provider Type.', 16, 1);
		RETURN;
	END

	
	BEGIN TRANSACTION

	BEGIN TRY
		
		DECLARE @now DATETIME = GETUTCDATE()

		INSERT INTO [Notifications] ([ServiceTypeID], [NotificationTypeID], [Description], [Priority], [MaxRetries], [CertificationTypeID], [CreatedBy], [CreatedOnUtc])
			 VALUES (@ServiceTypeID, @NotificationTypeID, @Description, @Priority, @MaxRetries, @CertificationTypeID, @UserName, @now)

		SELECT @ID = SCOPE_IDENTITY()



		INSERT INTO [NotificationSenders]
				   ([NotificationID]
				   ,[ProviderTypeID]
				   ,[Sender]
				   ,[CreatedOnUtc]
				   ,[CreatedBy])
			 SELECT
					@ID
				   ,ns.[ProviderTypeID]
				   ,ns.[Sender]
				   ,@now
				   ,@UserName
			FROM @NotfSenders ns



		INSERT INTO [Parameters]
			([NotificationID]
			,[ParameterName]
			,[ParameterTypeID]
			,[IsMandatory]
			,[ToObfuscate]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[Note])
		 SELECT 
			 @ID
			,[ParameterName]
			,[ParameterTypeID]
			,[IsMandatory]
			,[ToObfuscate]
			,@now
			,@UserName
			,[Note]
		 FROM @Pars


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetActiveReleasesXML](@ServiceTypeCode,@NotificationTypeCode);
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
