USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRAN

DECLARE @modifiedBy NVARCHAR(50) = 'system'
DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE IsoCode = 'it')
--DECLARE @languageID_EN INT = (SELECT LanguageID FROM Languages WHERE IsoCode = 'en')
DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE IsoCode = 'default')
	
DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	
DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')
DECLARE @insertedParameterTypeID_int INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'int')
DECLARE @insertedParameterTypeID_section INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'section')

DECLARE @notificationTypeId INT = 158
DECLARE @companyId INT = 1
DECLARE @brandId INT = 2
declare @Name nvarchar(50) = N'Sms Trendoo Admin Send Sms Alert'

IF NOT EXISTS (SELECT 1 FROM NotificationTypes WHERE NotificationTypeID = @notificationTypeId)
	insert into NotificationTypes (NotificationTypeID, NotificationTypeDescription) 
	select @notificationTypeId, @Name
	
DECLARE @NotificationId INT	
select @NotificationId = NotificationID 
from [Notification]
where NotificationTypeID = @notificationTypeId 
	AND CompanyID = @companyId 
	AND ProductID IS NULL 
	AND ProductFamilyID IS NULL 
	AND ServiceTypeID IS NULL

IF @NotificationId is null
BEGIN
	insert into [Notification] ([Description], [CompanyID], [BrandID], [NotificationTypeID], [ProductFamilyID], [ProductID], [CreatedOnUtc], [CreatedBy])
	select @Name, @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy
	SET @NotificationId = SCOPE_IDENTITY()
END

IF NOT EXISTS (select * from [Parameters] where NotificationID = @NotificationId AND ParameterName = 'ErrorMsg')
	insert into [Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy)
	select @NotificationId, 'ErrorMsg', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL

DECLARE @templateTitle NVARCHAR(MAX) = N'SMS: Sospetta violazione account arubaAdmin'
DECLARE @templateContent NVARCHAR(MAX) = N'<html>
  <head>
      <title>SMS Notification</title>
  </head>
  <body>
    <p>Si notifica a reparto sicurezza che in data @ErrorMsg@ è si è verificato un evento con codice SMS001</p>
	<p>Questo messaggio e i suoi allegati sono indirizzati esclusivamente ai destinatari. Qualsiasi suo utilizzo, comunicazione o diffusione non autorizzata sono rigorosamente vietate.<br/>
	   Qualora il presente messaggio Le fosse pervenuto per errore, Le saremmo grati se ne distruggesse ogni copia e comunicasse al mittente l''errata ricezione.<br/>
	   MailTo: <a hRef="mailto:monitoraggioeventisms@staff.aruba.it">monitoraggioeventisms@staff.aruba.it</a></p>
  </body>
</html>'

-- itallian
IF NOT EXISTS (select * from NotificationTemplate where NotificationID = @NotificationId AND LanguageID = @languageID_IT AND ChannelID = @mailDeliveryChannelID)
	insert into NotificationTemplate ([NotificationID], [LanguageID], [ChannelID], [MailFormat], [TemplateTitle], [TemplateContent], CreatedBy, CreatedOnUtc)
	select @NotificationId, @languageID_IT, @mailDeliveryChannelID, 'Html', @templateTitle, @templateContent, @modifiedBy, getdate()
ELSE
	UPDATE NotificationTemplate
	SET   TemplateContent = @templateContent
		, TemplateTitle = @templateTitle
		, MailFormat = 'Html'
		, ModifiedOnUtc = getdate()
		, ModifiedBy = @modifiedBy
	WHERE [NotificationID] = @NotificationId 
		AND [LanguageID] = @languageID_IT 
		AND [ChannelID] =  @mailDeliveryChannelID

-- default language
IF NOT EXISTS (select * from NotificationTemplate where NotificationID = @NotificationId AND LanguageID = @languageID_Default AND ChannelID = @mailDeliveryChannelID)
	insert into NotificationTemplate ([NotificationID], [LanguageID], [ChannelID], [MailFormat], [TemplateTitle], [TemplateContent], CreatedBy, CreatedOnUtc)
	select @NotificationId, @languageID_Default, @mailDeliveryChannelID, 'Html', @templateTitle, @templateContent, @modifiedBy, getdate()
ELSE
	UPDATE NotificationTemplate
	SET   TemplateContent = @templateContent
		, TemplateTitle = @templateTitle
		, MailFormat = 'Html'
		, ModifiedOnUtc = getdate()
		, ModifiedBy = @modifiedBy
	WHERE [NotificationID] = @NotificationId 
		AND [LanguageID] = @languageID_Default 
		AND [ChannelID] =  @mailDeliveryChannelID

COMMIT TRAN
GO
