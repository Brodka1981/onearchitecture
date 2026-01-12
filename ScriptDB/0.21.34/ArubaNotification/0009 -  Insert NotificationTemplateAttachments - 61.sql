USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @defaultIsoCode nvarchar(50)
	SET @defaultIsoCode = N'default'


	----------------------------------------------------
	------------ Insert default language ---------------
	----------------------------------------------------

		DECLARE @notificationTypeID int
		SET @notificationTypeID = 61

		DECLARE @company int
		SET @company = 1
	
		DECLARE @notificationID int
		SET @notificationID = (select [NotificationID] from [Notification] where [NotificationTypeID] = @notificationTypeID and [CompanyID] = @company)

	
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplateAttachments] where NotificationID=@NotificationID )
	BEGIN

		DECLARE @languageId int
		SET @languageId = (select [LanguageID] from [Languages] where [IsoCode] = 'it')
	
		DECLARE @ChannelID int
		set @ChannelID = (SELECT [ID]  FROM [dbo].[DeliveryChannels] where name='Mail')
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\CGC_Download.pdf')
		
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\Informativa_Download.pdf')
		
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\Aruba_Use_Policy.pdf')
		
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\SLA_Aruba_Cloud_Computing.pdf')




		SET @languageId = (select [LanguageID] from [Languages] where [IsoCode] = 'default')


				INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\CGC_Download.pdf')
		
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\Informativa_Download.pdf')
		
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\Aruba_Use_Policy.pdf')
		
		
		INSERT INTO [dbo].[NotificationTemplateAttachments]
		   ([NotificationID]
		   ,[LanguageID]
		   ,[ChannelID]
		   ,[AttachmentFileName])
		VALUES
		   (@notificationID
		   ,@languageId
		   ,@ChannelID
		   ,'contratti_aruba_it\sharecontratti\Cloud\SLA_Aruba_Cloud_Computing.pdf')
		
	END
	GO
COMMIT

