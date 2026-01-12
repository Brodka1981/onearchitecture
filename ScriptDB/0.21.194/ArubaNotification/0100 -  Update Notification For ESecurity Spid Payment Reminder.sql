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
        DECLARE @SPIDServiceTypeID int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
        --SPID ServiceTypeID
        SET @SPIDServiceTypeID = (select ServiceTypeID from ServiceTypes WHERE UPPER(ServiceTypeName) = 'SPID')
	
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
	SET @notificationTypeId = 78

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity Spid Payment Reminder')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID = @SPIDServiceTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Spid Payment Reminder', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID = @SPIDServiceTypeID)
		
		UPDATE [dbo].[Notification]
		SET [DefaultSender] = @defaultSender
		WHERE [NotificationID] = @insertedNotificationId
	END

	-- NUOVI PARAMETRI DA INSERIRE PER SPID L3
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
	--DURATASUPPORTIL3
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DURATASUPPORTIL3')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DURATASUPPORTIL3', @insertedParameterTypeID_int, 0, GETDATE(), @modifiedBy, null, null)
	END
	--IMPORTOSENZAIVASUPPORTIL3
		IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTOSENZAIVASUPPORTIL3')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTOSENZAIVASUPPORTIL3', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	

	--SUPPORTIAGGIUNTIVIL3SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVIL3SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVIL3SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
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
Ti ricordiamo infatti che potrai procedere con la registrazione e successiva attivazione della tua identità SPID solo in seguito alla ricezione del pagamento.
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
Ti ricordiamo infatti che potrai procedere con la registrazione e successiva attivazione della tua identità SPID solo in seguito alla ricezione del pagamento.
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

Spese di spedizione: @IMPORTOSPEDIZIONESENZAIVASUPPORTI@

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
