USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @notificationTypeID int
	SET @notificationTypeID = 46

	DECLARE @company int
	SET @company = 1

	DECLARE @languageId int
	SET @languageId = (select [LanguageID] from [Languages] where [IsoCode] = 'it')
	
	DECLARE @notificationID int
	SET @notificationID = (select [NotificationID] from [Notification] where [NotificationTypeID] = @notificationTypeID and [CompanyID] = @company)
	
	declare @TemplateTitle nvarchar(1000)	
	set @TemplateTitle = 'Benvenuto, ti confermiamo l’iscrizione su @BRAND_NAME@'
	
	declare @TemplateContent nvarchar(max)
	set @TemplateContent = '		
Grazie per esserti iscritto su @BRAND_NAME@!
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
<BR>Confirmación inscripción en @BRAND_NAME@
<BR><BR>Estimado cliente,
<BR>Le confirmamos la correcta inscripción en @BRAND_NAME@! 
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
<BR>Confirmed subscription with @BRAND_NAME@!<BR><BR>Dear customer,
<BR>we confirm your registration with @BRAND_NAME@!;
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
	
	----------------------------------------------------
	--------------- INSERT PARAMETER ------------------
	----------------------------------------------------
	
	  IF NOT EXISTS (SELECT * FROM [Parameters] WHERE [NotificationID] = @notificationID AND [ParameterName] = 'BRAND_NAME')
	  BEGIN
		  INSERT INTO [Parameters] ([NotificationID], [ParameterName], [ParameterTypeID], [IsMandatory], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]) 
		  VALUES  (@notificationID, 'BRAND_NAME', 1, 1, GETDATE(), 'system', null, null)
	  END

	
	
	----------------------------------------------------
	-------------- UPDATE MAIL TEMPLATE ----------------
	----------------------------------------------------
	UPDATE [NotificationTemplate] SET [TemplateContent] = @TemplateContent, [TemplateTitle] = @TemplateTitle WHERE [NotificationID] = @notificationID AND [LanguageID] = @languageId

COMMIT
GO
