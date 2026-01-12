USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_section int
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1

	DECLARE @smsDeliveryChannelID int
	SET @smsDeliveryChannelID = 2
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')

	DECLARE @notificationTypeId int
	SET @notificationTypeId = 96

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Vies Daily Report'

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @NotificationTypeDesc)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@NotificationTypeDesc, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	--DATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATE_TODAY')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATE_TODAY', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--VAT_TABLE_ROWS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VAT_TABLE_ROWS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VAT_TABLE_ROWS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	----------------------------------------------------
	-------------------- MAIL DEF -----------------------
	----------------------------------------------------

	declare @TemplateTitle_DEF nvarchar(max)
	set @TemplateTitle_DEF = 'Report clienti non validati da VIES - @DATE_TODAY@'
	
	declare @TemplateContent_DEF nvarchar(max)
	set @TemplateContent_DEF = '
	<p>Non è stato possibile attivare da Viess i seguenti clienti.</p>

	<br/>

	<style>
		table {
				border-collapse: collapse;
				width: 30%;
		}
		th, td {
			padding: 10px;
		}
		table, th, td {
			 border: 1px solid black;
			 text-align: left;
		}
	</style>

	<table>
	<tr>
	<th>Login</th>
	<th>P.IVA</th>
	</tr>
	@VAT_TABLE_ROWS@
	</table>
	
	<br/>

	<p>
	Tali clienti dovranno essere ricontattati ed eventualmente riverificata la loro Partita IVA tramite Viess all’indirizzo:
	<a href="http://ec.europa.eu/taxation_customs/vies/vieshome.do?locale=it">http://ec.europa.eu/taxation_customs/vies/vieshome.do?locale=it</a><br/>
	Se Viess non valida la Partita IVA è necessario farsi inviare documentazione che attesti validità della partita IVA ed eventualmente forzare l’attivazione tramite apposita procedura.
	</p>
	'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_DEF,@TemplateContent_DEF )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEF,
		       TemplateTitle = @TemplateTitle_DEF,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

GO	
COMMIT
GO
