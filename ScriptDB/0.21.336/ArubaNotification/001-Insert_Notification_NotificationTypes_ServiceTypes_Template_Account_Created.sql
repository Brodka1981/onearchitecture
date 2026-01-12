SET XACT_ABORT ON
BEGIN TRANSACTION

	USE [ArubaNotification]

	GO

	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @svcTypeID int
	DECLARE @serviceTypeID int
	DECLARE @NEW_NotificationTypeID int
	DECLARE @MODIFY_DATE DATE
	DECLARE @CompanyID INT
	
	SET @MODIFY_DATE = GETDATE()
	SET @insertedParameterTypeID_string = 1
	SET @insertedParameterTypeID_int = 2
	SET @CompanyID = 1
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @NEW_NotificationTypeID = 146
	
-- insert into [NotificationTypes]	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID = @NEW_NotificationTypeID)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@NEW_NotificationTypeID, N'Account created import')
	END	
		
-- insert into [Notification] 
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @NEW_NotificationTypeID AND CompanyID = @CompanyID AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Account created import', @CompanyID, 2, @NEW_NotificationTypeID, null, null, @MODIFY_DATE, @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @NEW_NotificationTypeID AND CompanyID = @CompanyID AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	
-- insert into [Parameters]
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDORDINE', @insertedParameterTypeID_int, 1, @MODIFY_DATE, @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORD', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate]
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] (
		[NotificationID]
		,[LanguageID]
		,[ChannelID]
		,[TemplateTitle] 
		,[MailFormat]
      ,[CreatedOnUtc]
      ,[CreatedBy]
      ,[ModifiedOnUtc]
      ,[ModifiedBy]
	  ,[TemplateContent])
	   VALUES (
	   @insertedNotificationId
	   , @languageID_IT
	   , @mailDeliveryChannelID 
	   ,'IMPORTED NEW ACCOUNT - Benvenuto, ti confermiamo l‘iscrizione su Aruba'
	   ,'Html'
      ,@MODIFY_DATE
      ,@modifiedBy
      ,@MODIFY_DATE
      ,@modifiedBy, '	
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
 ')
	END	
	

COMMIT
GO