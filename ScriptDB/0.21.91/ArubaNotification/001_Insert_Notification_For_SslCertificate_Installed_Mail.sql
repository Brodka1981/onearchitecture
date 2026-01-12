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

	-----------------------------------------------------
	---------- SSL DV Certificate Installed -------------
	-----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 105

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'SSL DV Certificate Installed')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'SSL DV Certificate Installed', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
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
	set @TemplateTitle_IT = '@NOMEDOMINIO@: Conferma installazione certificato SSL DV'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,<br/>
ti informiamo che il certificato SSL DV è stato correttamente generato e installato sul tuo sito con dominio @NOMEDOMINIO@.<br/>
<br/>
Ti ricordiamo che, grazie al certificato, il tuo sito adesso è raggiungibile con protocollo di comunicazione sicura su Internet (https). Per consentire un accesso sicuro a tutti i tuoi utenti ti consigliamo anche di fornire sempre il link del tuo sito completo di https: https://@NOMEDOMINIO@<br/>
<br/>
In qualunque momento potrai disattivare o revocare il certificato accedendo al pannello di controllo con le tue credenziali.<br/>
<br/>
<a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/certificato-ssl.aspx">Consulta la nostra guida</a> per maggiori informazioni.<br/>
<br/>
<br/>
Cordiali Saluti<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="http://www.aruba.it/">www.aruba.it</a><br/>
assistenza.aruba.it<br/>
___________________________<br/>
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
	set @TemplateTitle_DEFAULT = '@NOMEDOMINIO@: Conferma installazione certificato SSL DV'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,<br/>
ti informiamo che il certificato SSL DV è stato correttamente generato e installato sul tuo sito con dominio @NOMEDOMINIO@.<br/>
<br/>
Ti ricordiamo che, grazie al certificato, il tuo sito adesso è raggiungibile con protocollo di comunicazione sicura su Internet (https). Per consentire un accesso sicuro a tutti i tuoi utenti ti consigliamo anche di fornire sempre il link del tuo sito completo di https: https://@NOMEDOMINIO@<br/>
<br/>
In qualunque momento potrai disattivare o revocare il certificato accedendo al pannello di controllo con le tue credenziali.<br/>
<br/>
<a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/certificato-ssl.aspx">Consulta la nostra guida</a> per maggiori informazioni.<br/>
<br/>
<br/>
Cordiali Saluti<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="http://www.aruba.it/">www.aruba.it</a><br/>
assistenza.aruba.it<br/>
___________________________<br/>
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
	set @TemplateTitle_EN = '@NOMEDOMINIO@: Confirmation of DV SSL certificate installation'
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = '
Dear Customer,<br/>
We confirm that the DV SSL certificate has been generated and installed correctly on your site with the domain @NOMEDOMINIO@.<br/>
<br/>
Thanks to the certificate, your site can now be accessed through a protocol for secure communication over the Internet (https).<br/>
<br/>
You can disable or revoke the certificate at any time by accessing the control panel with your login details.<br/>
<br/>
<br/>
Kind regards<br/>
___________________________<br/>
Aruba S.p.A. Customer Care<br/>
www.aruba.it<br/>
support.aruba.it<br/>
___________________________<br/>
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
	set @TemplateTitle_ES = '@NOMEDOMINIO@: Confirmación instalación certificado SSL DV'
	
	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = '
Estimado Cliente,<br/>
te informamos que el certificado SSL DV fue correctamente generado e instalado en tu sitio con dominio @NOMEDOMINIO@.<br/>
<br/>
Te recordamos que, gracias al certificado, tu sitio es ahora accesible a través del protocolo seguro de transferencia en Internet (https).<br/>
<br/>
En cualquier momento podrás desactivar o revocar el certificado accediendo al panel de control con tus credenciales.<br/>
<br/>
<br/>
Saludos Cordiales<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
https://hosting.aruba.it/es/home.aspx <br/>
http://asistencia.aruba.it <br/>
___________________________<br/>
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
