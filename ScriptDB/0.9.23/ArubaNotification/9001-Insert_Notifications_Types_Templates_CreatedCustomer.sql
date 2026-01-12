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
	    -- CreateCustomer = 46 Customer created'
        
        
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 46
    
    DECLARE @NotificationTypeDescription varchar(100)
	SET @NotificationTypeDescription = N'Customer created'
      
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

	--ID 557 MULTILINGUA – vecchia versione technorail
	--Inviata a seguito dell’iscrizione su Aruba se NON VIENE creata la casella durante l’iscrizione anagrafica
	--Oggetto: Benvenuto, ti confermiamo l‘iscrizione su Aruba
	
 	set @TemplateTitle = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba'

	set @TemplateContent = N'	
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
<BR>--------------------------------------------------------------------------
<BR>Aruba.it Registrierungs-Bestätigung
<BR><BR>Sehr geehrter Kunde, 
<BR>hiermit bestätigen wir Ihnen die erfolgte Registrierung bei Aruba.it, es folgen die notwendigen Beglaubigungs Codes für Arubas Webseiten: 
 <BR>
 <BR>Login: @LOGIN@
 <BR>Password: @PASSWORD@
 <BR>
<BR><BR>Wir machen Sie darauf Aufmerksam dass diese Parameter benutzt werden können, um Zugang zu den Kundenbereich zu haben, um eventuelle kombinierte Dienstleistungen zu verwalten, um neue Dienstleistungen oder die Erneuerung zu beantragen.
<BR>_____________________________________________
<BR>Aruba S.p.A.
<BR>Kundendienst - Aruba.it
<BR><a href="http://www.aruba.it" target="_blank">http://www.aruba.it</a>
<BR><a href="http://kundendienst.aruba.it" target="_blank">http://kundendienst.aruba.it</a>
<BR>Call Center: +39.0575.0505
<BR>Fax: +39.0575.862000
<BR>_____________________________________________ 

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
