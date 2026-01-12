USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int

	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')

	-----------------------------------------------------------------------		
	---------------------- Login Created --------------------------
	-----------------------------------------------------------------------		
	
	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=30)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (30, N'Login created')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 30 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Login created', 1, 2, 30, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 30 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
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
		
	declare @TemplateTitle nvarchar(max)
	set @TemplateTitle = 'Conferma creazione nuova Login'
	
	declare @TemplateContent nvarchar(max)
	set @TemplateContent = N'Gentile Cliente,
<BR>con la presente Le confermiamo la creazione della nuova Login e relativa Password per l’autenticazione sui siti di Aruba.

<BR><BR>Di seguito i nuovi codici:

<BR><BR>Login: @LOGIN@
<BR>Password: @PASSWORD@

<BR><BR>Tali parametri potranno essere utilizzati per accedere all''area clienti, per gestire gli eventuali servizi ad essi abbinati, per l''acquisto di nuovi servizi o per il rinnovo.

<BR><BR>Ricordiamo inoltre che la generazione di una nuova Login comprende:

<BR><BR>• Una casella gratuita @aruba.it; 
<BR>• Webmail per la consultazione dei propri messaggi;
<BR>• Connessione dial-up ad Aruba free Internet (connessione dial-up disponibile in Italia).

<BR><BR>CASELLA @ARUBA.IT
<BR>Qualora non abbia ancora provveduto alla creazione della casella di posta elettronica @aruba.it, potrà farlo accedendo alla pagina http://free.aruba.it/arubamailbox/FreeEmail.asp?IDOrdine=@IDORDINE@ scegliendo il nome della casella e relativa password.

<BR><BR>Maggiori informazioni per la configurazione delle caselle di posta:
<BR>http://kb.aruba.it/KB/a671/configurazione-caselle-arubait-technetit.aspx 

<BR><BR>WEBMAIL
<BR>Accesso Webmail: http://webmail.aruba.it
<BR>Informazioni per l’utilizzo: http://kb.aruba.it/KB/c480/03-webmail.aspx 


<BR><BR><BR>CONNESSIONE ARUBA FREE INTERNET
<BR>Per effettuare la connessione è necessario configurare la connessione Aruba free internet, utilizzando il numero unico nazionale e Login e Password di seguito riportate: 

<BR><BR>Numero Unico Nazionale: 7020001060
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@

<BR> <BR>Maggiori informazioni per la configurazione della connessione:
<BR>http://free.aruba.it/help.asp

<BR><BR>LINK UTILI
<BR>Home Aruba: http://www.aruba.it
<BR>Assistenza: http://assistenza.aruba.it/
<BR>Guide e Informazioni Utili: http://kb.aruba.it


<BR><BR><BR>Distinti Saluti
<BR>________________________
<BR>Aruba S.p.A.
<BR>Servizio Clienti - Aruba.it
<BR>http://www.aruba.it
<BR>http://assistenza.aruba.it
<BR>Call center: +39.0575.0505
<BR>Fax: +39.0575.862000
<BR>________________________


<BR><BR><BR>=======================================================================


<BR><BR><BR>SUBJECT: New Login created successfully

<BR><BR>Dear Customer, 
<BR>we confirm that the new Login and relevant Password to access Aruba websites were created successfully. 

<BR><BR>Here are the new codes:

<BR><BR>Login: @LOGIN@
<BR>Password: @PASSWORD@

<BR><BR>These parameters may be used to access the customer area, to manage any relevant service, to purchase new services or to renew existing ones.

<BR><BR>We also remind you that for each Login that you generate, you get:

<BR><BR>• A free @aruba.it email account; 
<BR>• Webmail to check your messages;
<BR>• Dial-up connection to Aruba free Internet (dial-up connection available only in Italy).

<BR><BR>@ARUBA.IT ACCOUNT 
<BR>If you have not yet created your @aruba.it email account, you can do so at  http://free.aruba.it/arubamailbox/FreeEmail.asp?IDOrdine=@IDORDINE@ and choose the name of the account and relevant password.

<BR><BR>For more information on the configuration of email accounts go to:
<BR>http://kb-en.aruba.it/KB/a2537/account-configuration-arubait-and-technetit.aspx  

<BR><BR>WEBMAIL
<BR>Webmail access at: http://webmail.aruba.it
<BR>For information on how to use it go to: http://kb-en.aruba.it/KB/c556/03-webmail.aspx 


<BR><BR><BR>ARUBA FREE INTERNET CONNECTION
<BR>To make the connection you need to configure the Aruba free internet connection, using the provided national number and the following Login and Password: 

<BR><BR>National Number: 7020001060
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@

<BR> <BR>For more  information on how to configure the connection go to:
<BR>http://free.aruba.it/help.asp

<BR><BR>USEFUL LINKS 
<BR>Aruba Home page: http://hosting.aruba.it/index.asp?Lang=EN 
<BR>Support: http://support.aruba.it
<BR>Guides and Useful Information: http://kb-en.aruba.it



<BR><BR><BR>Kind regards 
<BR>________________________
<BR>Aruba S.p.A.
<BR>Customer Service - Aruba.it
<BR>http://www.aruba.it
<BR>http://support.aruba.it
<BR>Phone: +39.0575.0505
<BR>Fax: +39.0575.862000
<BR>_____________________



<BR><BR><BR>=======================================================================

<BR><BR>ASUNTO: Confirmación de Creación nuevo Login

<BR><BR>Estimado Cliente, 
<BR>con este mail Le confirmamos la creación del nuevo Login y del Password correspondiente para la autenticación en los sitios de Aruba.

<BR><BR>Abajo los nuevos códigos:

<BR><BR>Login: @LOGIN@
<BR>Password: @PASSWORD@

<BR><BR>Estos parametros podrán ser utilizados para acceder al área de clientes, para gestionar los eventuales servicios juntos, para la compra de nuovos servicios o para la renovación.

<BR><BR>Además recordamos que la creación de un nuevo Login incluye:

<BR><BR>• Una cuenta gratuita @aruba.it; 
<BR>• Webmail para la consultación de sus mensajes;
<BR>• Conexión dial-up a Aruba free Internet (conexión dial-up disponible en Italia).

<BR><BR>CUENTA @ARUBA.IT
<BR>En caso de que aún no haya proveído con la creación de la cuenta de correo electrónico @aruba.it, podrá hacerlo al acceder a la página http://free.aruba.it/arubamailbox/FreeEmail.asp?IDOrdine=@IDORDINE@ al seleccionar el nombre de la cuenta y el password correspondiente.

<BR><BR>Más información para la configuración de las cuentas de correo:
<BR>http://kb-es.aruba.it/KB/a1749/configuracin-de-la-cuenta-arubait-technetit.aspx  

<BR><BR>WEBMAIL
<BR>Acceso Webmail: http://webmail.aruba.it
<BR>Información para la utilización: http://kb-es.aruba.it/KB/c554/03-webmail.aspx 


<BR><BR><BR>CONEXIÓN ARUBA FREE INTERNET
<BR>Para efectuar la conexión es necesario configurar la conexión Aruba free internet, al utilizar el número único nacional y el Login y el Password reportados abajo: 

<BR><BR>Número Único Nacional: 7020001060
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@

<BR> <BR>Más información para la configuración de la conexión:
<BR>http://free.aruba.it/help.asp

<BR><BR>ENLACES ÚTILES
<BR>Home Aruba: http://hosting.aruba.it/index.asp?Lang=ES 
<BR>Asistencia: http://asistencia.aruba.it/
<BR>Guías e Información Útiles: http://kb-es.aruba.it


<BR><BR><BR>Saludos Cordiales
<BR>________________________
<BR>Aruba S.p.A.
<BR>Servicio Clientes - Aruba.it
<BR>http://www.aruba.it
<BR>http://asistencia.aruba.it
<BR>Centralita: +39.0575.0505
<BR>Fax: +39.0575.862000
<BR>________________________



<BR><BR><BR><BR>==========================================================


<BR><BR><BR>BETREFF: Bestätigung der Erstellung eines neuen Logins

<BR><BR>Sehr geehrter Kunde,
<BR>hiermit bestätigen wir Ihnen die Erstellung des neuen Logins und Kennworts für die Authentifizierung auf der Aruba-Website. 

<BR><BR>Es folget die neue Koden:

<BR><BR>Benutzername: @LOGIN@
<BR>Passwort: @PASSWORD@

<BR><BR>Diese Parameter benutzt werden können, um Zugang zu den Kundenbereich zu haben, um eventuelle kombinierte Dienstleistungen zu verwalten, um neue Dienstleistungen oder die Erneuerung zu beantragen.
<BR>Dazu erinnern, dass die Erstellung eines neuen Logins umfasst:

<BR><BR>• Ein kostenloses @aruba.it E-Mail-Konto; 
<BR>• Die Webmail für die Überprüfung der Nachrichten;
<BR>• Der dialup-Anschluss mit free Internet von Aruba (dialup-Anschluss vorhanden nur in Italien).

<BR><BR>@ARUBA.IT E-MAIL-KONTO  
<BR>Wenn Sie nicht noch Ihr @aruba.it E-Mail-Konto verursacht haben, können Sie dies an die Adresse http://free.aruba.it/arubamailbox/FreeEmail.asp?IDOrdine=@IDORDINE@ tun und den Kontonamen und das bestimmte Kennwort auswählen.


<BR><BR><BR>Weitere Informationen über die Konfigurierung der e-Mail-adressen:
<BR>http://kb-de.aruba.it/KB/a3090/02-konfigurierung-der-mailbox-aruba-technet.aspx  


<BR><BR><BR>WEBMAIL
<BR>Webmail-Zugang: http://webmail.aruba.it
<BR>Informationen über wie man die benutzt: http://kb-de.aruba.it/KB/c555/03-webmail-arubait.aspx 


<BR><BR><BR>FREE INTERNET-ANSCHLUSS VON ARUBA
<BR>Um den Anschluss zu erstellen, müssen Sie den Free Internet-Anschluss von Aruba zu konfigurieren, indem Sie die spezifische Nationalzahl und das oben genannte Login und Kennwort benutzen:  

<BR><BR>Spezifische Nationalzahl: 7020001060
<BR>Login: @LOGIN@
<BR>Kennwort: @PASSWORD@

<BR> <BR>Weitere Informationen über die Konfigurierung des Anschluss:
<BR>http://free.aruba.it/help.asp


<BR><BR> <BR>NÜTZLICHE LINKS
<BR>Aruba-Hausseite: http://hosting.aruba.it/index.asp?Lang=DE 
<BR>Kundendienst: http://kundendienst.aruba.it/ 
<BR>Führer und nützliche Informationen: http://kb-de.aruba.it


<BR><BR><BR>Mit freundlichen Grüßen,
<BR>_____________________
<BR>Aruba S.p.A.
<BR>Kundendienst - Aruba.it
<BR>http://www.aruba.it
<BR>http://kundendienst.aruba.it
<BR>Call Center: +39.0575.0505
<BR>Fax: +39.0575.862000
<BR>_____________________
<BR>'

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
		       TemplateTitle = @TemplateTitle
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	
	

GO	
COMMIT
GO
