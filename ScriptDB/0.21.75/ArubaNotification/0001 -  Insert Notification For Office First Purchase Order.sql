USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	----------------------------------------------------
	---------- Cloud Recharge Orders Saved -------------
	----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 99

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'Office365 First Purchase Order Saved')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Office365 First Purchase Order Saved', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	--SERVICENAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SERVICENAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SERVICENAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--ORDERDATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ORDERDETAILS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDETAILS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDETAILS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--TOTALWITHVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Conferma Ordine Servizio @SERVICENAME@ Nr° @ORDERID@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR>
la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @ORDERDATE@.
<BR>
<BR>
RIEPILOGO ORDINE
<BR>
@ORDERDETAILS@
<BR>
<BR>
<BR>
IMPORTO TOTALE
Importo: @TOTALWITHVAT@ Euro
<BR>
<BR>
ATTIVAZIONE
<BR>
La conferma di attivazione sarà inviata all''indirizzo e-mail di riferimento, a seguito della registrazione del pagamento da parte di Aruba.
<BR>
<BR>
Cordiali saluti
<BR>_____________________________________________
<BR>Customer Care Aruba S.p.A.
<BR>
<BR>
<a href=''http://www.aruba.it''>www.aruba.it</a><BR>
<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><BR>
_____________________________________________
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
	set @TemplateTitle_DEFAULT = 'Conferma Ordine Servizio @SERVICENAME@ Nr° @ORDERID@'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,
<BR>
la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @ORDERDATE@.
<BR>
<BR>
RIEPILOGO ORDINE
<BR>
@ORDERDETAILS@
<BR>
<BR>
<BR>
IMPORTO TOTALE
Importo: @TOTALWITHVAT@ Euro
<BR>
<BR>
ATTIVAZIONE
<BR>
La conferma di attivazione sarà inviata all''indirizzo e-mail di riferimento, a seguito della registrazione del pagamento da parte di Aruba.
<BR>
<BR>
Cordiali saluti
<BR>_____________________________________________
<BR>Customer Care Aruba S.p.A.
<BR>
<BR>
<a href=''http://www.aruba.it''>www.aruba.it</a><BR>
<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><BR>
_____________________________________________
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
