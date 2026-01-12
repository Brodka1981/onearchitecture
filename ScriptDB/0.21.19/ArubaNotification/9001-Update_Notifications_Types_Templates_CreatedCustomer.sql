USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	-----------------------------------------------------------------------		
	---------- Registrazione da carrello-------------------
	-----------------------------------------------------------------------		
	--ID 557 MULTILINGUA – vecchia versione technorail
	--Inviata a seguito dell’iscrizione su Aruba se NON VIENE creata la casella durante l’iscrizione anagrafica
	--Oggetto: Benvenuto, ti confermiamo l‘iscrizione su Aruba
	-- CreateCustomer = 46 Customer created'

	DECLARE @notificationTypeId int
      	DECLARE @TemplateContent nvarchar(max)
	DECLARE @TemplateTitle nvarchar(max)
	
	SET @notificationTypeId = 46
       	
	SET @TemplateTitle = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba'
	
	SET @TemplateContent = N'	
 Grazie per esserti iscritto su Aruba!
<BR>
Di seguito i tuoi codici di accesso personali:
<BR>
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@
<BR>
<BR>Potrai utilizzare questi parametri per accedere alla tua Area Clienti e controllare lo stato dei tuoi ordini e i servizi attivi.
<BR><BR>
Ti ricordiamo inoltre che potrai utilizzare gli stessi dati per l’acquisto, la gestione o il rinnovo di ulteriori servizi Aruba.
<br><br>
Cordiali saluti
<br>
_____________________________________________
<br>Aruba S.p.A.
<br>Servizio Clienti - Aruba.it
<br><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a>
<br><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a>
<br>Call center: +39.0575.0505
Fax: +39.0575.862000
<br>
_____________________________________________
<br>
--------------------------------------------------------------------------
<BR>Confirmación inscripción en Aruba.it
<BR><BR>Estimado cliente,
<BR>Le confirmamos la correcta inscripción en Aruba.it 
<BR>abajo los códigos necesarios para la autenticación en los sitios de Aruba:
<BR>
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@
<BR>
<BR>Se Le acuerda que dichos parametros podrán ser utilizados para acceder al área de clientes, para gestionar los eventuales servicios juntos, para la compra de nuovos servicios o para la renovación.
<BR>_____________________________________________
<BR>Aruba S.p.A.<BR>Servicios Clientes - Aruba.it
<BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a>
<BR><a href="http://asistencia.aruba.it" target="_blank">http://asistencia.aruba.it</a>
<BR>Centralita: +39.0575.0505<BR>Fax: +39.0575.862000
<BR>_____________________________________________ 
<BR>--------------------------------------------------------------------------
<BR>Confirmed subscription with Aruba.it<BR><BR>Dear customer,
<BR>we confirm your registration with Aruba.it;
<BR>here below are the access codes for websites with Aruba:
<BR>
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@
<BR>
<BR>We remind you that such parameters may be used to access the customer area, to manage any relevant service, to purchase new services or to renew existing ones.
<BR>_____________________________________________
<BR>Aruba S.p.A.
<BR>Customer Service - Aruba.it
<BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a>
<BR><a href="http://support.aruba.it" target="_blank">http://support.aruba.it</a>
<BR>Phone: +39.0575.0505
<BR>Fax: +39.0575.862000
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
