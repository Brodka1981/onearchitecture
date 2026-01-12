USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'
	
	DECLARE @defaultSender VARCHAR(255) 
	SET @defaultSender = N'Aruba Pec <comunicazioni@staff.aruba.it>'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_section int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')

	----------------------------------------------------
	-------- Spid Payment Reminder ----------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 141

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity Spid Payment Reminder Renew Or Upselling')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Spid Payment Reminder Renew Or Upselling', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
		
		UPDATE [dbo].[Notification]
		SET [DefaultSender] = @defaultSender
		WHERE [NotificationID] = @insertedNotificationId
	END

	-- Delete and reintroduce email parameters.
	DELETE FROM [dbo].[NotificationEventParameters] WHERE NotificationID = @insertedNotificationId
	DELETE FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId
	
	-- Parameters
	--NUMEROORDINE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--DATAORDINE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATAORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATAORDINE', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOIVANCLUSA
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOIVANCLUSA')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOIVANCLUSA', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--LIVELLOESUPPORTO
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LIVELLOESUPPORTO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LIVELLOESUPPORTO', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DURATASPID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DURATASPID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DURATASPID', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSENZAIVA
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVA')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVA', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	-- DISPOSITIVI


	--NUMEROORDINESUPPORTI
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINESUPPORTI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINESUPPORTI', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DISPOSITIVOSUPPORTI
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DISPOSITIVOSUPPORTI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DISPOSITIVOSUPPORTI', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--QUANTITASUPPORTI
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'QUANTITASUPPORTI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'QUANTITASUPPORTI', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DURATASUPPORTI
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DURATASUPPORTI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DURATASUPPORTI', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSENZAIVASUPPORTI
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVASUPPORTI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVASUPPORTI', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSPEDIZIONESENZAIVASUPPORTI
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSPEDIZIONESENZAIVASUPPORTI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSPEDIZIONESENZAIVASUPPORTI', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END





		--NUMEROORDINESUPPORTIOTPUSB
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINESUPPORTIOTPUSB')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINESUPPORTIOTPUSB', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DISPOSITIVOSUPPORTIOTPUSB
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DISPOSITIVOSUPPORTIOTPUSB')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DISPOSITIVOSUPPORTIOTPUSB', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--QUANTITASUPPORTIOTPUSB
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'QUANTITASUPPORTIOTPUSB')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'QUANTITASUPPORTIOTPUSB', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DURATASUPPORTIOTPUSB
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DURATASUPPORTIOTPUSB')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DURATASUPPORTIOTPUSB', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSENZAIVASUPPORTIOTPUSB
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVASUPPORTIOTPUSB')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVASUPPORTIOTPUSB', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSPEDIZIONESENZAIVASUPPORTIOTPUSB
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSPEDIZIONESENZAIVASUPPORTIOTPUSB')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSPEDIZIONESENZAIVASUPPORTIOTPUSB', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	
	
	
	--NUMEROORDINEOTP
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINEOTP')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINEOTP', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DURATASUPPORTIL3
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DURATASUPPORTIL3')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DURATASUPPORTIL3', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--NUMEROORDINESUPPORTIL3
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINESUPPORTIL3')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINESUPPORTIL3', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--QUANTITASUPPORTIL3
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'QUANTITASUPPORTIL3')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'QUANTITASUPPORTIL3', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSENZAIVASUPPORTIL3
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVASUPPORTIL3')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVASUPPORTIL3', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END



		--NUMEROORDINESUPPORTICARD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINESUPPORTICARD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINESUPPORTICARD', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DISPOSITIVOSUPPORTICARD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DISPOSITIVOSUPPORTICARD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DISPOSITIVOSUPPORTICARD', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--QUANTITASUPPORTICARD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'QUANTITASUPPORTICARD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'QUANTITASUPPORTICARD', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--DURATASUPPORTICARD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DURATASUPPORTICARD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DURATASUPPORTICARD', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSENZAIVASUPPORTICARD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVASUPPORTICARD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVASUPPORTICARD', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSPEDIZIONESENZAIVASUPPORTICARD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSPEDIZIONESENZAIVASUPPORTICARD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSPEDIZIONESENZAIVASUPPORTICARD', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END



	
	--NUMEROORDINEDEVISU
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINEDEVISU')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINEDEVISU', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--RICONOSCIMENTODEVISU
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'RICONOSCIMENTODEVISU')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'RICONOSCIMENTODEVISU', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--IMPORTOSENZAIVADEVISU
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVADEVISU')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVADEVISU', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--CREDENZIALESPIDSECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CREDENZIALESPIDSECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CREDENZIALESPIDSECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--SUPPORTIAGGIUNTIVIOTPDISPLAYSECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVISECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVISECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	
	--SUPPORTIAGGIUNTIVIOTPUSBSECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVIOTPUSBSECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVIOTPUSBSECTION', @insertedParameterTypeID_section, 0, GETDATE(), @modifiedBy, null, null)
	END

	--SUPPORTIAGGIUNTIVIOTPSECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVIOTPSECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVIOTPSECTION', @insertedParameterTypeID_section, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION', @insertedParameterTypeID_section, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--SUPPORTIAGGIUNTIVIL3SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVIL3SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVIL3SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--RICONOSCIMENTODEVISUSECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'RICONOSCIMENTODEVISUSECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'RICONOSCIMENTODEVISUSECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Aruba ID - Ordine nr: @NUMEROORDINE@ in attesa pagamento'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR>
ti ricordiamo che il tuo ordine nr: @NUMEROORDINE@ del @DATAORDINE@ per il servizio Aruba ID di Euro @IMPORTOIVANCLUSA@ iva inclusa, risulta essere in attesa pagamento.
<BR><BR>
Questo è un avviso automatico con il quale ti invitiamo a concludere il pagamento.
<BR><BR>
<A HREF="http://www.pec.it" TARGET="_blank">ACCEDI ALL''AREA CLIENTI</A>
<BR><BR>
Per maggiori informazioni su modalità e tempistiche per il pagamento dei servizi Aruba puoi consultare <A HREF="http://guide.hosting.aruba.it/pagamenti-e-fatturazione.aspx" TARGET="_blank">le nostre guide</A>.
<BR><BR>
Qualora tu abbia già eseguito il pagamento, puoi ignorare questa comunicazione.
<BR><BR>
<B>RIEPILOGO SERVIZI RICHIESTI</B>
<BR>
{CREDENZIALESPIDSECTION=ON}
<B>CREDENZIALE SPID</B>
<BR>
ID ordine: @NUMEROORDINEOTP@
<BR>
Tipo credenziale: @LIVELLOESUPPORTO@
<BR>
Durata: @DURATASPID@
<BR>
Prezzo: @IMPORTOSENZAIVA@ euro iva esclusa
<BR><BR>
{/CREDENZIALESPIDSECTION}
{SUPPORTIAGGIUNTIVISECTION=ON}
<B>SUPPORTI AGGIUNTIVI</B>
<BR>
{SUPPORTIAGGIUNTIVIOTPSECTION=ON}
ID ordine: @NUMEROORDINESUPPORTI@
<BR>
Tipo supporto: OTP con display
<BR>
Quantità: @QUANTITASUPPORTI@
<BR>
Durata: @DURATASUPPORTI@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTI@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIOTPSECTION}
{SUPPORTIAGGIUNTIVIOTPUSBSECTION=ON}
ID ordine: @NUMEROORDINESUPPORTIOTPUSB@
<BR>
Tipo supporto: OTP USB
<BR>
Quantità: @QUANTITASUPPORTIOTPUSB@
<BR>
Durata: @DURATASUPPORTIOTPUSB@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTIOTPUSB@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIOTPUSBSECTION}
{SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION=ON}
ID ordine: @NUMEROORDINESUPPORTICARD@
<BR>
Tipo supporto: Display Card
<BR>
Quantità: @QUANTITASUPPORTICARD@
<BR>
Durata: @DURATASUPPORTICARD@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTICARD@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION}
Costo spedizione: @IMPORTOSPEDIZIONESENZAIVASUPPORTI@ euro iva esclusa 
<BR><BR>
{/SUPPORTIAGGIUNTIVISECTION}
{SUPPORTIAGGIUNTIVIL3SECTION=ON}
ID ordine: @NUMEROORDINESUPPORTIL3@
<BR>
Tipo supporto: Associazione dispositivo L3
<BR>
Quantità: @QUANTITASUPPORTIL3@
<BR>
Durata: @DURATASUPPORTIL3@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTIL3@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIL3SECTION}
{RICONOSCIMENTODEVISUSECTION=ON}
<B>RICONOSCIMENTO DE VISU</B>
<BR>
ID ordine: @NUMEROORDINEDEVISU@
<BR>
Tipo riconoscimento: @RICONOSCIMENTODEVISU@
<BR>
Prezzo: @IMPORTOSENZAIVADEVISU@ euro iva esclusa
<BR>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell''identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta prima di eseguirla.
<BR><BR>
{/RICONOSCIMENTODEVISUSECTION}
Cordiali Saluti
<BR>
____________________________
<BR>
Customer Care Aruba S.p.A.
<BR>
<A HREF="http://www.pec.it" TARGET="_blank">http://www.pec.it</A>
<BR>
<A HREF="http://assistenza.aruba.it" TARGET="_blank">http://assistenza.aruba.it</A>
<BR>
____________________________
<BR>
'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle_IT,@TemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT = 'Aruba ID - Ordine nr: @NUMEROORDINE@ in attesa pagamento'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,
<BR>
ti ricordiamo che il tuo ordine nr: @NUMEROORDINE@ del @DATAORDINE@ per il servizio Aruba ID di Euro @IMPORTOIVANCLUSA@ iva inclusa, risulta essere in attesa pagamento.
<BR><BR>
Questo è un avviso automatico con il quale ti invitiamo a concludere il pagamento.
<BR><BR>
<A HREF="http://www.pec.it" TARGET="_blank">ACCEDI ALL''AREA CLIENTI</A>
<BR><BR>
Per maggiori informazioni su modalità e tempistiche per il pagamento dei servizi Aruba puoi consultare <A HREF="http://guide.hosting.aruba.it/pagamenti-e-fatturazione.aspx" TARGET="_blank">le nostre guide</A>.
<BR><BR>
Qualora tu abbia già eseguito il pagamento, puoi ignorare questa comunicazione.
<BR><BR>
<B>RIEPILOGO SERVIZI RICHIESTI</B>
<BR>
{CREDENZIALESPIDSECTION=ON}
<B>CREDENZIALE SPID</B>
<BR>
ID ordine: @NUMEROORDINEOTP@
<BR>
Tipo credenziale: @LIVELLOESUPPORTO@
<BR>
Durata: @DURATASPID@
<BR>
Prezzo: @IMPORTOSENZAIVA@ euro iva esclusa
<BR><BR>
{/CREDENZIALESPIDSECTION}
{SUPPORTIAGGIUNTIVISECTION=ON}
<B>SUPPORTI AGGIUNTIVI</B>
<BR>
{SUPPORTIAGGIUNTIVIOTPSECTION=ON}
ID ordine: @NUMEROORDINESUPPORTI@
<BR>
Tipo supporto: OTP con display
<BR>
Quantità: @QUANTITASUPPORTI@
<BR>
Durata: @DURATASUPPORTI@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTI@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIOTPSECTION}
{SUPPORTIAGGIUNTIVIOTPUSBSECTION=ON}
ID ordine: @NUMEROORDINESUPPORTIOTPUSB@
<BR>
Tipo supporto: OTP USB
<BR>
Quantità: @QUANTITASUPPORTIOTPUSB@
<BR>
Durata: @DURATASUPPORTIOTPUSB@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTIOTPUSB@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIOTPUSBSECTION}
{SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION=ON}
ID ordine: @NUMEROORDINESUPPORTICARD@
<BR>
Tipo supporto: Display Card
<BR>
Quantità: @QUANTITASUPPORTICARD@
<BR>
Durata: @DURATASUPPORTICARD@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTICARD@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION}
Costo spedizione: @IMPORTOSPEDIZIONESENZAIVASUPPORTI@ euro iva esclusa 
<BR><BR>
{/SUPPORTIAGGIUNTIVISECTION}
{SUPPORTIAGGIUNTIVIL3SECTION=ON}
ID ordine: @NUMEROORDINESUPPORTIL3@
<BR>
Tipo supporto: Associazione dispositivo L3
<BR>
Quantità: @QUANTITASUPPORTIL3@
<BR>
Durata: @DURATASUPPORTIL3@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTIL3@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVIL3SECTION}
{RICONOSCIMENTODEVISUSECTION=ON}
<B>RICONOSCIMENTO DE VISU</B>
<BR>
ID ordine: @NUMEROORDINEDEVISU@
<BR>
Tipo riconoscimento: @RICONOSCIMENTODEVISU@
<BR>
Prezzo: @IMPORTOSENZAIVADEVISU@ euro iva esclusa
<BR>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell''identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta prima di eseguirla.
<BR><BR>
{/RICONOSCIMENTODEVISUSECTION}
Cordiali Saluti
<BR>
____________________________
<BR>
Customer Care Aruba S.p.A.
<BR>
<A HREF="http://www.pec.it" TARGET="_blank">http://www.pec.it</A>
<BR>
<A HREF="http://assistenza.aruba.it" TARGET="_blank">http://assistenza.aruba.it</A>
<BR>
____________________________
<BR>
'
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_DEFAULT,@TemplateContent_DEFAULT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEFAULT,
		       TemplateTitle = @TemplateTitle_DEFAULT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	

GO	
COMMIT
GO
