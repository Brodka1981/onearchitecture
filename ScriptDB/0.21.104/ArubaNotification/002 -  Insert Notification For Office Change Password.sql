USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	----------------------------------------------------
	---------- Office365 Change Password -------------
	----------------------------------------------------
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int = 1
	DECLARE @modifiedBy nvarchar(50) = N'system'
	DECLARE @notificationTypeId int = 121
	DECLARE @companyId int = 1
	DECLARE @brandId int = 2
	DECLARE @notificationDescription varchar(100) = N'Office365 Change Password'	
	DECLARE @insertedParameterTypeID_string int = (SELECT ParameterTypeID FROM ParameterTypes WHERE Description = N'string')	
	DECLARE @languageID_IT int = (select LanguageID from Languages where LOWER(IsoCode) = 'it')
	DECLARE @insertedNotificationId int
	DECLARE @mailFormat VARCHAR(50) = 'Html'

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM NotificationTypes WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO NotificationTypes VALUES (@notificationTypeId, @notificationDescription)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM Notification WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO Notification (Description, CompanyID, BrandID, NotificationTypeID, ProductFamilyID,[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@notificationDescription, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM Notification WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	DECLARE @ParameterName NVARCHAR(50)	
	SET @ParameterName = N'SERVICENAME'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	SET @ParameterName = N'OFFICE365OFFER'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	SET @ParameterName = N'OFFICE365USERNAME'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	SET @ParameterName = N'OFFICE365PASSWORD'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
		
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Nuova password per l''account @OFFICE365USERNAME@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR><BR>
Ti riportiamo di seguito la tua nuova password per accedere al <a href="https://portal.office.com">portale Office</a> relativa all’utente @OFFICE365USERNAME@:
<BR><BR>
@OFFICE365PASSWORD@
<BR><BR>
Al tuo primo accesso sul portale ti verrà richiesto di modificarla.
<BR><BR>
Cordiali Saluti<BR>
___________________________<BR>
Customer Care Aruba S.p.A.<BR>
<a href="https://www.aruba.it/">www.aruba.it</a><BR>
<a href="http://assistenza.aruba.it/">assistenza.aruba.it</a><BR>
___________________________<BR>

'

	IF NOT EXISTS (SELECT * FROM NotificationTemplate WHERE NotificationID = @insertedNotificationId AND LanguageID = @languageID_IT AND ChannelID =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO NotificationTemplate (NotificationID, LanguageID, ChannelID, MailFormat, TemplateTitle, TemplateContent)
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,@mailFormat,@TemplateTitle_IT,@TemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT,
			   MailFormat = @mailFormat
		 WHERE NotificationID = @insertedNotificationId 
		   AND LanguageID = @languageID_IT 
		   AND ChannelID =  @mailDeliveryChannelID
	END
	
GO	
COMMIT
GO
