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
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
		
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	----------------------------------------------------
	------ ESecurity Spid Order Activation Mail --------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 76

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity Spid Order Activation')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Spid Order Activation', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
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
	--IDMULTIORDINE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDMULTIORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDMULTIORDINE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--DATAORDINE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATAORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATAORDINE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--ACTIVATIONLINK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATIONLINK')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ACTIVATIONLINK', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Aruba ID – Ordine attivo, registra la tua identità!'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = 'Gentile Cliente,<br />
Ti informiamo che l''ordine nr: @IDMULTIORDINE@ del @DATAORDINE@ è stato attivato ed è quindi possibile procedere con la registrazione della tua identità digitale.<br />
<br />
<strong>CHE COSA DEVO FARE ADESSO?</strong><br />
Accedi al pannello di registrazione e inizia la registrazione della tua identità SPID!<br />
<br />
<strong>QUALI SARANNO I PROSSIMI STEP?</strong><br />
Per procedere all''attivazione della tua identità digitale occorre:<br />
<ul>
<li>Accedere al <a href="@ACTIVATIONLINK@">pannello di registrazione</a></li>
<li>Inserire e verificare tutti i dati come richiesto (ti consigliamo di tenere a portata di mano il telefono che desideri associare alla tua identità digitale, dato che su questo verranno inviati eventuali codici di attivazione o verifica);</li>
<li>Effettuare il riconoscimento;</li>
<li>Associare le credenziali all''identità SPID attraverso il <a href="https://selfcarespid.aruba.it/">Pannello Self Care</a>;</li>
</ul>
Procedendo con i vari step per l''attivazione del servizio, verranno fornite nel dettaglio tutte le informazioni necessarie.<br />
<br />
<strong>RICONOSCIMENTO DE VISU</strong><br />
Per procedere con l''attivazione della tua identità SPID ti sarà richiesto di effettuare il riconoscimento.<br />
Tutte le informazioni su come effettuarlo verranno fornite nel corso del processo di registrazione.<br />
Ti ricordiamo che potrai modificare la modalità di riconoscimento scelta anche successivamente.<br />
<br />
<strong>AREE DI GESTIONE</strong><br />
Di seguito ti forniamo una panoramica delle diverse aree di gestione che mettiamo a tua disposizione:<br />
<strong>Area Clienti: </strong>accessibile con login @aruba e relativa password, ti consente di visualizzare lo stato dei tuoi ordine ed accedere alle diverse aree tra cui, i pannelli di gestione dei tuoi servizi, l''area pagamento ecc.<br />
<strong>Pannello Self Care: </strong>si tratta del pannello di controllo della tua identità digitale attraverso il quale potrai procedere prima alla registrazione ed attivazione del servizio e, successivamente, alla gestione di tutti gli aspetti: modificare password, associare, sospendere o revocare credenziali e modificare dati.<br />
<strong>GUIDE E CONSIGLI DI UTILIZZO</strong><br />
Per una gestione più agevole del servizio ti consigliamo di visualizzare le nostre guide online:<br />
<br />
<strong>Cordiali Saluti</strong><br />
____________________________<br />
<strong>Customer Care Aruba S.p.A.</strong><br />
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br />'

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
	set @TemplateTitle_DEFAULT = 'Aruba ID – Ordine attivo, registra la tua identità!'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = 'Gentile Cliente,<br />
Ti informiamo che l''ordine nr: @IDMULTIORDINE@ del @DATAORDINE@ è stato attivato ed è quindi possibile procedere con la registrazione della tua identità digitale.<br />
<br />
<strong>CHE COSA DEVO FARE ADESSO?</strong><br />
Accedi al pannello di registrazione e inizia la registrazione della tua identità SPID!<br />
<br />
<strong>QUALI SARANNO I PROSSIMI STEP?</strong><br />
Per procedere all''attivazione della tua identità digitale occorre:<br />
<ul>
<li>Accedere al <a href="@ACTIVATIONLINK@">pannello di registrazione</a></li>
<li>Inserire e verificare tutti i dati come richiesto (ti consigliamo di tenere a portata di mano il telefono che desideri associare alla tua identità digitale, dato che su questo verranno inviati eventuali codici di attivazione o verifica);</li>
<li>Effettuare il riconoscimento;</li>
<li>Associare le credenziali all''identità SPID attraverso il <a href="https://selfcarespid.aruba.it/">Pannello Self Care</a>;</li>
</ul>
Procedendo con i vari step per l''attivazione del servizio, verranno fornite nel dettaglio tutte le informazioni necessarie.<br />
<br />
<strong>RICONOSCIMENTO DE VISU</strong><br />
Per procedere con l''attivazione della tua identità SPID ti sarà richiesto di effettuare il riconoscimento.<br />
Tutte le informazioni su come effettuarlo verranno fornite nel corso del processo di registrazione.<br />
Ti ricordiamo che potrai modificare la modalità di riconoscimento scelta anche successivamente.<br />
<br />
<strong>AREE DI GESTIONE</strong><br />
Di seguito ti forniamo una panoramica delle diverse aree di gestione che mettiamo a tua disposizione:<br />
<strong>Area Clienti: </strong>accessibile con login @aruba e relativa password, ti consente di visualizzare lo stato dei tuoi ordine ed accedere alle diverse aree tra cui, i pannelli di gestione dei tuoi servizi, l''area pagamento ecc.<br />
<strong>Pannello Self Care: </strong>si tratta del pannello di controllo della tua identità digitale attraverso il quale potrai procedere prima alla registrazione ed attivazione del servizio e, successivamente, alla gestione di tutti gli aspetti: modificare password, associare, sospendere o revocare credenziali e modificare dati.<br />
<strong>GUIDE E CONSIGLI DI UTILIZZO</strong><br />
Per una gestione più agevole del servizio ti consigliamo di visualizzare le nostre guide online:<br />
<br />
<strong>Cordiali Saluti</strong><br />
____________________________<br />
<strong>Customer Care Aruba S.p.A.</strong><br />
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br />'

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
