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
	DECLARE @insertedParameterTypeID_section int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')

	----------------------------------------------------
	---------- Cloud Recharge Orders Saved -------------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 115

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'ESecurity Spid Order Upselling OTP Confirmation Mail')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Spid Order Upselling OTP Confirmation Mail', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
		
		UPDATE [dbo].[Notification]
		SET [DefaultSender] = @defaultSender
		WHERE [NotificationID] = @insertedNotificationId
	END
	
	-- Parameters
	--ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTAL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTAL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTAL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--TOTALWITHVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--ORDERDATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--OTPDETAIL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OTPDETAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OTPDETAIL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Aruba ID - Conferma ordine nr°: @ORDERID@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
	Gentile Cliente,<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: <b>@ORDERID@</b><br/>
Data Ordine: <b>@ORDERDATE@</b><br/>
Totale: <b>@TOTALWITHVAT@ Euro iva inclusa</b><br/>
<br/>
<b>PAGAMENTO</b><br/>
Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href=''http://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx''>apposite guide</a>.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con login @aruba.it e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>SUPPORTI AGGIUNTIVI</b><br/>
<br/>
@OTPDETAIL@
<br/>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br/>
<br/>'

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
	set @TemplateTitle_DEFAULT = 'Aruba ID - Conferma ordine nr°: @ORDERID@'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
	Gentile Cliente,<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: <b>@ORDERID@</b><br/>
Data Ordine: <b>@ORDERDATE@</b><br/>
Totale: <b>@TOTALWITHVAT@ Euro iva inclusa</b><br/>
<br/>
<b>PAGAMENTO</b><br/>
Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle <a href=''http://guide.pec.it/pagamento-e-fatturazione/gestione-pagamenti/modalita-di-pagamento-e-tempistiche-di-accredito.aspx''>apposite guide</a>.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con login @aruba.it e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>SUPPORTI AGGIUNTIVI</b><br/>
<br/>
@OTPDETAIL@
<br/>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="www.pec.it">www.pec.it</a><br /> 
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><br />
____________________________<br/>
<br/>'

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
