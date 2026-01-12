USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy NVARCHAR(50) = 'system'
	
	DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'it')
	DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'default')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')

	DECLARE @notificationTypeId INT = 66
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'SMS Activation Code Reminder')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'SMS Activation Code Reminder', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END


	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'IDORDINE')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'IDORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'DATAORDINE')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'DATAORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
		
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PROFILENAME')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'PROFILENAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	DECLARE @templateTitle NVARCHAR(MAX) = N'Attivazione SMS Aruba, completa la procedura!'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'
<br/>Gentile Cliente,
<br/>ti ricordiamo che per procedere all’attivazione del servizio SMS Aruba con numero ordine @IDORDINE@ effettuato in data @DATAORDINE@ è necessario inserire il codice di attivazione ricevuto tramite SMS all’interno dell’apposito campo presente in <a href=''https://hosting.aruba.it/servizio-sms.aspx''>Area Clienti</a>.
<br/> 
<br/>Non hai ricevuto il codice di attivazione?
<br/>Accedi alla tua Area Clienti e richiedi un nuovo invio del codice tramite l’apposito link.
<br/> 
<br/>Non hai indicato il numero di cellulare oppure il numero inserito non è corretto?
<br/>In questo caso, per completare la procedura di attivazione del servizio, è necessario inviare la seguente documentazione tramite un ticket di assistenza aperto su: <a href=''http://assistenza.aruba.it''>http://assistenza.aruba.it</a>
<br/>-          Copia di un documento di identità valido e leggibile;
<br/>-          (Solo per possessori di P. IVA) Dichiarazione sostitutiva di Certificazione allegata alla presente email, compilata e firmata.
<br/>
<br/><b>Cordiali Saluti</b>
<br/>____________________________
<br/><b>Customer Care Aruba S.p.A.</b>
<br/><a href=''www.aruba.it''>www.aruba.it</a>
<br/><a href=''assistenza.aruba.it''>assistenza.aruba.it</a>
<br/>____________________________
<br/>
'
--add profile if necessary @PROFILENAME@ 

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