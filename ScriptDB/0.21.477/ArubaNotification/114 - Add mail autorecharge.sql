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
	DECLARE @insertedParameterTypeID_section INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'section')

	DECLARE @notificationTypeId INT = 132
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'Sms Activated Autorecharge')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Sms Activated Autorecharge', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'USERNAMESMS')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'USERNAMESMS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'CREDITCARDNUMBER')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'CREDITCARDNUMBER', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PAYPALACCOUNT')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'PAYPALACCOUNT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'METODOPAGAMENTO')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'METODOPAGAMENTO', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	DECLARE @templateTitle NVARCHAR(MAX) = N'Attivazione ricarica automatica SMS'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'
Gentile cliente,
<br/>confermiamo che la ricarica automatica è stata attivata sul tuo profilo SMS @USERNAMESMS@.
<br/>
<br/>Ti comunichiamo inoltre la corretta registrazione 
{METODOPAGAMENTO=CreditCard}
della carta di credito nr. @CREDITCARDNUMBER@.
{/METODOPAGAMENTO}
{METODOPAGAMENTO=PayPal}
dell''account PayPal @PAYPALACCOUNT@.
{/METODOPAGAMENTO}
<br/>
<br/>La ricarica verrà eseguita automaticamente in base ai parametri che hai indicato sull''<a href="https://hosting.aruba.it/servizio-sms.aspx">Area Clienti</a> e in qualsiasi momento potrai modificarne le impostazioni o chiederne la disattivazione.
<br/>
<br/>Ti ricordiamo inoltre che potrai gestire le impostazioni dei tuoi metodi di pagamento accedendo al sito <a href="https://pagamenti.aruba.it/">Pagamenti Aruba</a>.
<br/>
<br/><b>Cordiali Saluti</b>
<br/>____________________________
<br/><b>Customer Care Aruba S.p.A.</b>
<br/><a href="https://www.aruba.it/">www.aruba.it</a>
<br/><a href="http://assistenza.aruba.it/">assistenza.aruba.it</a>
<br/>____________________________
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