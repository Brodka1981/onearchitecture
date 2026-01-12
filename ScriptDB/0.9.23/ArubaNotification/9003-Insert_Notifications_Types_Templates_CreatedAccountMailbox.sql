USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @svcTypeID int
	DECLARE @serviceTypeID int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	-----------------------------------------------------------------------		
	---------- Commercial Contract Orders Saved Upgrade -------------------
	-----------------------------------------------------------------------		
	    -- CreatedAccountMailbox = 48
        
        
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 48
    
    DECLARE @NotificationTypeDescription varchar(100)
	SET @NotificationTypeDescription = N'Account and Mailbox created'
      
	DECLARE @companyId int
	SET @companyId = 1

	DECLARE @brandId int
	SET @brandId = 2
	
	-- Notification Type check
	IF EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId and NotificationTypeDescription<>@NotificationTypeDescription )
	BEGIN
		RAISERROR ('NotificationTypes - Atttenzione, esiste gia un NotificationTypes con questi IDNotificationTypes ma con descrizione differente',1,1);
	END

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @NotificationTypeDescription )
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@NotificationTypeDescription, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	
	-- Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORD', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDORDINE', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END

	declare @TemplateContent nvarchar(max)
	declare @TemplateTitle nvarchar(max)

	--ID 21 MULTILINGUA – nuova versione
	--Inviata a seguito dell’iscrizione su Aruba se VIENE CREATA la casella durante l’iscrizione anagrafica
	--Oggetto: Benvenuto, ti confermiamo l‘iscrizione su Aruba
	
	set @TemplateTitle = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba' --era 'Conferma creazione nuovo utente (da ACCOUNT - da revisionare testo - id notif: 47)'
		
	set @TemplateContent = N'
 Gentile Cliente,
 <BR>di seguito i tuoi codici personali, con cui accedere alla tua Area Clienti, acquistare nuovi servizi, verificare lo stato degli ordini, gestire e rinnovare i servizi Aruba:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
 <BR>IMPORTANTE!
 <BR>Sulla casella di posta @aruba.it che hai appena creato, riceverai tutte le nostre comunicazioni in merito ad attivazioni, scadenze ed informazioni relative ai servizi acquistati.
 <BR>Ricorda di consultare regolarmente la tua nuova casella @aruba.it, per non perderti nessuna notizia!
 <BR> 
 <BR>Maggiori informazioni in merito alla casella di posta @aruba.it sono disponibili sul sito
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx</a> 
 <BR>
 <BR>Cordiali saluti 
 <BR>_____________________________________________ 
 <BR>Aruba S.p.A. 
 <BR>Servizio Clienti - Aruba.it 
 <BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a> 
 <BR><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a> 
 <BR>Call center: +39.0575.0505 Fax: +39.0575.862000 
 <BR>_____________________________________________
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>Subject: Welcome, we confirm your registration with Aruba
 <BR>Dear Customer,
 <BR>here below are your login details, which you will need to log in to your Customer Area, purchase new services, check the status of your orders, manage and renew your Aruba services:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
 <BR>IMPORTANT!
 <BR>At your new @aruba.it email address, you will receive all our communications related to activations, expiry dates and information on your services.
 <BR>Please remember to check your new @aruba.it account on a regular basis, so you don’t miss out on any news!
 <BR> 
 <BR>More information on your @aruba.it account is available at
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx</a> 
 <BR>
 <BR>Kind regards  
 <BR>_____________________________________________ 
 <BR>Aruba S.p.A. 
 <BR>Customer Service - Aruba.it 
 <BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a> 
 <BR><a href="http://support.aruba.it" target="_blank">http://support.aruba.it</a> 
 <BR>Phone: +39.0575.0505 Fax: +39.0575.862000 
 <BR>_____________________________________________
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>Asunto: Bienvenido, te confirmamos tu inscripción en Aruba
 <BR>Estimado Cliente,
 <BR>a continuación puedes encontrar tus códigos personales, con los cuales puedes acceder a tu Área Clientes, comprar nuevos servicios, comprobar el estado de los pedidos, gestionar y renovar los servicios de Aruba:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Contraseña: @PASSWORD@
 <BR>
 <BR>¡IMPORTANTE!
 <BR>En la cuenta de correo @aruba.it que acabas de crear, recibirás todas nuestras comunicaciones correspondientes con la activación, vencimiento e información relacionada con los servicios adquiridos.
 <BR>¡Recuerda consultar regularmente tu nueva cuenta @aruba.it, para no perderte ninguna noticia!
 <BR> 
 <BR>Más información relacionada con la cuenta de correo @aruba.it está disponible en la página
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx</a> 
 <BR>
 <BR>Saludos cordiales,
 <BR>_____________________________________________ 
 <BR>Aruba S.p.A. 
 <BR>Servicio Clientes - Aruba.it 
 <BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a> 
 <BR><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a> 
 <BR>Centralita: +39.0575.0505 Fax: +39.0575.862000 
 <BR>_____________________________________________
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>
 <BR>Betreff: Willkommen, wir bestätigen die Einschreibung auf Aruba
 <BR>Geschätzter Kunde,
 <BR>im Folgenden Ihre persönlichen Codes, um zu Ihrem Kundenbereich Zugriff zu haben, neue Serviceleistungen zu erwerben, den Status der Aufträge zu überprüfen, die Aruba-Serviceleistungen zu verwalten und zu erneuern:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
 <BR>WICHTIG!
 <BR>Auf dem E-Mail-Ordner @aruba.it, den Sie soeben erstellt haben, erhalten Sie alle unsere Mitteilungen bezüglich Aktivierungen, Fälligkeiten und Informationen hinsichtlich der erworbenen Serviceleistungen.
 <BR>Denken Sie daran, Ihren neuen Ordner @aruba.it regelmäßig zu Rate zu ziehen, um keine Nachricht zu verpassen!
 <BR> 
 <BR>Weitere Informationen bezüglich des E-Mail-Ordners @aruba.it sind verfügbar auf der Webseite
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba.aspx</a> 
 <BR>
 <BR>Mit freundlichen Grüßen 
 <BR>_____________________________________________ 
 <BR>Aruba S.p.A. 
 <BR>Kundenservice - Aruba.it 
 <BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a> 
 <BR><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a> 
 <BR>Call Center: +39.0575.0505 Fax: +39.0575.862000 
 <BR>_____________________________________________
 <BR>
 <BR>
	'

	-- Template
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle,@TemplateContent )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent,
		       TemplateTitle = @TemplateTitle,
		       [MailFormat] = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	
	

GO	
COMMIT
GO
