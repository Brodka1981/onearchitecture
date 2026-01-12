USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @notificationTypeId int
	DECLARE @mailDeliveryChannelID int
	declare @TemplateTitle nvarchar(max)		
	declare @TemplateContent nvarchar(max)
	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_section int
	DECLARE @companyId int
	DECLARE @brandId int
	declare @LanguageCode nvarchar(max)		
	declare @ServiceTypeCode nvarchar(max)		
	declare @MailFormat nvarchar(max)	
	DECLARE @languageID int
	DECLARE @serviceTypeID int
	DECLARE @modifiedBy nvarchar(50)
	
	-----------------------SETTINGS------------------------------------------------------------------
	SET @companyId = 1
	SET @brandId = 2	
	SET @modifiedBy = N'system'
	SET @notificationTypeId = 20	
	SET @mailDeliveryChannelID = 1
	SET @LanguageCode = 'it'
	SET @MailFormat = 'PlainText'
	set @TemplateTitle = '@MAILSUBJECT@'
	set @TemplateContent = 'Gentile Cliente,
la presente a conferma dell''ordine @ORDERID@ relativo al servizio Server Managed/ WebMatrix Managed, effettuato in data @DATE@.

RIEPILOGO ORDINE:

@ORDERDETAILS@

Costo Mensile: @PARTIALTOT@ euro + IVA
Costo per @MONTHS@ Mesi: @TOTMONTHS@ euro + IVA
Costo Attivazione: @ACTIVATION@ euro + IVA

Totale:		       @TOTAL@ euro + iva
{VOUCHERDISCOUNT_SECTION=TRUE}Sconto Voucher:    @VOUCHERDISCOUNT@ euro iva esclusa {/VOUCHERDISCOUNT_SECTION}

---------------------------------------------------
@TOTALWITHOUTVAT@ euro iva esclusa
(@TOTALWITHVAT@ euro iva compresa)

La durata del servizio decorrerà dell''invio dell’e-mail di conferma attivazione da parte di Aruba.
------------------------------------------------------------------------

ATTIVAZIONE 

A seguito della registrazione del pagamento da parte di Aruba, verrà inviata un''e-mail contenente un link per l''accettazione on-line delle clausole contrattuali.
Per ricevere l''e-mail di conferma attivazione, contenente le credenziali di accesso al Server, sarà necessario cliccare sul link ed accettare il contratto on-line.
Non sarà richiesto l''invio di nessuna documentazione cartacea.

------------------------------------------------------------------------

PAGAMENTO

Il pagamento potrà essere effettuato con una delle seguenti modalità.

PayPal
E'' possibile procedere al pagamento tramite circuito Paypal cliccando al seguente link: http://pagamenti.aruba.it/riepilogoordine.aspx?idordine=@ORDERID@
Se non si possiede un conto PayPal, è possibile attivarlo alla pagina http://www.paypal.it/it

Carta di Credito
Qualora desideri effettuare il pagamento con Carta di Credito è possibile procedere cliccando sul seguente link: http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=@ORDERID@

Bonifico Bancario
Coordinate per il pagamento:
UBI BANCA S.p.A.
Agenzia: Soci
Conto corrente intestato a Aruba S.p.A.
IBAN: IT60U0311171336000000003030
SWIFT/BIC: BLOPIT22

Bollettino Postale
E'' possibile scaricare il Bollettino Postale eseguendo l''accesso con login e password al seguente link: http://pagamenti.aruba.it 

Tutti i dettagli sulle modalità di pagamento e le tempistiche di accredito sono disponibili sulle nostre guide: https://guide.serverdedicati.aruba.it/modalita-pagamento-tempistiche-accredito-registrazione.aspx

------------------------------------------------------------------------

DATI INTESTATARIO SERVIZIO
Nome: @FIRSTNAME@
Cognome o ragione sociale: @LASTNAME@
Codice fiscale: @FISCALCODE@
Partita iva: @VATNUMBER@
Indirizzo: @ADDRESS@
Comune: @CITY@
Provincia: @PROVINCE@
Cap: @ZIPCODE@
Tel: @PHONE@
Fax: @FAX@
Email: @EMAIL@



___________________________________
Aruba S.p.A.
Servizio Server Dedicati ed Housing
http://www.aruba.it
http://serverdedicati.aruba.it/
http://assistenza.aruba.it/
http://guide.serverdedicati.aruba.it/
___________________________________'

	-----------------------END SETTINGS---------------------------------------------------------------
	
	-----------------------READ DATA------------------------------------------------------------------
	SET @languageID = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = @LanguageCode)	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')
	SET @serviceTypeID = (select ServiceTypeID from ServiceTypes WHERE UPPER(ServiceTypeName) = @ServiceTypeCode)
	SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null)
	-----------------------END READ DATA------------------------------------------------------------------


	-----------------------	PARAMETERS ---------------------------------------------------------------		

	--VOUCHERDISCOUNT_SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERDISCOUNT_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERDISCOUNT_SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--VOUCHERDISCOUNT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERDISCOUNT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERDISCOUNT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTALWITHOUTVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHOUTVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHOUTVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
				
	-----------------------	PARAMETERS ---------------------------------------------------------------
	



	----------------------- NOT TOUCH THIS -----------------------------------------------------------
	
	UPDATE NotificationTemplate
		SET TemplateContent = @TemplateContent,
		    TemplateTitle = @TemplateTitle,
			MailFormat = @MailFormat
		WHERE [NotificationID] = @insertedNotificationId 
		AND [LanguageID] = @languageID 
		AND [ChannelID] =  @mailDeliveryChannelID

	----------------------- NOT TOUCH THIS -----------------------------------------------------------
GO	
COMMIT
GO
