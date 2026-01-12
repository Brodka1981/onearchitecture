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
	SET @notificationTypeId = 73

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'Created customer ESecurity')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (N'ESecurity Customer Created', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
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
	--LOGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--PASSWORD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORD', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Grazie per esserti iscritto su Aruba!
<BR>
Di seguito i tuoi codici di accesso personali:
<BR>
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@
<BR>
<BR>Potrai utilizzare questi parametri per accedere all’Area Clienti e controllare lo stato dei tuoi ordini e i servizi attivi.
<BR><BR>
Ti ricordiamo inoltre che potrai utilizzare gli stessi dati per l’acquisto, la gestione o il rinnovo di ulteriori servizi Aruba.
<br><br>
Cordiali saluti
<br>
_____________________________________________
<br>Customer Care Aruba S.p.A.
<br><a href="http://www.pec.it" target="_blank">http://www.pec.it</a>
<br><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a>
<br>
_____________________________________________
<br>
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
	set @TemplateTitle_DEFAULT = 'Benvenuto, ti confermiamo l‘iscrizione su Aruba'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Grazie per esserti iscritto su Aruba!
<BR>
Di seguito i tuoi codici di accesso personali:
<BR>
<BR>Login: @LOGIN@
<BR>Password: @PASSWORD@
<BR>
<BR>Potrai utilizzare questi parametri per accedere all’Area Clienti e controllare lo stato dei tuoi ordini e i servizi attivi.
<BR><BR>
Ti ricordiamo inoltre che potrai utilizzare gli stessi dati per l’acquisto, la gestione o il rinnovo di ulteriori servizi Aruba.
<br><br>
Cordiali saluti
<br>
_____________________________________________
<br>Customer Care Aruba S.p.A.
<br><a href="http://www.pec.it" target="_blank">http://www.pec.it</a>
<br><a href="http://assistenza.aruba.it" target="_blank">http://assistenza.aruba.it</a>
<br>
_____________________________________________
<br>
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
