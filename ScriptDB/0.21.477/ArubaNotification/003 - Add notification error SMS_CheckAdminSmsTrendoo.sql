USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRAN

DECLARE @modifiedBy NVARCHAR(50) = 'system'
--DECLARE @languageID_IT INT = (SELECT LanguageID FROM Languages WHERE IsoCode = 'it')
--DECLARE @languageID_EN INT = (SELECT LanguageID FROM Languages WHERE IsoCode = 'en')
DECLARE @languageID_Default INT = (SELECT LanguageID FROM Languages WHERE IsoCode = 'default')
	
DECLARE @mailDeliveryChannelID INT = (SELECT ID FROM DeliveryChannels WHERE Name = 'Mail')
	
DECLARE @insertedParameterTypeID_string INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'string')
DECLARE @insertedParameterTypeID_int INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'int')
DECLARE @insertedParameterTypeID_section INT = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = 'section')

DECLARE @notificationTypeId INT = 159
DECLARE @companyId INT = 1
DECLARE @brandId INT = 2
declare @Name nvarchar(50) = N'Sms Trendoo Admin Check Sms Error'

If not exists (select * from NotificationTypes where NotificationTypeID = @notificationTypeId)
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

DECLARE @templateTitle NVARCHAR(MAX) = N'Trendoo SMS: An error occurs while checking admin account'
DECLARE @templateContent NVARCHAR(MAX) = N'<html>
  <head>
      <title>Trendoo SMS Notification</title>
  </head>
  <body>
    <b>An error occurred:</b><br/>
	@ErrorMsg@
  </body>
</html>'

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
