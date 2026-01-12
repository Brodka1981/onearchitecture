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
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')

	----------------------------------------------------
	-------- SubConservation Payment Reminder ----------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 77

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity SubConservation Payment Reminder')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity SubConservation Payment Reminder', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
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

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Ordine DocFly - Conservazione Sostitutiva nr: @NUMEROORDINE@ in attesa pagamento'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR>
ti ricordiamo che il tuo ordine nr: @NUMEROORDINE@ del @DATAORDINE@ per il servizio DocFly - Conservazione Sostitutiva di Euro @IMPORTOIVANCLUSA@ iva inclusa, risulta essere in attesa pagamento.
<BR><BR>
Questo è un avviso automatico con il quale ti invitiamo a concludere l''avvenuto pagamento, nel caso questo sia già stato eseguito, puoi ignorare questa comunicazione.
<BR><BR>
<B>Come concludere il pagamento</B>
<BR>
All''interno della tua Area Clienti, accessibile con login e password Aruba, potrai visualizzare lo stato dei servizi ordinati e:
<BR>
•	Pagare subito il tuo ordine con carta di credito o PayPal;
<BR>
•	Accedere all''area "Pagamenti" e consultare tutte le informazioni utili per eseguire il pagamento offline (bonifico o bollettino postale).
<BR><BR>
Ti ricordiamo che i servizi da te richiesti potranno essere attivati solo in seguito alla ricezione e registrazione del pagamento da parte di Aruba, che ti verrà notificato tramite email.
<BR><BR>
<A HREF="http://www.pec.it" TARGET="_blank">ACCEDI ALL''AREA CLIENTI</A>
<BR><BR>
Per maggiori informazioni su modalità e tempistiche per il pagamento dei servizi Aruba puoi consultare <A HREF="https://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx" TARGET="_blank">le nostre guide</A>.
<BR><BR>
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
	set @TemplateTitle_DEFAULT = 'Ordine DocFly - Conservazione Sostitutiva nr: @NUMEROORDINE@ in attesa pagamento'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,
<BR>
ti ricordiamo che il tuo ordine nr: @NUMEROORDINE@ del @DATAORDINE@ per il servizio DocFly - Conservazione Sostitutiva di Euro @IMPORTOIVANCLUSA@ iva inclusa, risulta essere in attesa pagamento.
<BR><BR>
Questo è un avviso automatico con il quale ti invitiamo a concludere l''avvenuto pagamento, nel caso questo sia già stato eseguito, puoi ignorare questa comunicazione.
<BR><BR>
<B>Come concludere il pagamento</B>
<BR>
All''interno della tua Area Clienti, accessibile con login e password Aruba, potrai visualizzare lo stato dei servizi ordinati e:
<BR>
•	Pagare subito il tuo ordine con carta di credito o PayPal;
<BR>
•	Accedere all''area "Pagamenti" e consultare tutte le informazioni utili per eseguire il pagamento offline (bonifico o bollettino postale).
<BR><BR>
Ti ricordiamo che i servizi da te richiesti potranno essere attivati solo in seguito alla ricezione e registrazione del pagamento da parte di Aruba, che ti verrà notificato tramite email.
<BR><BR>
<A HREF="http://www.pec.it" TARGET="_blank">ACCEDI ALL''AREA CLIENTI</A>
<BR><BR>
Per maggiori informazioni su modalità e tempistiche per il pagamento dei servizi Aruba puoi consultare <A HREF="https://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx" TARGET="_blank">le nostre guide</A>.
<BR><BR>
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
