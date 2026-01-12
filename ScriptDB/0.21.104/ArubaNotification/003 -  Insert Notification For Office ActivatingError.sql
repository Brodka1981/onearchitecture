USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	----------------------------------------------------
	---------- Office365 Activating Error -------------
	----------------------------------------------------
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int = 1
	DECLARE @modifiedBy nvarchar(50) = N'system'
	DECLARE @notificationTypeId int = 122
	DECLARE @companyId int = 1
	DECLARE @brandId int = 2
	DECLARE @notificationDescription varchar(100) = N'Office365 Activating Error'	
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
	SET @ParameterName = N'NOMEDOMINIO'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	SET @ParameterName = N'NOMELICENZA'
	IF NOT EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO Parameters
		VALUES (@insertedNotificationId, @ParameterName, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	SET @ParameterName = N'NOMESERVIZIO'
	IF EXISTS (SELECT * FROM Parameters WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		DELETE FROM Parameters
		WHERE NotificationID = @insertedNotificationId
		AND ParameterName = @ParameterName
		AND ParameterTypeID = @insertedParameterTypeID_string
	END
		
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = '@NOMELICENZA@: mancata attivazione servizio'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,
<BR><BR>
Ti informiamo che per la licenza @NOMELICENZA@ non è stato possibile configurare il dominio @NOMEDOMINIO@ da te scelto in quanto risulta già associato a un servizio Microsoft.
<BR><BR>
Ti invitiamo a <a href="http://assistenza.aruba.it/">contattare l''assistenza</a>.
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
