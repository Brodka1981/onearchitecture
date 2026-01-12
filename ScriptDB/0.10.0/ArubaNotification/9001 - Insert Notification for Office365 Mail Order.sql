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

	-----------------------------------------------------------------------		
	---------------------- Office365 Order Saved --------------------------
	-----------------------------------------------------------------------		
	
	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=24)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (24, N'Office365 Order Saved')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 24 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Office365 Order Saved', 1, 2, 24, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 24 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATION')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ACTIVATION', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END

	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATIONUPGACC')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ACTIVATIONUPGACC', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ADDRESS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ADDRESS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CITY')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CITY', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EMAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'EMAIL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FAX')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'FAX', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FIRSTNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'FIRSTNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FISCALCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'FISCALCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LASTNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LASTNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MAILSUBJECT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MAILSUBJECT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MONTHS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MONTHS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDETAILS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDETAILS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PARTIALTOT')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'PARTIALTOT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PHONE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PHONE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PROVINCE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PROVINCE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SERVERTYPE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'SERVERTYPE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTAL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTAL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTMONTHS')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'TOTMONTHS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VATNUMBER')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VATNUMBER', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ZIPCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ZIPCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END	

	declare @TemplateTitle nvarchar(max)
	set @TemplateTitle = 'Conferma Ordine Servizio Office365 Nr° @ORDERID@'
	
	declare @TemplateContent nvarchar(max)
	set @TemplateContent = 'Gentile Cliente,
la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @DATE@.

RIEPILOGO ORDINE

@ORDERDETAILS@

IMPORTO TOTALE
Importo: @TOTALWITHVAT@ Euro

PAGAMENTO
PayPal
Se al termine dell''ordine hai provveduto al pagamento online tramite PayPal, riceverai a breve l''email di avvenuta registrazione del pagamento.                                   
Se non hai effettuato il pagamento, oppure la transazione non è andata a buon fine, è possibile effettuare il pagamento tramite il link http://pagamenti.aruba.it/riepilogoordine.aspx?idordine=@ORDERID@
La registrazione del pagamento è immediata.             
                                                                                                                                                                                                                                
Se non si possiede un conto PayPal, è possibile attivarlo alla pagina http://www.paypal.it/it

Carta di Credito
Se al termine dell’ordine in oggetto hai provveduto al pagamento online tramite Carta di credito, riceverai due email: una da Banca Sella e l’altra da parte di Aruba, per confermare rispettivamente il buon esito della transazione e la registrazione del pagamento.

Se non hai effettuato il pagamento con Carta di credito, oppure la transazione non è andata a buon fine, l’operazione può essere eseguita attraverso l’indirizzo:

http://hosting.aruba.it/Domini/pay.asp?idordine=@ORDERID@&Lang=IT&

La registrazione del pagamento è immediata. 

Bonifico Bancario
Di seguito le coordinate per effettuare il pagamento tramite Bonifico Bancario:

Banca Etruria - Conto corrente intestato ad Aruba S.p.a. 
c/c 000000003030 - ABI 05390 - CAB 71336 - Cin M 
IBAN: IT56M0539071336000000003030 
BBAN: M 05390 71336 000000003030 
SWIFT/BIC: ARBAIT33031 
Causale del bonifico: @ORDERID@                                                                                              
        

Il pagamento verrà registrato al momento dell''accredito sul conto corrente, in media dopo circa 3/5 giorni lavorativi dalla data del versamento.
E'' molto importante indicare sulla causale il numero di ordine, per garantire il rispetto delle tempistiche indicate.


Bollettino Postale
Effettuando l''accesso sito http://pagamenti.aruba.it è possibile scaricare il Bollettino (da stampare e ritagliare lungo la linea tratteggiata) con cui effettuare il versamento presso un qualsiasi Ufficio Postale o presso uno dei punti abilitati a ricevere il pagamento con questa modalità.  
Il pagamento verrà registrato in 2/3 giorni lavorativi dalla data di esecuzione.      

ATTIVAZIONE
La conferma di attivazione/rinnovo sarà inviata all''indirizzo e-mail di riferimento, a seguito della registrazione del pagamento da parte di Aruba.



Cordiali Saluti 
_______________________
Aruba S.p.A.
Servizio Clienti - Aruba.it
http://www.aruba.it
http://assistenza.aruba.it
Call center: +39.0575.0505
Fax: +39.0575.862000
_______________________'

	-- Template
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText',@TemplateTitle,@TemplateContent )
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
