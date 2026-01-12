USE [ArubaNotificationV2]
GO

ALTER PROCEDURE [dbo].[USP_Notifications_SendNotification]
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50),
	@LanguageIsoCode VARCHAR(8),

	@Addresses XML,
	@Parameters XML,

	@Attachments XML = NULL,
	@MaxMailSize INT = 10485760, /* byte (10 MEGABYTE) */
	@TempFilesExpireMinutes INT = 30,

	@CompanyID INT = NULL,
	@CustomerID INT = NULL,
	@OrderID VARCHAR(50) = NULL,
	@ServiceID INT = NULL,
	@ContractCode VARCHAR(50) = NULL,
	@UniqueContextCode VARCHAR(50) = NULL,
	@CustomInfo NVARCHAR(MAX) = NULL,

	@UserName NVARCHAR(50),
	
    @ReplyTo NVARCHAR (50) = NULL,
	@ServiceTypeID INT OUTPUT,
	@NotificationEventID BIGINT OUTPUT,
	@Priority INT OUTPUT,
	@QueueID INT = 2 OUTPUT,
	@SenderCustom varchar(255) = NULL
AS
BEGIN
	
	/* Entity Framework Work Around: use this snippet when EF doesn't detect return type */
	IF(1 = 0)
	BEGIN
		SET FMTONLY OFF
		/* Force Return Type */
		DECLARE @OneAsBigInt BIGINT;
		SELECT @OneAsBigInt = 1;
		SELECT @OneAsBigInt AS [DeliveryDataID], 1 AS [ChannelID], 1 AS [CertificationTypeID]
	END


	DECLARE @RC INT,
		@NotificationTypeID INT = NULL,
		@LanguageID INT = NULL;


	SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	/* Cannot use "_COMMON_" ServiceType directly */
	IF(@ServiceTypeID = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE|Cannot use "_COMMON_" Service Type.', 16, 1);
		RETURN;
	END


	/* Check Scope */
	EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
	IF(@RC=0) RETURN;


	SELECT TOP 1 @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = @NotificationTypeCode
	IF (@NotificationTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END


	SELECT TOP 1 @LanguageID = [LanguageID] FROM [Languages] WHERE [IsoCode] = @LanguageIsoCode


	/* 
	Parsing @Addresses 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev11/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/DeliveryAddressesCollection.cs)
	*/
	DECLARE @ParsedAddresses TABLE([Address] NVARCHAR(255), [AddressType] VARCHAR(50), [IdentityID] VARCHAR(12));
	INSERT INTO @ParsedAddresses ([Address], [AddressType], [IdentityID])
	(SELECT
		x.v.value('(Address/text())[1]', 'nvarchar(255)') [Address], 
		UPPER(x.v.value('(AddressType/text())[1]', 'varchar(50)')) [AddressType],
		x.v.value('(IdentityID/text())[1]', 'varchar(12)') [IdentityID]
	FROM @Addresses.nodes('//DeliveryAddressesCollection/Items/DeliveryAddress') x(v))

	/* Parse Email and SMS Addresses */
	DECLARE @TabAddresses TABLE([Address] NVARCHAR(1000), [ChannelID] INT, [LanguageID] INT, [IdentityID] VARCHAR(12));
	INSERT INTO @TabAddresses ([Address], [ChannelID], [LanguageID], [IdentityID])
	(SELECT a.[Address],
			  (CASE 
				WHEN a.[AddressType] = 'MAIL' THEN 1 /* Email */
				WHEN a.[AddressType] = 'PHONE' THEN 2 /* SMS */
				END
			  ),
			  ISNULL(@LanguageID, 0),
			  a.[IdentityID]
	   FROM   @ParsedAddresses a 
	  WHERE a.[AddressType] != 'PUSHTO-USER'
		AND a.[AddressType] != 'PUSHTO-TOPIC')

	/* Parse PushTo-User Addresses */
	INSERT INTO @TabAddresses ([Address], [ChannelID], [LanguageID], [IdentityID])
	(SELECT    (SELECT 'Token' As [Type], ud.[DeviceID] As [Value], pp.[PushProviderName] as [Provider] FOR XML PATH('Recipient'))
		   ,   3 /* Push */
		   ,ud.[LanguageID]
			,a.[IdentityID]
	   FROM    @ParsedAddresses a
 INNER JOIN    [UserDevices] ud
		 ON ud.[User] = a.[Address]
		AND ud.[ServiceTypeID] = @ServiceTypeID
 INNER JOIN	   [PushProviders] pp
		ON  pp.[PushProviderID] = ud.[PushProviderID]
	  WHERE  a.[AddressType] = 'PUSHTO-USER'
	    AND ud.[Connected] = 1)
 

	/* Parse PushTo-Topic Addresses */
	INSERT INTO @TabAddresses ([Address], [ChannelID], [LanguageID], [IdentityID])
	(SELECT    (SELECT 'Topic' As [Type], a.[Address] As [Value] FOR XML PATH('Recipient'))
		   ,   3 /* Push */
		   ,   ISNULL(@LanguageID, 0)
		   ,	a.[IdentityID]
	   FROM    @ParsedAddresses a
	  WHERE  a.[AddressType] = 'PUSHTO-TOPIC')


	/* Check if no Delivery Addresses */
	IF NOT EXISTS (SELECT TOP 1 1 FROM @TabAddresses)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NO_DELIVERY_ADDRESSES|There are no delivery addresses to which to send notification.', 16, 1);
		RETURN;
	END


	IF EXISTS(SELECT TOP 1 1 FROM @TabAddresses a WHERE a.[ChannelID] NOT IN 
				(SELECT pt.[ChannelID] FROM [ServiceTypeProviders] sp 
					INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = sp.[ProviderID]
					INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
					WHERE sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = a.[ChannelID]))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS|Some Service Type Providers do not exist.', 16, 1);
		RETURN;
	END


	/* Concatenate ChannelIDs with '|' pipe */
	DECLARE @ChannelIDs VARCHAR(500) = '';
	SELECT @ChannelIDs = @ChannelIDs + LTRIM(STR(a.[ChannelID])) + '|' FROM @TabAddresses a GROUP BY a.[ChannelID]
	SELECT @ChannelIDs = LEFT(@ChannelIDs, LEN(@ChannelIDs) - 1)

	/* Calculate NotificationIDs according to _COMMON_ ServiceType */
	DECLARE @Notifications TABLE ([ServiceTypeID] INT, [NotificationID] INT, [ChannelID] INT, [CertificationTypeID] INT)
	INSERT INTO @Notifications ([ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID])
	(SELECT [ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID]
		FROM FN_Notifications_CalculateNotification(@ServiceTypeID, @NotificationTypeID, @ChannelIDs))
	/* Due to this calling of FN_Notifications_CalculateNotification above EF can't detect th Return Type. 
	   Solved it with the snippet at the top */


	/* Check if exists Temlpates for all channels */
	IF EXISTS (SELECT TOP 1 1 FROM @TabAddresses WHERE [ChannelID] NOT IN (SELECT [ChannelID] FROM @Notifications))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
		RETURN;
	END


	
	/* Check if exists Service Type Provider for all Certifications Type */
	IF EXISTS(SELECT TOP 1 1 FROM @Notifications n WHERE n.[CertificationTypeID] NOT IN 
				(SELECT p.[CertificationTypeID] FROM [ServiceTypeProviders] sp 
					INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = sp.[ProviderID]
					INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
					WHERE sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = n.[ChannelID] AND p.[CertificationTypeID] = n.[CertificationTypeID]))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_PROVIDER_WITH_CERTIFICATION_TYPE|Service Type Provider with Certification Type do not exist.', 16, 1);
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
	
	
	DECLARE @paramTemp TABLE (
				[NotificationID] INT NULL, 
				[IsMandatory] BIT NULL, 
				[ToObfuscate] BIT NULL, 
				[ParameterName] VARCHAR(50) NULL, 
				[ParameterTypeID] INT NULL, 
				[ParamName] VARCHAR(50) NULL, 
				[ParamValue] NVARCHAR(MAX) NULL,
				[ChannelID] INT NULL
				);

	INSERT INTO @paramTemp([NotificationID], [IsMandatory], [ToObfuscate], [ParameterName], [ParameterTypeID], [ParamName], [ParamValue], [ChannelID])
		(
				SELECT     p.[NotificationID]
						,  p.[IsMandatory]
						,  p.[ToObfuscate]
						,  p.[ParameterName]
						,  p.[ParameterTypeID]
						,inp.[ParameterName]
						,inp.[ParameterValue]
						,  n.[ChannelID]
				FROM		 [Parameters] p
		  INNER JOIN		 @Notifications n
				  ON	   n.[NotificationID] = p.[NotificationID]
	 FULL OUTER JOIN		 @TabParameters inp 
				  ON	   p.[ParameterName] = inp.[ParameterName]
			   WHERE	   p.[NotificationID] IN (SELECT [NotificationID] FROM @Notifications)
				  OR	   p.[NotificationID] IS NULL
		)

	
	/* Check if Parameters through different Notifications
	have the same ParameterType or ToObfuscate value */
	IF EXISTS (
		SELECT TOP 1 1
		  FROM    @paramTemp p1
	INNER JOIN    @paramTemp p2 
			ON p1.[ParameterName] = p2.[ParameterName] 
		   AND p1.[NotificationID] != p2.[NotificationID]
		   AND p1.[NotificationID] IS NOT NULL
		   AND p2.[NotificationID] IS NOT NULL
		 WHERE p1.[ParameterTypeID] != p2.[ParameterTypeID] 
			OR p1.[ToObfuscate] != p2.[ToObfuscate]
	)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_PARAMETERS_CONFLICT|One or more parameters are in conflict.', 16, 1);
		RETURN;
	END
	

	IF EXISTS(SELECT 1 FROM @paramTemp WHERE [NotificationID] IS NULL and ParamName not like 'P:%')
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END

	IF EXISTS(
		SELECT 1 
		  FROM @paramTemp 
		 WHERE [IsMandatory] = 1 
		   AND CHARINDEX('.', [ParameterName]) = 0 /* Exclude child array parameters */
		   AND [ParamName] IS NULL
	)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED|Missing required parameters.', 16, 1);
		RETURN;
	END
	-- NotificationRev20
	IF EXISTS(SELECT 1 FROM @paramTemp WHERE [NotificationID] IS NULL and ParamName like 'P:%')
	BEGIN
		UPDATE @paramTemp 
		SET 
			[NotificationID] = (SELECT TOP 1 NotificationID FROM @paramTemp WHERE NotificationID IS NOT NULL),
			[IsMandatory] = 0,
			[ToObfuscate] = 0,
			[ParameterTypeID] = 1,
			[ParameterName] =  [ParamName]
		WHERE [NotificationID] IS NULL and ParamName like 'P:%'
	END

	/* 
	Parsing @Attachments (list of Guids)
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev3/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/GuidCollection.cs)
	*/
	DECLARE @tmpAtt TABLE([FileID] UNIQUEIDENTIFIER)
	INSERT INTO @tmpAtt ([FileID])
	(SELECT
		x.v.value('(text())[1]', 'uniqueidentifier') FileID
	FROM @Attachments.nodes('//GuidCollection/Items/guid') x(v))


	DECLARE @TabAttachments TABLE(
				[FileID] UNIQUEIDENTIFIER NULL,
				[TempAttachmentID] INT NULL,
				[FilePath] NVARCHAR(1000) NULL,
				[FileName] NVARCHAR(1000) NULL,
				[FileSize] INT NULL,
				[NotificationEventID] BIGINT NULL,
				[CreatedOnUtc] DATETIME NULL,
				[CreatedBy] NVARCHAR(50) NULL
				);

	INSERT INTO @TabAttachments(
				 [FileID]
				,[TempAttachmentID]
				,[FilePath]
				,[FileName]
				,[FileSize]
				,[NotificationEventID]
				,[CreatedOnUtc]
				,[CreatedBy]
	)
	(SELECT  inp.[FileID]
			, ta.[TempAttachmentID]
			, ta.[FilePath]
			, ta.[FileName]
			, ta.[FileSize]
			, ta.[NotificationEventID]
			, ta.[CreatedOnUtc]
			, ta.[CreatedBy]
	   FROM      @tmpAtt inp 
  LEFT JOIN      [TemporaryAttachments] ta 
         ON   ta.[FileID] = inp.[FileID])

	/* Check if exists Temp Files */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE [TempAttachmentID] IS NULL)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_ATTACHMENT_NOT_EXISTS|Specified attachment does not exist.', 16, 1);
		RETURN;
	END

	/* Check if Temp Files already used */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE [NotificationEventID] IS NOT NULL)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_USED_ATTACHMENT|Specified attachment has already been used.', 16, 1);
		RETURN;
	END

	/* Check if expired Temp Files */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE DATEADD(MI, @TempFilesExpireMinutes, [CreatedOnUtc]) < GETUTCDATE())
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_EXPIRED_ATTACHMENT|Specified attachment has expired.', 16, 1);
		RETURN;
	END

	/* Check Temp Files owner */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE [CreatedBy] != @UserName)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_MISSING_ATTACHMENT_PERMISSIONS|You do not have permission to use specified attachment.', 16, 1);
		RETURN;
	END

	/* Check Mail size */
	IF ((SELECT SUM([FileSize]) FROM @TabAttachments) > @MaxMailSize)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_EXCEEDED_MAIL_SIZE|The size of specified attachments exceed max mail size.', 16, 1);
		RETURN;
	END


	
	/* Compile Templates */
	DECLARE @Templates TABLE (
		[LanguageID] [int] NOT NULL,
		[UserLanguageID] [int] NULL,
		[ChannelID] [int] NOT NULL,
		[CertificationTypeID] [int] NOT NULL,
		[FormatID] [int] NOT NULL,
		[Sender] [varchar](255) NULL,
		[TemplateTitle] [nvarchar](1000) NULL,
		[TemplateContent] [nvarchar](max) NOT NULL,
		[BaseTemplatedContent] [nvarchar](max) NULL,
		[Attachments] [nvarchar](max) NOT NULL);

	DECLARE @masterID int, @masterContent nvarchar(max), @langID int, @userLangID int, @ntfID int, @channelID int, @certificationTypeID int, @formatID int, @title nvarchar(1000), @content nvarchar(max), @xmlAttachments nvarchar(max), @sender varchar(255);
	DECLARE notifications_cursor CURSOR FOR
		(SELECT  n.[NotificationID], n.[ChannelID], n.[CertificationTypeID], a.[LanguageID]
		   FROM  @Notifications n 
     INNER JOIN  (SELECT DISTINCT [ChannelID], [LanguageID] FROM @TabAddresses) a
			 ON a.[ChannelID] = n.[ChannelID]);
  
	OPEN notifications_cursor;
  
	FETCH NEXT FROM notifications_cursor INTO @ntfID, @channelID, @certificationTypeID, @userLangID
  
	WHILE @@FETCH_STATUS = 0
	BEGIN
		
		/* Validate if exists Template for current Channel */
		IF NOT EXISTS (SELECT [NotificationID]
				FROM [NotificationTemplates]
				WHERE [NotificationID] = @ntfID
				AND [ChannelID] = @channelID
				AND [StatusID] != 4 /* Deleted */)
		BEGIN
			CLOSE notifications_cursor;
			DEALLOCATE notifications_cursor;
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
			RETURN;
		END


		/* Choosing Template... */
		IF (@userLangID != 0) AND EXISTS (
			SELECT [NotificationID]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [LanguageID] = @userLangID
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
		)
		BEGIN

			/* Template Exists for specified Language */
			SELECT
				@langID = [LanguageID],
				@formatID = [FormatID],
				@title = [TemplateTitle],
				@content = [TemplateContent],
				@masterID = [MasterTemplateID]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [LanguageID] = @userLangID
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
		END
		ELSE
		BEGIN

			/*  Language not specified
			 OR Language not exists
			 OR Template not exists for Language
			 CHOOSE first Template order by LanguageID (1- Default, 2- Italiano, etc.) 
			*/
			SELECT TOP 1
				@langID = [LanguageID],
				@formatID = [FormatID],
				@title = [TemplateTitle],
				@content = [TemplateContent],
				@masterID = [MasterTemplateID]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
			ORDER BY [LanguageID]
		END


		SET @masterContent = NULL;

		/* Include Mater Template for Non Push Notifications */
		IF (@channelID != 3 /* Push */ AND @masterID IS NOT NULL)
		BEGIN
			SELECT @masterContent = [TemplateContent]
			  FROM [MasterTemplates] 
			 WHERE [MasterTemplateID] = @masterID 
			   AND [StatusID] != 4 /* Deleted */

			IF (@masterContent IS NULL)
			BEGIN
				CLOSE notifications_cursor;
				DEALLOCATE notifications_cursor;
				RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
				RETURN;
			END
		END


		/* For Push Notifications include Default Template instead of MasterTemplate */
		IF (@channelID = 3 /* Push */ AND @langID != 1 /* Default */)
		BEGIN
			SELECT
				@masterContent = [TemplateContent]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [LanguageID] = 1 /* Default */
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
		END

		/*
		Get SentAttachment XML for SentAttachmentsCollection object
		(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev3/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/SentAttachmentsCollection.cs)
		*/
		SELECT @xmlAttachments = (
			SELECT TOP 1 (
				SELECT  [SentAttachmentType] /* 0 = Stored */
					   ,[FilePath]
					   ,[FileName]
				  FROM (
							SELECT  0 AS [SentAttachmentType] /* 0 = Stored */
								   ,[AttachmentPath] AS [FilePath]
								   ,'' AS [FileName]
							  FROM  [NotificationTemplateAttachments]
							 WHERE  [NotificationID] = @ntfID 
							   AND  [LanguageID] = @langID
							   AND  [ChannelID] = @channelID
					     UNION ALL
							SELECT  1 AS [SentAttachmentType] /* 1 = Temp */
								   ,[FilePath]
								   ,[FileName]
							  FROM  @TabAttachments
					  ) AS attachs
				FOR XML PATH('SentAttachment'), TYPE
			) FOR XML PATH('Items'), ROOT('SentAttachmentsCollection')
		);



		/* Calculate Sender */
		SET @sender = NULL;

		-- Calculate sender by notification and language
		IF(@SenderCustom IS NOT NULL)
			SET @sender = @SenderCustom;

		IF(@sender is null)
			SELECT @sender = ns.Sender FROM NotificationSenders ns
			INNER JOIN Notifications n ON ns.NotificationID = n.NotificationID
			INNER JOIN ServiceTypeProviders stp ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]  AND ns.ProviderTypeID = pt.[ProviderTypeID]
			where ns.[NotificationID] = @ntfID and ns.LanguageID = @languageID 
			AND pt.[ChannelID] = @channelID

		-- Calculate sender by notification and default language
		IF(@sender is null)
			SELECT @sender = ns.Sender FROM NotificationSenders ns 
			INNER JOIN Notifications n ON ns.NotificationID = n.NotificationID
			INNER JOIN ServiceTypeProviders stp ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]  AND ns.ProviderTypeID = pt.[ProviderTypeID]
			where ns.[NotificationID] = @ntfID and ns.LanguageID = 1 
			AND pt.[ChannelID] = @channelID
			
		-- Calculate sender by serviceTypeProvider and language
		IF(@sender is null)
		BEGIN
			SELECT @sender = stps.Sender FROM ServiceTypeProviders stp
			INNER JOIN Notifications n ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN ServiceTypeProviderSenders stps ON stp.ServiceTypeProviderID = stps.ServiceTypeProviderID 
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			WHERE n.NotificationID = @ntfID AND n.ServiceTypeID = @ServiceTypeID 
			AND pt.[ChannelID] = @channelID 
			AND stps.LanguageID = @languageID
		END
		
		-- Calculate sender by serviceTypeProvider and default language
		IF(@sender is null)
		BEGIN
			SELECT @sender = Sender FROM ServiceTypeProviders stp
			INNER JOIN Notifications n ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			WHERE n.NotificationID = @ntfID AND n.ServiceTypeID = @ServiceTypeID AND pt.[ChannelID] = @channelID 
		END


		INSERT INTO @Templates([LanguageID], [UserLanguageID], [ChannelID], [CertificationTypeID], [FormatID], [Sender], [TemplateTitle], [TemplateContent], [BaseTemplatedContent], [Attachments])
		VALUES (@langID, @userLangID, @channelID, @certificationTypeID, @formatID, @sender, @title, @content, @masterContent, @xmlAttachments)


		FETCH NEXT FROM notifications_cursor INTO @ntfID, @channelID, @certificationTypeID, @userLangID
	END
	CLOSE notifications_cursor;
	DEALLOCATE notifications_cursor;



	/* Start Inserting */
	BEGIN TRANSACTION

	BEGIN TRY
		
		DECLARE @now DATETIME = GETUTCDATE()

		/* Insert Notification Event */
		INSERT INTO [NotificationEvents]
           ([ServiceTypeCode]
           ,[NotificationTypeCode]
           ,[Priority]
           ,[QueueID]
           ,[MaxRetries]
           ,[CompanyID]
           ,[CustomerID]
           ,[OrderID]
           ,[ServiceID]
		   ,[ContractCode]
		   ,[UniqueContextCode]
		   ,[CustomInfo]
           ,[CreatedOnUtc]
           ,[CreatedBy]
		   ,[LanguageIsoCode])
		(SELECT
            @ServiceTypeCode
           ,@NotificationTypeCode
           ,n.[Priority]
           ,n.[QueueID]
           ,n.[MaxRetries]
           ,@CompanyID
           ,@CustomerID
           ,@OrderID
           ,@ServiceID
		   ,@ContractCode
		   ,@UniqueContextCode
		   ,@CustomInfo
           ,@now
           ,@UserName
		   ,@LanguageIsoCode
		FROM [Notifications] n
		WHERE n.[NotificationID] = (
			/* Use Priority and MaxRetries of selected ServiceType */
			SELECT TOP 1 [NotificationID] FROM @Notifications ORDER BY [ServiceTypeID] DESC
			)
		)


		/* Outputs */
		SELECT @NotificationEventID = SCOPE_IDENTITY()
		SELECT @Priority = [Priority] FROM [NotificationEvents] WHERE [NotificationEventID] = @NotificationEventID
		SELECT @QueueID = [QueueID] FROM [NotificationEvents] WHERE [NotificationEventID] = @NotificationEventID


		/* Insert Event Parameters */
		INSERT INTO [NotificationEventParameters]
           ([NotificationEventID]
           ,[ParameterName]
           ,[ParameterValue]
		   ,[ParameterTypeID]
           ,[ToObfuscate]
           ,[CreatedOnUtc]
           ,[CreatedBy])
		(SELECT DISTINCT
            @NotificationEventID
           ,[ParameterName]
           ,[ParamValue]
		   ,[ParameterTypeID]
           ,[ToObfuscate]
           ,@now
           ,@UserName
		FROM @paramTemp)



		/* Insert precompiled Templates into DeliveryData */
		INSERT INTO [DeliveryData]
           ([NotificationEventID]
           ,[StatusID]
           ,[ChannelID]
		   ,[CertificationTypeID]
           ,[FormatID]
           ,[LanguageID]
           ,[Sender]
           ,[Recipient]
           ,[NotRenderedTemplatedTitle]
           ,[NotRenderedTemplatedContent]
		   ,[BaseTemplatedContent]
           ,[Attachments]
           ,[Retries]
           ,[ParentMessageID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ReplyTo]
		   ,[IdentityID]
			
			)
		(SELECT
            @NotificationEventID
           ,1 --Queued
           ,t.[ChannelID]
		   ,t.[CertificationTypeID]
           ,t.[FormatID]
           ,t.[LanguageID]
           ,t.[Sender]
           ,a.[Address]
           ,t.[TemplateTitle]
           ,t.[TemplateContent]
		   ,t.[BaseTemplatedContent]
           ,t.[Attachments]
           ,0 --Retries
           ,0 --ParentMessageID
           ,@now
           ,@UserName,
		   @ReplyTo
		   ,a.[IdentityID]
		FROM @TabAddresses a INNER JOIN @Templates t ON t.[ChannelID] = a.[ChannelID] AND t.[UserLanguageID] = a.[LanguageID])


		/* Mark Temp Attachments as used */
		UPDATE [TemporaryAttachments]
		   SET [NotificationEventID] = @NotificationEventID
		 WHERE [TempAttachmentID] IN (SELECT [TempAttachmentID] FROM @TabAttachments)

		
		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH


	/* Retrieve DeliveryData IDs */
	SELECT [DeliveryDataID], [ChannelID], [CertificationTypeID] FROM [DeliveryData] WITH(NOLOCK) WHERE [NotificationEventID] = @NotificationEventID

END
GO


