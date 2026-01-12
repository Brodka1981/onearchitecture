USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @insertedNotificationId int;
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_EN int
	SET @languageID_EN = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'en')
	
	DECLARE @languageID_FR int
	SET @languageID_FR = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'fr')
	
	DECLARE @languageID_ES int
	SET @languageID_ES = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'es')
		
    DECLARE @languageID_DEF int
	SET @languageID_DEF = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
		
	DECLARE @smsDeliveryChannelID int
	SET @smsDeliveryChannelID = 2
	

	-----------------------------------------------------------------------		
	---------- Cloud coupon try-and-buy                       -------------
	-----------------------------------------------------------------------		
	DECLARE @notificationTypeId int = 85;
	
	DECLARE @companyId int
	SET @companyId = 1

	DECLARE @brandId int
	SET @brandId = 2

	SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)

	----- ITALIANO ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_IT nvarchar(max) = 'Grazie per aver scelto i servizi Cloud Aruba, ti confermiamo l''assegnazione di un voucher di Euro @VOUCHERVALUE@, CODICE: @VOUCHERCODE@ attivalo su: www.cloud.it/voucher'

	-- Template
	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent_IT
	 WHERE [NotificationID] = @insertedNotificationId 
	   AND [LanguageID] = @languageID_IT 
	   AND [ChannelID] =  @smsDeliveryChannelID
	
	----- INGLESE ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_EN nvarchar(max) = 'Thank you for choosing Aruba Cloud services. You have been awarded a voucher worth @VOUCHERVALUE@ Euro, CODE: @VOUCHERCODE@ activate it here: www.arubacloud.com/voucher'

	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent_EN
	 WHERE [NotificationID] = @insertedNotificationId 
	   AND [LanguageID] = @languageID_EN 
	   AND [ChannelID] =  @smsDeliveryChannelID
	
	----- FRANCESE ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_FR nvarchar(max) = 'Merci d''avoir choisi les services Aruba Cloud. Vous avez gagné un bon d''une valeur de @VOUCHERVALUE@ euros, CODE: @VOUCHERCODE@ activez-le sur: www.arubacloud.fr/voucher'
	
	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent_FR
	 WHERE [NotificationID] = @insertedNotificationId 
	   AND [LanguageID] = @languageID_FR 
	   AND [ChannelID] =  @smsDeliveryChannelID
	
    ----- SPAGNOLO ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_ES nvarchar(max) = 'Gracias para seleccionar los servicios Cloud Aruba, te hemos asignado un cupon de Euros @VOUCHERVALUE@, CODICE: @VOUCHERCODE@ activelo en: www.arubacloud.es/voucher'

	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent_ES
	 WHERE [NotificationID] = @insertedNotificationId 
	   AND [LanguageID] = @languageID_ES
	   AND [ChannelID] =  @smsDeliveryChannelID
	   
	----- DEFAULT ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_DEF nvarchar(max) = 'Thank you for choosing Aruba Cloud services. You have been awarded a voucher worth @VOUCHERVALUE@ Euro, CODE: @VOUCHERCODE@ activate it here: www.arubacloud.com/voucher'

	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent_DEF
	 WHERE [NotificationID] = @insertedNotificationId 
	   AND [LanguageID] = @languageID_DEF 
	   AND [ChannelID] =  @smsDeliveryChannelID


GO	
COMMIT
GO
