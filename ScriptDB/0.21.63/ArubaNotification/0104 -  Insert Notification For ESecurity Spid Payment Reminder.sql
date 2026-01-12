USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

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
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'ESecurity Spid Payment Reminder', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END

	-- Delete and reintroduce email parameters.
	--DELETE FROM [dbo].[NotificationEventParameters] WHERE NotificationID = @insertedNotificationId
	--DELETE FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId
	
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
	
	--NUMEROORDINEOTP
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMEROORDINEOTP')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMEROORDINEOTP', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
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
	
	--SUPPORTIAGGIUNTIVISECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SUPPORTIAGGIUNTIVISECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SUPPORTIAGGIUNTIVISECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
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
ID ordine: @NUMEROORDINESUPPORTI@
<BR>
Tipo supporto: @DISPOSITIVOSUPPORTI@
<BR>
Quantità: @QUANTITASUPPORTI@
<BR>
Durata: @DURATASUPPORTI@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTI@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVISECTION}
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
{CREDENZIALESPIDSECTION=OFF}
{/CREDENZIALESPIDSECTION}
{SUPPORTIAGGIUNTIVISECTION=ON}
<B>SUPPORTI AGGIUNTIVI</B>
<BR>
ID ordine: @NUMEROORDINESUPPORTI@
<BR>
Tipo supporto: @DISPOSITIVOSUPPORTI@
<BR>
Quantità: @QUANTITASUPPORTI@
<BR>
Durata: @DURATASUPPORTI@
<BR>
Prezzo: @IMPORTOSENZAIVASUPPORTI@ euro iva esclusa
<BR>
Costo spedizione: @IMPORTOSPEDIZIONESENZAIVASUPPORTI@ euro iva esclusa
<BR><BR>
{/SUPPORTIAGGIUNTIVISECTION}
{SUPPORTIAGGIUNTIVISECTION=OFF}
{/SUPPORTIAGGIUNTIVISECTION}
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
{RICONOSCIMENTODEVISUSECTION=OFF}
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
