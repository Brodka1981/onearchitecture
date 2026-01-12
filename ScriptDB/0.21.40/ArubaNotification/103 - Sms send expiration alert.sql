USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy NVARCHAR(50) = 'system'
	
	DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'it')
	DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'default')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')

	DECLARE @notificationTypeId INT = 64
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'SMS Send Expiration Alert')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'SMS Send Expiration Alert', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PROFILENAME')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'PROFILENAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'LASTUSEDATE')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'LASTUSEDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	DECLARE @templateTitle NVARCHAR(MAX) = N'Prossimo azzeramento credito SMS Aruba'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'
<br/>Gentile Cliente,
<br/>ti ricordiamo che il tuo profilo SMS Aruba numero @PROFILENAME@ non risulta utilizzato dal @LASTUSEDATE@.
<br/> 
<br/>Ricarica subito il tuo profilo attraverso l’Area Clienti oppure effettua un invio utilizzando gli SMS residui!
<br/> 
<br/>Ti ricordiamo che, trascorsi 12 mesi dalla data dell’ultimo utilizzo senza che sia stato fatto alcun invio o ricarica, il profilo verrà disattivato e gli SMS residui azzerati.
<br/> 
<br/><b>Cordiali Saluti</b>
<br/>____________________________
<br/><b>Customer Care Aruba S.p.A.</b>
<br/><a href=''www.aruba.it''>www.aruba.it</a>
<br/><a href=''assistenza.aruba.it''>assistenza.aruba.it</a>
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