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
	
	DECLARE @languageID_EN int
	SET @languageID_EN = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'en')

	DECLARE @languageID_ES int
	SET @languageID_ES = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'es')
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	--------------------------------------------------------------------
	---------- SSL DV Certificate GeneratingErrorBlackList -------------
	--------------------------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 106

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'SSL DV Certificate GeneratingErrorBlackList')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'SSL DV Certificate GeneratingErrorBlackList', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	--NOMEDOMINIO
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NOMEDOMINIO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NOMEDOMINIO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = '@NOMEDOMINIO@: Mancata generazione certificato SSL DV'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,<br/>
ti informiamo che purtroppo non è stato possibile generare e installare il certificato SSL DV sul tuo sito con dominio @NOMEDOMINIO@ in quanto sono stati rilevati dei problemi di sicurezza.<br/>
<br/>
Ti invitiamo a leggere la <a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/verifica-sicurezza-sito-web-safe-browsing.aspx">nostra guida</a> che riporta tutti i passaggi da seguire per verificare la presenza di vulnerabilità e ripulire il tuo sito.<br/>
<br/>
Quando avrai ripristinato la situazione potrai richiedere nuovamente il certificato.<br/>
<br/>
<br/>
Cordiali Saluti<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="http://www.aruba.it/">www.aruba.it</a><br/>
assistenza.aruba.it<br/>
___________________________</br>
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
	set @TemplateTitle_DEFAULT = '@NOMEDOMINIO@: Mancata generazione certificato SSL DV'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,<br/>
ti informiamo che purtroppo non è stato possibile generare e installare il certificato SSL DV sul tuo sito con dominio @NOMEDOMINIO@ in quanto sono stati rilevati dei problemi di sicurezza.<br/>
<br/>
Ti invitiamo a leggere la <a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/verifica-sicurezza-sito-web-safe-browsing.aspx">nostra guida</a> che riporta tutti i passaggi da seguire per verificare la presenza di vulnerabilità e ripulire il tuo sito.<br/>
<br/>
Quando avrai ripristinato la situazione potrai richiedere nuovamente il certificato.<br/>
<br/>
<br/>
Cordiali Saluti<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="http://www.aruba.it/">www.aruba.it</a><br/>
assistenza.aruba.it<br/>
___________________________</br>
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
	
	----------------------------------------------------
	-------------------- MAIL EN -----------------------
	----------------------------------------------------

	declare @TemplateTitle_EN nvarchar(max)
	set @TemplateTitle_EN = '@NOMEDOMINIO@: No DV SSL certificate generated'
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = '
Dear Customer,<br/>
Unfortunately it has not been possible to generate and install the DV SSL certificate on your site with the domain @NOMEDOMINIO@ due to certain security issues.<br/>
<br/>
Please read <a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/verifica-sicurezza-sito-web-safe-browsing.aspx">our guide</a> which explains all the steps you should take in order to check for vulnerability and to clean up your site.<br/>
<br/>
Once you have rectified the situation you can request the certificate again.<br/>
<br/>
<br/>
Kind regards<br/>
___________________________<br/>
Aruba S.p.A. Customer Care<br/>
www.aruba.it<br/>
support.aruba.it<br/>
___________________________</br>
'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_EN AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_EN, @mailDeliveryChannelID,'Html',@TemplateTitle_EN,@TemplateContent_EN )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_EN,
		       TemplateTitle = @TemplateTitle_EN,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_EN 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	----------------------------------------------------
	-------------------- MAIL ES -----------------------
	----------------------------------------------------

	declare @TemplateTitle_ES nvarchar(max)
	set @TemplateTitle_ES = '@NOMEDOMINIO@: Fallida generación certificado SSL DV'
	
	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = '
Estimado Cliente,<br/>
te informamos que lamentablemente no ha sido posible generar e instalar el certificado SSL DV en tu sitio con dominio @NOMEDOMINIO@ dado que han sido detectados problemas de seguridad.<br/>
<br/>
Te invitamos a leer nuestra guía que hace referencia a todos los pasos a seguir para verificar la presencia de vulnerabilidades y volver a limpiar tu sitio.<br/>
<br/>
Cuando habrás restablecido la situación podrás solicitar nuevamente el certificado.<br/>
<br/>
<br/>
Saludos Cordiales<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
https://hosting.aruba.it/es/home.aspx <br/>
http://asistencia.aruba.it <br/>
___________________________</br>
'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_ES AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_ES, @mailDeliveryChannelID,'Html',@TemplateTitle_ES,@TemplateContent_ES )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_ES,
		       TemplateTitle = @TemplateTitle_ES,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_ES 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

GO	
COMMIT
GO