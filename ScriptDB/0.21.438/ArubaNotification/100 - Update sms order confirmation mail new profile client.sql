USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy NVARCHAR(50) = 'system'
	
	DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'it')
	DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'default')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')
	--DECLARE @insertedParameterTypeID_datetime INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'datetime')

	DECLARE @notificationTypeId INT = 56
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'Sms Order Saved New Profile Client')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Sms Order Saved New Profile Client', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END

	/* Delete LOGIN Parameter*/
	IF EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'LOGIN')
	BEGIN
		DELETE NotificationEventParameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'LOGIN'
		DELETE Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'LOGIN'
	END
	
	/* Delete ORDERID Parameter*/
	IF EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ORDERID')
	BEGIN
		DELETE NotificationEventParameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ORDERID'
		DELETE Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ORDERID'
	END
	
	/* Delete PRICE Parameter*/
	IF EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PRICE')
	BEGIN
		DELETE NotificationEventParameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PRICE'
		DELETE Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PRICE'
	END
	
	/* Delete SMSQUANTITY Parameter*/
	IF EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'SMSQUANTITY')
	BEGIN
		DELETE NotificationEventParameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'SMSQUANTITY'
		DELETE Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'SMSQUANTITY'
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
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'TIPOPACCHETTO')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'TIPOPACCHETTO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'IMPORTOTOTALECONIVA')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'IMPORTOTOTALECONIVA', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END

	DECLARE @templateTitle NVARCHAR(MAX) = N'Conferma ordine servizio SMS Aruba nr: @IDORDINE@'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'
<br/>Gentile Cliente,
<br/>ti confermiamo la ricezione dell''ordine per l''attivazione del tuo profilo SMS Aruba
<br/> 
<br/><b>RIEPILOGO ORDINE</b>
<br/>Nr. Ordine: @IDORDINE@
<br/>Data Ordine: @DATAORDINE@
<br/>Pacchetto SMS: @TIPOPACCHETTO@
<br/>Importo totale: @IMPORTOTOTALECONIVA@ Euro iva inclusa
<br/>
<br/>N.B: Il costo e le quantità di SMS indicati sono calcolati per invii in modalità alta.
<br/> 
<br/><b>PAGAMENTO</b>
<br/>Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href=''http://guide.hosting.aruba.it/pagamenti-e-fatturazione.aspx''>nostre guide</a>.
<br/>
<br/><b>ATTIVAZIONE SERVIZI</b>
<br/>La conferma di attivazione ed i parametri per l''utilizzo dei servizi saranno inviati tramite email a seguito della registrazione del pagamento da parte di Aruba, che si riserva la facoltà di verificare la veridicità dei dati e richiedere documenti comprovanti gli stessi prima di procedere all''attivazione del servizio.
<br/>
<br/><b>STATO SERVIZIO</b>
<br/>All''interno della tua <a href=''https://hosting.aruba.it/servizio-sms.aspx''>Area Clienti</a>, accessibile con login e password, potrai trovare maggiori informazioni relative allo stato dei servizi ordinati.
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
