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
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 102

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'Office365 Upgraded')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Office365 Upgraded', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NUMERO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NUMERO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NOMESERVIZIO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NOMESERVIZIO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DOMINIOSCELTO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DOMINIOSCELTO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

		IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATASCADENZA')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATASCADENZA', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
		----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Conferma Attivazione Nr° @IDORDINE@ - Utenti aggiuntivi'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR>
ti confermiamo l''avvenuta attivazione di @NUMERO@ utenti aggiuntivi per il servizio @NOMESERVIZIO@, su @DOMINIOSCELTO@ con scadenza il @DATASCADENZA@.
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
	set @TemplateTitle_DEFAULT =  'Conferma Attivazione Nr° @IDORDINE@ - Utenti aggiuntivi'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,
<BR>
ti confermiamo l''avvenuta attivazione di @NUMERO@ utenti aggiuntivi per il servizio @NOMESERVIZIO@, su @DOMINIOSCELTO@ con scadenza il @DATASCADENZA@.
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
