SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_SendNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_SendNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_SendNotification]
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50),
	@LanguageIsoCode VARCHAR(8),

	@Addresses XML,
	@Parameters XML,

	@CompanyID INT = NULL,
	@CustomerID INT = NULL,
	@OrderID INT = NULL,
	@ServiceID INT = NULL,
	@CustomInfo NVARCHAR(MAX) = NULL,

	@UserName NVARCHAR(50),

	@ServiceTypeID INT OUTPUT,
	@NotificationEventID INT OUTPUT,
	@Priority INT OUTPUT
AS
BEGIN

	DECLARE @RC INT,
		@NotificationTypeID INT = NULL,
		@LanguageID INT = NULL,
		@NotificationID INT = NULL,
		@NotificationSender VARCHAR(255) = NULL;


	SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END


	/* Check Scope */
	EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
	IF(@RC=0) RETURN;


	SELECT @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = @NotificationTypeCode
	IF (@NotificationTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END


	SELECT @LanguageID = LanguageID FROM [Languages] WHERE [IsoCode] = @LanguageIsoCode
	IF (@LanguageID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_LANGUAGE|Language does not exist.', 16, 1);
		RETURN;
	END


	SELECT @NotificationID = [NotificationID], @NotificationSender = [Sender] FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID
	IF (@NotificationID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END



	/* 
	Parsing @Parameters 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/EventParametersCollection.cs)
	*/
	DECLARE @TabParameters TABLE(ParameterName VARCHAR(50), ParameterValue NVARCHAR(MAX) NULL);
	INSERT INTO @TabParameters (ParameterName, ParameterValue)
	(SELECT
		x.v.value('(ParameterName/text())[1]', 'varchar(50)') ParameterName, 
		x.v.value('(ParameterValue/text())[1]', 'nvarchar(max)') ParameterValue
	FROM @Parameters.nodes('//EventParametersCollection/Items/EventParameter') x(v))
	
	
	DECLARE @paramTemp TABLE ([NotificationID] INT NULL, [IsMandatory] BIT NULL, [ToObfuscate] BIT NULL, [ParameterName] VARCHAR(50) NULL, [ParamName] VARCHAR(50) NULL, [ParamValue] NVARCHAR(MAX) NULL);
	INSERT INTO @paramTemp([NotificationID], [IsMandatory], [ToObfuscate], [ParameterName], [ParamName], [ParamValue])
		(
		SELECT p.[NotificationID], p.[IsMandatory], p.[ToObfuscate], p.[ParameterName], inp.[ParameterName], inp.[ParameterValue]
		FROM [Parameters] p FULL OUTER JOIN @TabParameters inp ON (p.[ParameterName] = inp.[ParameterName])
		WHERE p.[NotificationID] = @NotificationId OR p.[NotificationID] IS NULL
		)


	IF EXISTS(SELECT * FROM @paramTemp WHERE [NotificationID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT * FROM @paramTemp WHERE [IsMandatory] = 1 AND [ParamName] IS NULL)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED|Missing required parameters.', 16, 1);
		RETURN;
	END



	/* 
	Parsing @Addresses 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/DeliveryAddressesCollection.cs)
	*/
	DECLARE @TabAddresses TABLE([Address] VARCHAR(255), [ChannelID] INT);
	INSERT INTO @TabAddresses ([Address], [ChannelID])
	(SELECT
		x.v.value('(Address/text())[1]', 'varchar(255)') [Address], 
		x.v.value('(ChannelID/text())[1]', 'int') [ChannelID]
	FROM @Addresses.nodes('//DeliveryAddressesCollection/Items/DeliveryAddress') x(v))


	IF EXISTS (SELECT * FROM @TabAddresses a 
					LEFT JOIN [NotificationTemplates] t
					ON t.[NotificationID] = @NotificationID 
					AND t.[LanguageID] = @LanguageID 
					AND t.[ChannelID] = a.ChannelID
				WHERE t.[NotificationID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
		RETURN;
	END



	IF EXISTS(SELECT * FROM @TabAddresses a WHERE a.ChannelID NOT IN 
				(SELECT pt.ChannelID FROM [ServiceTypeProviders] sp 
					INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = sp.[ProviderID]
					INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
					WHERE sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = a.ChannelID))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS|Some Service Type Providers do not exist.', 16, 1);
		RETURN;
	END


	
	/* Compile Templates */
	DECLARE @Templates TABLE (
		[ChannelID] [int] NOT NULL,
		[FormatID] [int] NOT NULL,
		[Sender] [varchar](255) NULL,
		[TemplateTitle] [nvarchar](1000) NULL,
		[TemplateContent] [nvarchar](max) NOT NULL,
		[Attachments] [nvarchar](max) NOT NULL);

	DECLARE @channelID int, @formatID int, @title nvarchar(1000), @content nvarchar(max), @attachments nvarchar(max), @sender varchar(255);
	DECLARE template_cursor CURSOR FOR   
		SELECT [ChannelID], [FormatID], [TemplateTitle], [TemplateContent] FROM [NotificationTemplates]
		WHERE [NotificationID] = @NotificationID 
			AND [LanguageID] = @LanguageID 
			AND [ChannelID] IN (SELECT DISTINCT [ChannelID] FROM @TabAddresses);
  
	OPEN template_cursor;
  
	FETCH NEXT FROM template_cursor INTO @channelID, @formatID, @title, @content
  
	WHILE @@FETCH_STATUS = 0
	BEGIN

		/* Replace Parameter Values */
		SELECT @title = REPLACE(@title, '@' + [ParameterName] + '@', ISNULL([ParamValue], '')) FROM @paramTemp WHERE [ToObfuscate] = 0 OR ParamName IS NULL
		SELECT @content = REPLACE(@content, '@' + [ParameterName] + '@', ISNULL([ParamValue], '')) FROM @paramTemp WHERE [ToObfuscate] = 0 OR ParamName IS NULL


		/*
		Get Attachments XML for AttachmentsCollection object
		(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/AttachmentsCollection.cs)
		*/
		SELECT @attachments = (
			SELECT TOP 1 (
				SELECT [AttachmentPath] [Path]
				FROM [NotificationTemplateAttachments]
				WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @channelID
				FOR XML PATH('Attachment'), TYPE
			) FOR XML PATH('Items'), ROOT('AttachmentsCollection')
		);


		/* Calculate Sender */
		SET @sender = @NotificationSender;
		IF (@sender IS NULL OR @sender = '')
		BEGIN
			SELECT @sender = sp.[Sender] FROM [ServiceTypeProviders] sp 
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = sp.[ProviderID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			WHERE sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = @channelID
		END


		INSERT INTO @Templates([ChannelID], [FormatID], [Sender], [TemplateTitle], [TemplateContent], [Attachments])
		VALUES (@channelID, @formatID, @sender, @title, @content, @attachments)


		FETCH NEXT FROM template_cursor INTO @channelID, @formatID, @title, @content;
	END
	CLOSE template_cursor;
	DEALLOCATE template_cursor;



	/* Start Inserting */
	BEGIN TRANSACTION

	BEGIN TRY
		
		DECLARE @now DATETIME = GETUTCDATE()

		/* Insert Notification Event */
		INSERT INTO [NotificationEvents]
           ([ServiceTypeCode]
           ,[NotificationTypeCode]
           ,[Priority]
           ,[MaxRetries]
           ,[CompanyID]
           ,[CustomerID]
           ,[OrderID]
           ,[ServiceID]
		   ,[CustomInfo]
           ,[CreatedOnUtc]
           ,[CreatedBy])
		(SELECT
            @ServiceTypeCode
           ,@NotificationTypeCode
           ,n.[Priority]
           ,n.[MaxRetries]
           ,@CompanyID
           ,@CustomerID
           ,@OrderID
           ,@ServiceID
		   ,@CustomInfo
           ,@now
           ,@UserName
		FROM [Notifications] n
		WHERE n.[NotificationID] = @NotificationID)

		/* Outputs */
		SELECT @NotificationEventID = SCOPE_IDENTITY()
		SELECT @Priority = [Priority] FROM [NotificationEvents] WHERE [NotificationEventID] = @NotificationEventID


		/* Insert Event Parameters */
		INSERT INTO [NotificationEventParameters]
           ([NotificationEventID]
           ,[ParameterName]
           ,[ParameterValue]
           ,[ToObfuscate]
           ,[CreatedOnUtc]
           ,[CreatedBy])
		(SELECT
            @NotificationEventID
           ,[ParamName]
           ,[ParamValue]
           ,[ToObfuscate]
           ,@now
           ,@UserName
		FROM @paramTemp WHERE ParamName IS NOT NULL)



		/* Insert precompiled Templates into DeliveryData */
		INSERT INTO [DeliveryData]
           ([NotificationEventID]
           ,[StatusID]
           ,[ChannelID]
           ,[FormatID]
           ,[LanguageID]
           ,[Sender]
           ,[Recipient]
           ,[TemplatedTitle]
           ,[TemplatedContent]
           ,[Attachments]
           ,[Retries]
           ,[ParentMessageID]
           ,[CreatedOnUtc]
           ,[CreatedBy])
		(SELECT
            @NotificationEventID
           ,1 --Queued
           ,t.[ChannelID]
           ,t.[FormatID]
           ,@LanguageID
           ,t.[Sender]
           ,a.[Address]
           ,t.[TemplateTitle]
           ,t.[TemplateContent]
           ,t.[Attachments]
           ,0 --Retries
           ,0 --ParentMessageID
           ,@now
           ,@UserName
		FROM @TabAddresses a INNER JOIN @Templates t ON t.[ChannelID] = a.[ChannelID])

		
		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH


	/* Retrieve DeliveryData IDs */
	SELECT [DeliveryDataID], [ChannelID] FROM [DeliveryData] WITH(NOLOCK) WHERE [NotificationEventID] = @NotificationEventID

END
GO

COMMIT TRAN
GO
