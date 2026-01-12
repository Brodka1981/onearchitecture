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
	------------------ OTP Delivered -------------------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 118

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity Spid OTP Delivered')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Spid OTP Delivered', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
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
	--TRACKING
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TRACKING')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TRACKING', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TIPOLOGIAKIT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TIPOLOGIAKIT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TIPOLOGIAKIT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--INDIRIZZOSPEDIZIONE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'INDIRIZZOSPEDIZIONE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'INDIRIZZOSPEDIZIONE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--COMUNESPEDIZIONE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMUNESPEDIZIONE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMUNESPEDIZIONE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END		

	--PROVSPEDIZIONE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PROVSPEDIZIONE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PROVSPEDIZIONE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END		
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Aruba ID - Spedizione dispositivi aggiuntivi'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile cliente,<br />
ti confermiamo che il tuo ordine è stato spedito.<br />
Potrai controllare lo stato dell’invio inserendo il numero di spedizione all’interno della pagina dedicata del corriere <a href="https://www.gls-italy.com/it/servizi-per-destinatari/ricerca-spedizione">https://www.gls-italy.com/it/servizi-per-destinatari/ricerca-spedizione</a><br />
<br />
NUMERO DI SPEDIZIONE: @TRACKING@<br />
<br />
Di seguito ti riepiloghiamo i dettagli della spedizione:<br />
<br />
Tipologia dispositivo: @TIPOLOGIAKIT@<br />
Indirizzo: @INDIRIZZOSPEDIZIONE@<br />
Comune: @COMUNESPEDIZIONE@<br />
Provincia: @PROVSPEDIZIONE@<br />
<br />
Una volta ricevuto il dispositivo potrai accedere alla sezione "Gestione Credenziali" del <a href="https://selfcarespid.aruba.it/#/login">Pannello Self Care</a> ed associarlo alla tua identità SPID seguendo le indicazioni riportate a video.<br />
<br />
Per maggiori dettagli è disponibile un’apposita guida alla pagina<br />
<a href="http://guide.pec.it/spid/gestione-utilizzo/associazione-livello-spid-2-dispositivi-fisici.aspx">http://guide.pec.it/spid/gestione-utilizzo/associazione-livello-spid-2-dispositivi-fisici.aspx</a><br />
<br />
<b>Cordiali Saluti</b><br />
________________________<br />
<b>Customer Care Aruba S.p.A.</b><br />
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
<b>____________________________</b><br/>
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
	set @TemplateTitle_DEFAULT = 'Aruba ID - Spedizione dispositivi aggiuntivi'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile cliente,<br />
ti confermiamo che il tuo ordine è stato spedito.<br />
Potrai controllare lo stato dell’invio inserendo il numero di spedizione all’interno della pagina dedicata del corriere <a href="https://www.gls-italy.com/it/servizi-per-destinatari/ricerca-spedizione">https://www.gls-italy.com/it/servizi-per-destinatari/ricerca-spedizione</a><br />
<br />
NUMERO DI SPEDIZIONE: @TRACKING@<br />
<br />
Di seguito ti riepiloghiamo i dettagli della spedizione:<br />
<br />
Tipologia dispositivo: @TIPOLOGIAKIT@<br />
Indirizzo: @INDIRIZZOSPEDIZIONE@<br />
Comune: @COMUNESPEDIZIONE@<br />
Provincia: @PROVSPEDIZIONE@<br />
<br />
Una volta ricevuto il dispositivo potrai accedere alla sezione "Gestione Credenziali" del <a href="https://selfcarespid.aruba.it/#/login">Pannello Self Care</a> ed associarlo alla tua identità SPID seguendo le indicazioni riportate a video.<br />
<br />
Per maggiori dettagli è disponibile un’apposita guida alla pagina<br />
<a href="http://guide.pec.it/spid/gestione-utilizzo/associazione-livello-spid-2-dispositivi-fisici.aspx">http://guide.pec.it/spid/gestione-utilizzo/associazione-livello-spid-2-dispositivi-fisici.aspx</a><br />
<br />
<b>Cordiali Saluti</b><br />
________________________<br />
<b>Customer Care Aruba S.p.A.</b><br />
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
<b>____________________________</b><br/>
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
