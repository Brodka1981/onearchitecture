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
	    -- CreatedAccount = 47 Account created'
        
        
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 47
    
    DECLARE @NotificationTypeDescription varchar(100)
	SET @NotificationTypeDescription = N'Account created'
      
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

	--ID 557 MULTILINGUA – nuova versione
	--Inviata a seguito dell’iscrizione su Aruba se NON VIENE creata la casella durante l’iscrizione anagrafica
	--Oggetto: Benvenuto, ti confermiamo l‘iscrizione su Aruba
	
 	set @TemplateTitle = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba'

	set @TemplateContent = N'	
 <BR>Gentile Cliente,
 <BR>di seguito i tuoi codici di accesso personali, con cui accedere alla tua Area Clienti, acquistare nuovi servizi, verificare lo stato degli ordini, gestire e rinnovare i servizi Aruba:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
 <BR>Ti ricordiamo inoltre, che puoi avere gratuitamente una casella email tipo ‘nomescelto@aruba.it’, cliccando sul link seguente:
 <BR><a href="https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@" target="_blank">https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@</a> 
 <BR>Potrai scegliere il nome e la password della casella, configurarla sul tuo client di posta ed utilizzare la Webmail Aruba.
 <BR>
 <BR>Maggiori informazioni per la configurazione delle caselle di posta sono disponibili sul sito
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx</a>  
 <BR>
 <BR>WEBMAIL
 <BR>Accesso Webmail: <a href="http://webmail.aruba.it" target="_blank">http://webmail.aruba.it</a>  
 <BR>Informazioni per l’utilizzo: <a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx</a>  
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
 <BR>Dear Customer,
 <BR>
 <BR>here below are your login details, which you will need to log in to your Customer Area, purchase new services, check the status of your orders, manage and renew your Aruba services:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
 <BR>We remind you that, you can get your own free email account (yourname@aruba.it), simply by clicking the following link:
 <BR><a href="https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@" target="_blank">https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@</a> 
 <BR>You can choose the name and password of the account, configure it on your email client and use the Aruba Webmail. 
 <BR>
 <BR>More information on how to configure email accounts is available at 
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx</a>  
 <BR>
 <BR>WEBMAIL
 <BR>Webmail available at: <a href="http://webmail.aruba.it" target="_blank">http://webmail.aruba.it</a>  
 <BR>Information on how to use it: <a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx</a>  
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
 <BR>Estimado Cliente,
 <BR>a continuación puedes encontrar tus códigos personales, con los cuales puedes acceder a tu Área Clientes, comprar nuevos servicios, comprobar el estado de los pedidos, gestionar o renovar los servicios de Aruba:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Contraseña: @PASSWORD@
 <BR>
 <BR>Te recordamos además, que puedes tener gratuitamente una cuenta de correo electrónico del tipo ‘nombrelegido@aruba.it’, haciendo clic en el siguiente enlace:
 <BR><a href="https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@" target="_blank">https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@</a> 
 <BR>Podrás elegir el nombre y la contraseña de la cuenta, configurarla en tu cliente de correo o usar el Webmail de Aruba.
 <BR>Más información para la configuración de las cuentas de correo está disponible en la página
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx</a>  
 <BR>WEBMAIL
 <BR>Acceso al Webmail: <a href="http://webmail.aruba.it" target="_blank">http://webmail.aruba.it</a>  
 <BR>Información para el uso: <a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx</a>  
 <BR>Saludos cordiales 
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
 <BR>Geschätzter Kunde,
 <BR>im Folgenden Ihre persönlichen Zugangsdaten, um zu Ihrem Kundenbereich Zugriff zu haben, neue Serviceleistungen zu erwerben, den Status der Aufträge zu überprüfen, die Aruba-Serviceleistungen zu verwalten und zu erneuern:
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
 <BR>Außerdem erinnern wir Sie daran, dass Sie kostenlos einen E-Mail-Ordner des Typs ‘nomescelto@aruba.it’ (‘gewählterName@aruba.it’) haben können, wenn Sie auf den folgenden Link klicken:
 <BR><a href="https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@" target="_blank">https://account.aruba.it/startarea/aruba/freeemail/it?IDOrdine=@IDORDINE@</a> 
 <BR>Sie können den Namen und das password des Ordners wählen, indem Sie Ihren Post-Client konfigurieren und die Webmail von Aruba verwenden.
 <BR>
 <BR>Weitere Informationen für die Konfiguration der E-Mail-Ordner sind verfügbar auf der Webseite
 <BR><a href="http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/configurazione-email-aruba.aspx</a>  
 <BR>
 <BR>WEBMAIL
 <BR>Zugang Webmail: <a href="http://webmail.aruba.it" target="_blank">http://webmail.aruba.it</a>  
 <BR>Informationen für die Verwendung: <a href="http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx" target="_blank">http://guide.hosting.aruba.it/email-aruba/utilizzo-email-aruba/webmail-aruba-completa-accesso-e-funzioni.aspx</a>  
 <BR>
 <BR>Mit freundlichen Grüßen 
 <BR>_____________________________________________ 
 <BR>Aruba S.p.A. 
 <BR>Kundenservice - Aruba.it 
 <BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a> 
 <BR><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a> 
 <BR>Call Center: +39.0575.0505 Fax: +39.0575.862000 
 <BR>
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
