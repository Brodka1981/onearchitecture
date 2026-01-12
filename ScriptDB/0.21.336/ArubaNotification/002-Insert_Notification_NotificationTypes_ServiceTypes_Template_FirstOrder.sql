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
	
	SET @NEW_NotificationTypeID = 148
	
-- insert into [NotificationTypes]	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID = @NEW_NotificationTypeID)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@NEW_NotificationTypeID, N'ESecurity Spid Order First Purchase Confirmation Mail import')
	END	
		
-- insert into [Notification] 
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @NEW_NotificationTypeID AND CompanyID = @CompanyID AND ProductID is null AND ProductFamilyID is null and ServiceTypeID = 34)
	BEGIN
		INSERT INTO [dbo].[Notification] ([DefaultSender],[ServiceTypeID],[Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES ('Aruba Pec <comunicazioni@staff.aruba.it>',34,N'ESecurity Spid Order First Purchase Confirmation Mail import', @CompanyID, 2, @NEW_NotificationTypeID, null, null, @MODIFY_DATE, @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @NEW_NotificationTypeID AND CompanyID = @CompanyID AND ProductID is null AND ProductFamilyID is null and ServiceTypeID = 34)
	END
	
	
-- insert into [Parameters]

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DE_VISU_ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DE_VISU_ORDERID', @insertedParameterTypeID_int, 1, @MODIFY_DATE, @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DE_VISU_PRICE_WITHOUTVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DE_VISU_PRICE_WITHOUTVAT', @insertedParameterTypeID_string, 1, @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DE_VISU_TYPE_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DE_VISU_TYPE_SECTION', 10, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_DURATION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_DURATION', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_ORDERID', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_PRICE_WITHOUTVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_PRICE_WITHOUTVAT', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDENTITY_TYPE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDENTITY_TYPE', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDATE', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OTPDETAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OTPDETAIL', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTAL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTAL', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1,  @MODIFY_DATE, @modifiedBy, null, null)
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
	   ,'IMPORTED FIRST ORDER - Aruba ID - Conferma ordine nr°: @ORDERID@'
	   ,'Html'
      ,@MODIFY_DATE
      ,@modifiedBy
      ,@MODIFY_DATE
      ,@modifiedBy, '		
	Gentile Cliente,<br/>
grazie per aver scelto Aruba ID.<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: <b>@ORDERID@</b><br/>
Data Ordine: <b>@ORDERDATE@</b><br/>
Totale: <b>@TOTALWITHVAT@ Euro iva inclusa</b><br/>
<br/>
<b>PAGAMENTO</b><br/>
Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href="https://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx">apposite guide</a>.

<br/><br/>
<b>CHE COSA DEVO FARE ADESSO?</b><br/>
Se non hai già pagato online, esegui il pagamento ed attendi l’email di Aruba in cui potrai trovare il link e tutte le informazioni necessarie per accedere al pannello di registrazione ed iniziare a configurare la tua identità digitale.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con login @aruba.it e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>RIEPILOGO SERVIZI RICHIESTI</b><br/>
<br/>

<b>CREDENZIALE SPID</b><br/>
ID ordine: @IDENTITY_ORDERID@<br/>
Tipo credenziale: @IDENTITY_TYPE@<br/>
Durata: @IDENTITY_DURATION@ anno/i<br/>
Prezzo: @IDENTITY_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
<br/>

<b>SUPPORTI AGGIUNTIVI</b><br/>
<br/>
@OTPDETAIL@
<br/>

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_PERSON}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Di Persona<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_TS_CNS}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Tessera Sanitaria - Carta Nazionale dei Servizi o Carta d''Identità Elettronica<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_SIGNATURE}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Firma<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_DEVISU_ONLINE}
<b>RICONOSCIMENTO DE VISU</b><br/>
ID ordine: @DE_VISU_ORDERID@<br/>
Tipo riconoscimento: Online<br/>
Prezzo: @DE_VISU_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
{/DE_VISU_TYPE_SECTION}
<br/>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell’identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta anche successivamente. 
<br/><br/>
<p>
Pagando con Carta di Credito o Pay Pal, verr&agrave; attivato il rinnovo automatico dei servizi ordinati alla loro scadenza, con la frequenza di rinnovo indicata nell’ordine stesso. Potrai modificare in ogni momento le opzioni di rinnovo dalla tua <a href="https://areaclienti.pec.it/" target="_blank">Area Clienti</a>.
</p>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br/>
<br/>')
	END	
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = 10 AND [ChannelID] =  @mailDeliveryChannelID)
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
	   , 10
	   , @mailDeliveryChannelID 
	   ,'IMPORTED FIRST ORDER - Aruba ID - Conferma ordine nr°: @ORDERID@'
	   ,'Html'
      ,@MODIFY_DATE
      ,@modifiedBy
      ,@MODIFY_DATE
      ,@modifiedBy, '		
	Gentile Cliente,<br/>
grazie per aver scelto Aruba ID.<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: <b>@ORDERID@</b><br/>
Data Ordine: <b>@ORDERDATE@</b><br/>
Totale: <b>@TOTALWITHVAT@ Euro iva inclusa</b><br/>
<br/>
<b>PAGAMENTO</b><br/>
Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href="https://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx">apposite guide</a>.

<br/><br/>
<b>CHE COSA DEVO FARE ADESSO?</b><br/>
Se non hai già pagato online, esegui il pagamento ed attendi l’email di Aruba in cui potrai trovare il link e tutte le informazioni necessarie per accedere al pannello di registrazione ed iniziare a configurare la tua identità digitale.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con login @aruba.it e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>RIEPILOGO SERVIZI RICHIESTI</b><br/>
<br/>

<b>CREDENZIALE SPID</b><br/>
ID ordine: @IDENTITY_ORDERID@<br/>
Tipo credenziale: @IDENTITY_TYPE@<br/>
Durata: @IDENTITY_DURATION@ anno/i<br/>
Prezzo: @IDENTITY_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
<br/>

<b>SUPPORTI AGGIUNTIVI</b><br/>
<br/>
@OTPDETAIL@
<br/>

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_PERSON}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Di Persona<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_TS_CNS}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Tessera Sanitaria - Carta Nazionale dei Servizi o Carta d''Identità Elettronica<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_SIGNATURE}
<b>RICONOSCIMENTO DE VISU</b><br/>
Tipo riconoscimento: Con Firma<br/>
{/DE_VISU_TYPE_SECTION}

{DE_VISU_TYPE_SECTION=SPID_IDENTIFICATION_DEVISU_ONLINE}
<b>RICONOSCIMENTO DE VISU</b><br/>
ID ordine: @DE_VISU_ORDERID@<br/>
Tipo riconoscimento: Online<br/>
Prezzo: @DE_VISU_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
{/DE_VISU_TYPE_SECTION}
<br/>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell’identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta anche successivamente. 
<br/><br/>
<p>
Pagando con Carta di Credito o Pay Pal, verr&agrave; attivato il rinnovo automatico dei servizi ordinati alla loro scadenza, con la frequenza di rinnovo indicata nell’ordine stesso. Potrai modificare in ogni momento le opzioni di rinnovo dalla tua <a href="https://areaclienti.pec.it/" target="_blank">Area Clienti</a>.
</p>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br/>
<br/>')
	END	
	

COMMIT
GO