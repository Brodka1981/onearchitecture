USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	----------------------------------------------------
	---------- Office365 DNS Configuration -------------
	----------------------------------------------------
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int = 1
	DECLARE @notificationTypeId int = 114
	DECLARE @companyId int = 1
	DECLARE @languageID_IT int = (select LanguageID from Languages where LOWER(IsoCode) = 'it')
	DECLARE @insertedNotificationId int

	
	-- Notification
	SET @insertedNotificationId = (SELECT MAX(NotificationID) FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null)
	
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR><BR>
per completare l''attivazione del servizio @NOMESERVIZIO@ è richiesta la verifica del tuo dominio.
<BR>
Per effettuare questa verifica è necessario aggiungere un record TXT, che riportiamo di seguito, ai DNS del dominio che hai scelto in fase di acquisto: @DOMINIOSCELTO@.
<BR><BR>
RECORD TXT DA INSERIRE: @VALORERECORD@ 
<BR><BR>
Una volta inserito il record TXT, Aruba verifica ogni 15 minuti la presenza e la correttezza della regola inserita. I tempi di attivazione possono variare a seconda delle impostazioni del tuo fornitore di servizi.
<BR><BR>
Per maggiori informazioni consulta la <a href="http://guide.hosting.aruba.it/office-365/attivazione-rinnovo-office-365/impostazione-dns-esterni-per-office-365.aspx#a_1488187049748">nostra guida</a>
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

	UPDATE NotificationTemplate
	SET TemplateContent = @TemplateContent_IT
	WHERE NotificationID = @insertedNotificationId 
	AND LanguageID = @languageID_IT 
	AND ChannelID =  @mailDeliveryChannelID

GO	
COMMIT
GO
