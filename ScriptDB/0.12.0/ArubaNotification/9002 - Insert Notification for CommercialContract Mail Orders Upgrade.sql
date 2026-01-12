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
	---------- Commercial Contract Orders Saved Upgrade -------------------
	-----------------------------------------------------------------------		
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 34

	DECLARE @companyId int
	SET @companyId = 1

	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'Commercial Contract Upgrade Orders Saved')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Commercial Contract Upgrade Orders Saved', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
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
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CONTRACTCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CONTRACTCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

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
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MULTIORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MULTIORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle = 'Notifica ordini di conguaglio generati per modifica al contratto Nr° @CONTRACTCODE@'
	
	declare @TemplateContent nvarchar(max)
	set @TemplateContent = '
	<!DOCTYPE html>

<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="utf-8" />
    <title></title>

    <style>
        .cGrid {
                font-size: 14px;
                border-collapse: collapse;
                border: 1px solid gray;
                min-width: 500px;
            }

            .cGrid caption {
                font-size: 17px;
                font-weight: bold;
                padding: 10px;
                background-color: white;
                color: black;
            }

            .cGrid th, .cGrid td {
                max-width: 350px;
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
            }

            .cGrid thead th {
                background-color: #f1f1f1;
                color: black;
                font-weight: bold;
                text-transform: capitalize;

                border: 1px solid gray;
                border-bottom: 2px solid black;
                padding: 5px;
            }

            .cGrid tbody td {
                border: 1px dotted #666;
                padding: 5px;
            }

            .cGrid tbody td:nth-child(3), .cGrid tbody td:nth-child(4) {
                text-align: right;
            }
            

            .cGrid tfoot th {
                border: 1px dotted #666;
                padding: 5px;

                background-color: #f1f1f1;
                text-align: right;
            }

    </style>
</head>
<body>
	
	Gentile Cliente,<br/>
la presente per ringraziarLa e per notificare il multi-ordine @MULTIORDERID@ effettuato in data @DATE@ per il conguaglio della modifica al contratto con codice @CONTRACTCODE@.
<br/><br/>
A SEGUIRE IL RIEPILOGO SERVIZI
<br/><br/>
Mesi di competenza:  @MONTHS@
<br/><br/>
@ORDERDETAILS@
<br/><br/>
IMPORTO TOTALE<br/>
Importo: @TOTALWITHVAT@ Euro
<br/><br/>
PAGAMENTO
PayPal<br/>
Se desidera effettuare il pagamento tramite PayPal è possibile utilizzare il seguente link: <br/>
<a href=''http://pagamenti.aruba.it/RiepilogoOrdine.aspx?IDOrdine=@MULTIORDERID@&tipopagamento=paypal''>http://pagamenti.aruba.it/RiepilogoOrdine.aspx?IDOrdine=@MULTIORDERID@&tipopagamento=paypal</a><br/>
La registrazione del pagamento è immediata.             
<br/><br/>
Se non si possiede un conto PayPal, è possibile attivarlo alla pagina <a href=''http://www.paypal.it/it''>http://www.paypal.it/it</a>
<br/><br/>
Carta di Credito<br/>
Se desidera effettuare il pagamento tramite Carta di credito è possibile utilizzare il seguente link:
<br/><br/>
<a href=''http://pagamenti.aruba.it/RiepilogoOrdine.aspx?IDOrdine=@MULTIORDERID@&tipopagamento=cc''>http://pagamenti.aruba.it/RiepilogoOrdine.aspx?IDOrdine=@MULTIORDERID@&tipopagamento=cc</a>
<br/><br/>
La registrazione del pagamento è immediata. 
<br/><br/>
Bonifico Bancario<br/>
Di seguito le coordinate per effettuare il pagamento tramite Bonifico Bancario:
<br/><br/>
Banca Etruria - Conto corrente intestato ad Aruba S.p.a. <br/>
c/c 000000003030 - ABI 05390 - CAB 71336 - Cin M<br/>
IBAN: IT56M0539071336000000003030<br/>
BBAN: M 05390 71336 000000003030<br/>
SWIFT/BIC: ARBAIT33031 <br/>
Causale del bonifico: @MULTIORDERID@<br/>
<br/><br/>

Il pagamento verrà registrato al momento dell''accredito sul conto corrente, in media dopo circa 3/5 giorni lavorativi dalla data del versamento.<br/>
E'' molto importante indicare sulla causale il numero di ordine, per garantire il rispetto delle tempistiche indicate.
<br/><br/>
ATTIVAZIONE<br/>
La conferma di attivazione dei nuovi servizi sarà inviata all''indirizzo e-mail di riferimento.<br/>
<br/><br/><br/><br/>
Cordiali Saluti
<br/><br/>
_______________________ <br/>
Aruba S.p.A.<br/>
Servizio Clienti - Aruba.it <br/>
<a href=''http://www.aruba.it''>http://www.aruba.it</a><br/>
<a href=''http://assistenza.aruba.it''>http://assistenza.aruba.it</a> <br/>
Call center: +39.0575.0505 <br/>
Fax: +39.0575.862000 <br/>
_______________________ <br/>

</body>
</html>'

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
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	
	

GO	
COMMIT
GO
