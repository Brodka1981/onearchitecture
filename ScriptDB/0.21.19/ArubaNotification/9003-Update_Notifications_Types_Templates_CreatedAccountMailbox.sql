USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	-----------------------------------------------------------------------		
	---------- Registrazione account con creazione casella -------------------
	-----------------------------------------------------------------------		
	--ID 21 MULTILINGUA – nuova versione
	--Inviata a seguito dell’iscrizione su Aruba se VIENE CREATA la casella durante l’iscrizione anagrafica
	--Oggetto: Benvenuto, ti confermiamo l‘iscrizione su Aruba
	-- CreatedAccountMailbox = 48

	DECLARE @notificationTypeId int
      	DECLARE @TemplateContent nvarchar(max)
	DECLARE @TemplateTitle nvarchar(max)
	
	SET @notificationTypeId = 48
       	
	SET @TemplateTitle = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba'
	
	SET @TemplateContent = N'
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
 '


	--------------fine impostazione variabili------------------

	DECLARE @companyId int
	SET @companyId = 1

	DECLARE @brandId int
	SET @brandId = 2
	
	DECLARE @languageID_IT int
	DECLARE @mailDeliveryChannelID int
	DECLARE @insertedNotificationId int
	

	
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	SET @mailDeliveryChannelID = 1
	SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null and brandId=@brandId)

	if (@languageID_IT = NULL or @mailDeliveryChannelID=NULL or @insertedNotificationId= NULL)
	begin
		raiserror(1,1,1)
	end
	
	-- Update Template
	
	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent,
	       TemplateTitle = @TemplateTitle
	WHERE [NotificationID] = @insertedNotificationId 
	AND [LanguageID] = @languageID_IT 
	AND [ChannelID] =  @mailDeliveryChannelID


GO	
COMMIT
GO
