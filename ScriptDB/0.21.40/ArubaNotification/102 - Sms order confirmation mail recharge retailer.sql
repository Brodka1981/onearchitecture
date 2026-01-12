USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy NVARCHAR(50) = 'system'
	
	DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'it')
	DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE LOWER(IsoCode) = 'default')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')

	DECLARE @notificationTypeId INT = 58
	DECLARE @companyId INT = 1
	DECLARE @brandId INT = 2

	IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, N'Sms Order Saved Recharge Retailer')
	END
	
	DECLARE @insertedNotificationId INT	
	IF NOT EXISTS (SELECT 1 FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO Notification ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Sms Order Saved Recharge Retailer', @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ORDERID')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'SMSQUANTITY')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'SMSQUANTITY', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	--IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'DOMAINNAME')
	--BEGIN
	--	INSERT INTO Parameters
	--	VALUES (@insertedNotificationId, 'DOMAINNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	--END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PRICE')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'PRICE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'USERNAMEMOBYT')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'USERNAMEMOBYT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	--IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'PASSWORDMOBYT')
	--BEGIN
	--	INSERT INTO Parameters
	--	VALUES (@insertedNotificationId, 'PASSWORDMOBYT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	--END
	IF NOT EXISTS (SELECT 1 FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = 'DATAORDINE')
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, 'DATAORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END


	DECLARE @templateTitle NVARCHAR(MAX) = N'Conferma ordine di ricarica SMS Aruba nr: @ORDERID@'
	
	DECLARE @templateContent NVARCHAR(MAX) = N'
<br/>Gentile Cliente,
<br/>ti confermiamo la ricezione dell''ordine di ricarica del profilo SMS Aruba @USERNAMEMOBYT@.
<br/>
<br/><b>RIEPILOGO ORDINE</b>
<br/>Nr° Ordine: @ORDERID@
<br/>Data Ordine: @DATAORDINE@
<br/>Pacchetto SMS: @SMSQUANTITY@ SMS
<br/>Importo totale: @PRICE@ Euro iva inclusa
<br/> 
<br/><b>PAGAMENTO</b>
<br/>Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle apposite <a href=''http://guide.hosting.aruba.it/pagamenti-e-fatturazione.aspx''>guide</a>.
<br/>
<br/><b>ATTIVAZIONE RICARICA</b>
<br/>La conferma di attivazione della ricarica sarà inviata tramite email a seguito della registrazione del pagamento da parte di Aruba.
<br/>
<br/><b>STATO SERVIZIO</b>
<br/>All''interno della tua <a href=''https://hosting.aruba.it/servizio-sms.aspx''>Area Clienti</a>, accessibile con login e password Aruba, potrai trovare maggiori informazioni relative allo stato degli ordini e visualizzare il credito SMS residuo.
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
