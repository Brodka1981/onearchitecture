USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'
	
	DECLARE @defaultSender VARCHAR(255) 
	SET @defaultSender = N'Aruba Pec <comunicazioni@staff.aruba.it>'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_section int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')

	----------------------------------------------------
	---------- Cloud Recharge Orders Saved -------------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 70

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity Spid Order First Purchase Confirmation Mail')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Spid Order First Purchase Confirmation Mail', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
		
		UPDATE [dbo].[Notification]
		SET [DefaultSender] = @defaultSender
		WHERE [NotificationID] = @insertedNotificationId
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
	
	--OTPDETAIL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OTPDETAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OTPDETAIL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--PAYMENT_TYPE
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PAYMENT_TYPE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'PAYMENT_TYPE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END

	--IDENTITY_ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--IDENTITY_TYPE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_TYPE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_TYPE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--IDENTITY_DURATION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_DURATION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_DURATION', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--IDENTITY_PRICE_WITHOUTVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_PRICE_WITHOUTVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_PRICE_WITHOUTVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--DE_VISU_TYPE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DE_VISU_TYPE_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DE_VISU_TYPE_SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--DE_VISU_ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DE_VISU_ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DE_VISU_ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--DE_VISU_PRICE_WITHOUTVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DE_VISU_PRICE_WITHOUTVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DE_VISU_PRICE_WITHOUTVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--PAYMENT_SECTION
	IF EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PAYMENT_SECTION')
	BEGIN
		
		DELETE [ArubaNotification].[dbo].[NotificationEventParameters]
		WHERE NotificationID = @insertedNotificationId 
		   AND ParameterName = N'PAYMENT_SECTION' 
		
		DELETE [dbo].[Parameters]
		 WHERE NotificationID = @insertedNotificationId 
		   AND ParameterName = N'PAYMENT_SECTION'
	END
	
	--PAYMENT_SECTION
	IF EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CREDENTIAL_SECTION')
	BEGIN
		
		DELETE [ArubaNotification].[dbo].[NotificationEventParameters]
		WHERE NotificationID = @insertedNotificationId 
		   AND ParameterName = N'CREDENTIAL_SECTION' 

		DELETE [dbo].[Parameters]
		 WHERE NotificationID = @insertedNotificationId 
		   AND ParameterName = N'CREDENTIAL_SECTION'
	END

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Aruba ID - Conferma ordine nr°: @ORDERID@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
	Gentile Cliente,<br/>
grazie per aver scelto Aruba ID.<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: <b>@ORDERID@</b><br/>
Data Ordine: <b>@ORDERDATE@</b><br/>
Totale: <b>@TOTALWITHVAT@ Euro iva inclusa</b><br/>
<br/>
<b>PAGAMENTO</b><br/>
Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href=''https://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx''>apposite guide</a>.

<br/><br/>
<b>CHE COSA DEVO FARE ADESSO?</b><br/>
Se non hai già pagato online, esegui il pagamento ed attendi l’email di Aruba in cui potrai trovare il link e tutte le informazioni necessarie per accedere al pannello di registrazione ed iniziare a configurare la tua identità digitale.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con login @aruba.it e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>RIEPILOGO SERVIZI RICHIESTI</b><br/>
<br/>

<b>CREDENZIALE SPID</b><br/>
ID ordine: @IDENTITY_ORDERID@<br/>
Tipo credenziale: @IDENTITY_TYPE@<br/>
Durata: @IDENTITY_DURATION@ anno/i<br/>
Prezzo: @IDENTITY_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
<br/>

<b>SUPPORTI AGGIUNTIVI</b><br/>
<br/>
@OTPDETAIL@
<br/>

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_PERSON}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Di Persona<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_TS_CNS}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Tessera Sanitaria - Carta Nazionale dei Servizi o Carta d''Identità Elettronica<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_SIGNATURE}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Firma<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_DEVISU_ONLINE}
<b>RICONOSCIMENTO DE VISU</b><br/>
ID ordine: @DE_VISU_ORDERID@<br/>
Tipo riconoscimento: Online<br/>
Prezzo: @DE_VISU_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
{/DE_VISU_TYPE_SECTION}
<br/>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell’identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta anche successivamente. 
<br/><br/>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br/>
<br/>'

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
	set @TemplateTitle_DEFAULT = 'Aruba ID - Conferma ordine nr°: @ORDERID@'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
	Gentile Cliente,<br/>
grazie per aver scelto Aruba ID.<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: <b>@ORDERID@</b><br/>
Data Ordine: <b>@ORDERDATE@</b><br/>
Totale: <b>@TOTALWITHVAT@ Euro iva inclusa</b><br/>
<br/>
<b>PAGAMENTO</b><br/>
Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href=''https://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx''>apposite guide</a>.

<br/><br/>
<b>CHE COSA DEVO FARE ADESSO?</b><br/>
Se non hai già pagato online, esegui il pagamento ed attendi l’email di Aruba in cui potrai trovare il link e tutte le informazioni necessarie per accedere al pannello di registrazione ed iniziare a configurare la tua identità digitale.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con login @aruba.it e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>RIEPILOGO SERVIZI RICHIESTI</b><br/>
<br/>

<b>CREDENZIALE SPID</b><br/>
ID ordine: @IDENTITY_ORDERID@<br/>
Tipo credenziale: @IDENTITY_TYPE@<br/>
Durata: @IDENTITY_DURATION@ anno/i<br/>
Prezzo: @IDENTITY_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
<br/>

<b>SUPPORTI AGGIUNTIVI</b><br/>
<br/>
@OTPDETAIL@
<br/>

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_PERSON}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Di Persona<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_TS_CNS}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Tessera Sanitaria - Carta Nazionale dei Servizi o Carta d''Identità Elettronica<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_SIGNATURE}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Firma<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_DEVISU_ONLINE}
<b>RICONOSCIMENTO DE VISU</b><br/>
ID ordine: @DE_VISU_ORDERID@<br/>
Tipo riconoscimento: Online<br/>
Prezzo: @DE_VISU_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
{/DE_VISU_TYPE_SECTION}
<br/>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell’identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta anche successivamente. 
<br/><br/>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br/>
<br/>'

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
