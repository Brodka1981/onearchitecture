USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy NVARCHAR(50) = 'system'
	
	DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'it')
	DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'default')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')

	DECLARE @insertedParameterTypeID_int INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'int')

	DECLARE @notificationTypeId INT = 69
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'SMS Send Expired Alert')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'SMS Send Expired Alert', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END
	
	/* Delete PROFILENAME Parameter*/
	IF EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PROFILENAME')
	BEGIN
		DELETE NotificationEventParameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PROFILENAME'
		DELETE Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PROFILENAME'
	END

	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'USERNAMEMOBYT')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'USERNAMEMOBYT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END


	DECLARE @templateTitle NVARCHAR(MAX) = N'Azzeramento credito SMS Aruba'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'
<br/>Gentile Cliente,
<br/>ti comunichiamo che il profilo SMS Aruba @USERNAMEMOBYT@ è stato automaticamente disattivato e gli SMS residui azzerati, in quanto non sono stati effettuati invii o ricariche negli ultimi 13 mesi.
<br/>
<br/>Ti ricordiamo che in ogni momento puoi effettuare un nuovo ordine attraverso il <a href="https://hosting.aruba.it/servizio-sms.aspx">sito web</a>.
<br/> 
<br/><b>Cordiali Saluti</b>
<br/>____________________________
<br/><b>Customer Care Aruba S.p.A.</b>
<br/><a href="www.aruba.it">www.aruba.it</a>
<br/><a href="assistenza.aruba.it">assistenza.aruba.it</a>
<br/>____________________________
<br/>
'

	IF NOT EXISTS (SELECT 1 FROM NotificationTemplate WHERE NotificationID = @insertedNotificationId AND LanguageID = @languageID_IT AND ChannelID =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO NotificationTemplate ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@templateTitle,@templateContent)
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @templateContent,
		       TemplateTitle = @templateTitle,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	IF NOT EXISTS (SELECT 1 FROM NotificationTemplate WHERE NotificationID = @insertedNotificationId AND LanguageID = @languageID_Default AND ChannelID =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO NotificationTemplate ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@templateTitle,@templateContent)
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @templateContent,
		       TemplateTitle = @templateTitle,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

GO	
COMMIT
GO