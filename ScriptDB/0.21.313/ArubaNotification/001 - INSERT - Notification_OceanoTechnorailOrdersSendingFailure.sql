USE [ArubaNotification]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION

	DECLARE @createdBy NVARCHAR(64) = N'system'
	DECLARE @createdOn DATETIME = GETDATE()
	
	DECLARE @notificationTypeId INT = 144
	
	DECLARE @notificationId INT
	DECLARE @notificationDescription NVARCHAR(250) = 'Commercial Contract Oceano Technorail Orders Sending Failure'

	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[NotificationTypes] WHERE [NotificationTypeID] = @notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] ([NotificationTypeID], [NotificationTypeDescription])
		VALUES (@notificationTypeId, @notificationDescription)
	END
	
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Notification] WHERE [Description] = @notificationDescription)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description], [CompanyID], [BrandID], [NotificationTypeID], [ProductFamilyID], [ProductID], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy], [ServiceTypeID], [DefaultSender])
		VALUES (@notificationDescription, @companyId, @brandId, @notificationTypeId, NULL, NULL, @createdOn, @createdBy, NULL, NULL, NULL, NULL)
		SET @notificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SELECT @notificationId = [NotificationId] FROM [dbo].[Notification] WHERE [Description] = @notificationDescription
	END

	DECLARE @parameterTextTypeDescription NVARCHAR(8) = N'string'
	DECLARE @parameterTextTypeId INT = (SELECT [ParameterTypeID] FROM [dbo].[ParameterTypes] WHERE [Description] = @parameterTextTypeDescription)

	DECLARE @parameterNameErrorCode NVARCHAR(50) = N'ERROR_CODE'
	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterNameErrorCode)
	BEGIN
		INSERT INTO [dbo].[Parameters] ([NotificationID], [ParameterName], [ParameterTypeID], [IsMandatory], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy])
		VALUES (@notificationId, @parameterNameErrorCode, @parameterTextTypeId, 1, @createdOn, @createdBy, NULL, NULL)
	END

	DECLARE @parameterNameErrorMsg NVARCHAR(50) = N'ERROR_MESSAGE'
	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterNameErrorMsg)
	BEGIN
		INSERT INTO [dbo].[Parameters] ([NotificationID], [ParameterName], [ParameterTypeID], [IsMandatory], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy])
		VALUES (@notificationId, @parameterNameErrorMsg, @parameterTextTypeId, 1, @createdOn, @createdBy, NULL, NULL)
	END

	DECLARE @parameterNameErrorDetails NVARCHAR(50) = N'ERROR_DETAILS'
	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterNameErrorDetails)
	BEGIN
		INSERT INTO [dbo].[Parameters] ([NotificationID], [ParameterName], [ParameterTypeID], [IsMandatory], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy])
		VALUES (@notificationId, @parameterNameErrorDetails, @parameterTextTypeId, 1, @createdOn, @createdBy, NULL, NULL)
	END
	
	DECLARE @parameterNumberTypeDescription NVARCHAR(8) = N'int'
	DECLARE @parameterNumberTypeId INT = (SELECT [ParameterTypeID] FROM [dbo].[ParameterTypes] WHERE [Description] = @parameterNumberTypeDescription)

	DECLARE @parameterNameErrorCount NVARCHAR(50) = N'ERROR_COUNT'
	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterNameErrorCount)
	BEGIN
		INSERT INTO [dbo].[Parameters] ([NotificationID], [ParameterName], [ParameterTypeID], [IsMandatory], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy])
		VALUES (@notificationId, @parameterNameErrorCount, @parameterNumberTypeId, 1, @createdOn, @createdBy, NULL, NULL)
	END

	DECLARE @parameterNameTotalCount NVARCHAR(50) = N'TOTAL_COUNT'
	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterNameTotalCount)
	BEGIN
		INSERT INTO [dbo].[Parameters] ([NotificationID], [ParameterName], [ParameterTypeID], [IsMandatory], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy])
		VALUES (@notificationId, @parameterNameTotalCount, @parameterNumberTypeId, 1, @createdOn, @createdBy, NULL, NULL)
	END

	DECLARE @languageIsoCode VARCHAR(8) = 'default'
	DECLARE @languageId INT = (SELECT [LanguageID] FROM [dbo].[Languages] WHERE [IsoCode] = @languageIsoCode)

	DECLARE @deliveryChannelName VARCHAR(8) = 'Mail'
	DECLARE @channelId int = (SELECT [ID] FROM [dbo].[DeliveryChannels] WHERE [Name] = @deliveryChannelName)

	DECLARE @mailFormat NVARCHAR(16) = 'Html'
	DECLARE @templateTitle NVARCHAR(1000) = N'[ERROR] Scheduled Commercial Contracts to Oceano Technorail orders sending failed'
	DECLARE @templateContent NVARCHAR(MAX) = N'Scheduled Commercial Contracts to Oceano Technorail orders sending has finished with error.
<br/><br/>
Error code: @ERROR_CODE@
<br/>
Error message: @ERROR_MESSAGE@
<br/><br/>
@ERROR_COUNT@/@TOTAL_COUNT@ orders were processed with errors:
<br/>
@ERROR_DETAILS@
'

	IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @notificationId AND [LanguageID] = @languageId AND [ChannelID] =  @channelId)
	BEGIN
		INSERT INTO [dbo].[NotificationTemplate] ([NotificationID], [LanguageID], [ChannelID], [MailFormat], [TemplateTitle], [TemplateContent], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy])
		VALUES (@notificationId, @languageId, @channelId, @mailFormat, @templateTitle, @templateContent,  @createdOn, @createdBy, NULL, NULL)
	END	
	
COMMIT 