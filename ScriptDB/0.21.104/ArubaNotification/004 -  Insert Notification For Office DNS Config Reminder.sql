USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	----------------------------------------------------
	---------- Office365 Customer DNS Configuration Reminder -------------
	----------------------------------------------------
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int = 1
	DECLARE @modifiedBy nvarchar(50) = N'system'
	DECLARE @notificationTypeId int = 123
	DECLARE @companyId int = 1
	DECLARE @brandId int = 2
	DECLARE @notificationDescription varchar(100) = N'Office365 Customer DNS Configuration Reminder'
	DECLARE @insertedParameterTypeID_string int = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = N'string')	
	DECLARE @languageID_IT int = (select LanguageID from Languages where LOWER(IsoCode) = 'it')
	DECLARE @insertedNotificationId int
	DECLARE @mailFormat VARCHAR(50) = 'Html'

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM NotificationTypes WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, @notificationDescription)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO Notification (Description, CompanyID, BrandID, NotificationTypeID, ProductFamilyID,[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@notificationDescription, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	DECLARE @ParameterName NVARCHAR(50)
	SET @ParameterName = N'NOMESERVIZIO'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	SET @ParameterName = N'VALORERECORD'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	SET @ParameterName = N'DOMINIOSCELTO'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Informazioni per attivazione Servizio @NOMESERVIZIO@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR><BR>
Ti ricordiamo che per completare l’attivazione del servizio @NOMESERVIZIO@ è richiesta la verifica del tuo dominio. 
<BR>
Per effettuare questa verifica è necessario aggiungere un <b>record TXT</b>, che riportiamo di seguito, ai <b>DNS</b> del dominio che hai scelto in fase di acquisto: @DOMINIOSCELTO@.
<BR><BR>
RECORD TXT DA INSERIRE: @VALORERECORD@ 
<BR><BR>
Una volta inserito il record TXT, Aruba verifica ogni 15 minuti la presenza e la correttezza della regola inserita. I tempi di attivazione possono variare a seconda delle impostazioni del tuo fornitore di servizi.
<BR><BR>
Per maggiori informazioni consulta la <a href="http://guide.hosting.aruba.it/office-365/utilizzo-servizio-office-365.aspx">nostra guida</a>
<BR><BR>
ATTIVAZIONE
<BR>
La conferma di attivazione sarà inviata all''indirizzo e-mail di riferimento, a seguito della verifica del dominio con esito positivo.
<BR><BR>
Cordiali Saluti<BR>
___________________________<BR>
Customer Care Aruba S.p.A.<BR>
<a href="https://www.aruba.it/">www.aruba.it</a><BR>
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><BR>
___________________________<BR>
'

	IF NOT EXISTS (SELECT * FROM NotificationTemplate WHERE NotificationID = @insertedNotificationId AND LanguageID = @languageID_IT AND ChannelID =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO NotificationTemplate (NotificationID, LanguageID, ChannelID, MailFormat, TemplateTitle, TemplateContent)
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,@mailFormat,@TemplateTitle_IT,@TemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT,
			   MailFormat = @mailFormat
		 WHERE NotificationID = @insertedNotificationId 
		   AND LanguageID = @languageID_IT 
		   AND ChannelID =  @mailDeliveryChannelID
	END
	
GO	
COMMIT
GO
