use ArubaNotification

declare @NotificationTypeId int = 81
declare @LanguageIsoCode varchar(8) = 'default'
declare @ChannelId int = 2
declare @TemplateTitle nvarchar(1000) = 'SMS for Cloud Computing password reset'
declare @TemplateContent nvarchar(max) = 'Aruba Cloud Reset Code - @PASSWORD_RESETCODE@'

declare @NotificationId int
declare @LanguageId int

SELECT @NotificationId = max(NotificationID) from Notification where NotificationTypeID = @NotificationTypeId   
SELECT @LanguageId = max(LanguageId) from Languages where IsoCode = @LanguageIsoCode   

update NotificationTemplate
   set TemplateTitle = @TemplateTitle,
       TemplateContent = @TemplateContent
 where NotificationID = @NotificationId
   and LanguageID = @LanguageId
   and ChannelID = @ChannelId
