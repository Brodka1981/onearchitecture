USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	----------------------------------------------------
	---------- Cloud Recharge Orders Saved -------------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 51

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'Cloud Recharge Order Confirmation Mail')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Cloud Recharge Order Confirmation Mail', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	--ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTAL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTAL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTAL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--TOTALWITHVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--ORDERDATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Aruba Cloud Conferma ordine nr: @ORDERID@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
	Gentile Cliente,
<BR>
ti ringraziamo per aver scelto i servizi Cloud di Aruba e confermiamo di aver ricevuto l’ordine di ricarica nr: @ORDERID@ <br/>
di importo pari a Euro: @TOTAL@ + iva, richiesto in data @ORDERDATE@ 
<br>
<BR>
Importo totale dell’ordine iva inclusa Euro: @TOTALWITHVAT@ 
<br><br>
<b>Informazioni per il pagamento</b><br/>
Se hai utilizzato un voucher o se al termine dell''ordine in oggetto hai provveduto al pagamento online tramite PayPal o carta di credito, riceverai a breve l''email di avvenuta registrazione del pagamento. <br/> 
Se non hai effettuato il pagamento, oppure la transazione non è andata a buon fine, puoi effettuare il pagamento tramite il link <a href=''https://pagamenti.aruba.it/riepilogoordine.aspx?IDOrdine=@ORDERID@''>https://pagamenti.aruba.it/riepilogoordine.aspx?IDOrdine=@ORDERID@</a> 
In caso di pagamento online la registrazione è immediata.
<br><br>
In caso di primo ordine, a seguito della ricezione e registrazione del pagamento da parte di Aruba, riceverai un’e-mail contenente i dati di accesso al Pannello di Gestione di Aruba Cloud.
<br><br>
<b>SERVIZIO GRATUITO – Avviso Credito in scadenza</b><br/>
Aruba Cloud ti avverte quando il tuo credito sta per terminare!<br/>
In ogni momento, attraverso la tua Area Clienti personale accessibile con login e password Aruba, puoi impostare un valore soglia per il tuo credito, superato il quale ti verrà automaticamente inviata un’e-mail ed un SMS per ricordarti che il tuo credito sta per terminare.<br/>
Imposta subito il valore soglia nella tua <a href=''http://areaclienti.cloud.it/it/accesso-area-clienti''>Area Clienti</a> 
<br/><br/>
Cordiali saluti
<br>_____________________________________________
<br>Il team di Aruba Cloud
<br>
<br>
<a href=''http://www.cloud.it''>www.cloud.it</a><br>
<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><br>
_____________________________________________
'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle_IT,@TemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT = 'Aruba Cloud Conferma ordine nr: @ORDERID@'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
	Gentile Cliente,
<BR>
ti ringraziamo per aver scelto i servizi Cloud di Aruba e confermiamo di aver ricevuto l’ordine di ricarica nr: @ORDERID@ <br/>
di importo pari a Euro: @TOTAL@ + iva, richiesto in data @ORDERDATE@ 
<br>
<BR>
Importo totale dell’ordine iva inclusa Euro: @TOTALWITHVAT@ 
<br><br>
<b>Informazioni per il pagamento</b><br/>
Se hai utilizzato un voucher o se al termine dell''ordine in oggetto hai provveduto al pagamento online tramite PayPal o carta di credito, riceverai a breve l''email di avvenuta registrazione del pagamento. <br/> 
Se non hai effettuato il pagamento, oppure la transazione non è andata a buon fine, puoi effettuare il pagamento tramite il link <a href=''https://pagamenti.aruba.it/riepilogoordine.aspx?IDOrdine=@ORDERID@''>https://pagamenti.aruba.it/riepilogoordine.aspx?IDOrdine=@ORDERID@</a> 
In caso di pagamento online la registrazione è immediata.
<br><br>
In caso di primo ordine, a seguito della ricezione e registrazione del pagamento da parte di Aruba, riceverai un’e-mail contenente i dati di accesso al Pannello di Gestione di Aruba Cloud.
<br><br>
<b>SERVIZIO GRATUITO – Avviso Credito in scadenza</b><br/>
Aruba Cloud ti avverte quando il tuo credito sta per terminare!<br/>
In ogni momento, attraverso la tua Area Clienti personale accessibile con login e password Aruba, puoi impostare un valore soglia per il tuo credito, superato il quale ti verrà automaticamente inviata un’e-mail ed un SMS per ricordarti che il tuo credito sta per terminare.<br/>
Imposta subito il valore soglia nella tua <a href=''http://areaclienti.cloud.it/it/accesso-area-clienti''>Area Clienti</a> 
<br/><br/>
Cordiali saluti
<br>_____________________________________________
<br>Il team di Aruba Cloud
<br>
<br>
<a href=''http://www.cloud.it''>www.cloud.it</a><br>
<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><br>
_____________________________________________
'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_DEFAULT,@TemplateContent_DEFAULT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEFAULT,
		       TemplateTitle = @TemplateTitle_DEFAULT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	

GO	
COMMIT
GO
