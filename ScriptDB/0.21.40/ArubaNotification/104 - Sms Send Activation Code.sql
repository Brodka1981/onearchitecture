USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy NVARCHAR(50) = 'system'
	
	DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'it')
	DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'default')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Sms')
	DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')

	DECLARE @notificationTypeId INT = 65
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'Sms Send Activation Code')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Sms Send Activation Code', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ACTIVATIONCODE')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'ACTIVATIONCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PROFILENAME')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'PROFILENAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END


	DECLARE @templateTitle NVARCHAR(MAX) = N'Sms Activation Code'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'SMS Aruba -profilo @PROFILENAME@: questo è il tuo codice di attivazione: @ACTIVATIONCODE@. Inseriscilo nell''apposito campo nella tua Area Clienti'

	IF NOT EXISTS (SELECT 1 FROM NotificationTemplate WHERE NotificationID = @insertedNotificationId AND LanguageID = @languageID_IT AND ChannelID =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO NotificationTemplate ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText',@templateTitle,@templateContent)
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @templateContent,
		       TemplateTitle = @templateTitle,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	IF NOT EXISTS (SELECT 1 FROM NotificationTemplate WHERE NotificationID = @insertedNotificationId AND LanguageID = @languageID_Default AND ChannelID =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO NotificationTemplate ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'PlainText',@templateTitle,@templateContent)
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @templateContent,
		       TemplateTitle = @templateTitle,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	

GO	
COMMIT
GO
