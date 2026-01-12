SET XACT_ABORT ON

USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[AvailableLanguage] WHERE LanguageCode = 'IT')
BEGIN
	INSERT INTO [dbo].[AvailableLanguage]
           ([LanguageCode]
           ,[LanguageName])
     VALUES
           ('IT'
           ,'Italiano')
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceExpiryNotificationConfiguration] WHERE ProductCode = 'SD')
BEGIN
	INSERT INTO [dbo].[ServiceExpiryNotificationConfiguration]
			   ([ProductCode]
			   ,[ProductName]
			   ,[ProductType]
			   ,[UserDataSourceType]
			   ,[UserDataSourceIdentifier]
			   ,[ServiceDataSourceType]
			   ,[ServiceDataSourceIdentifier]
			   ,[DefaultLanguageCode])
		 VALUES
			   ('SD'
			   ,'Server Dedicati'
			   ,'Expiry'
			   ,'StoredProc'
			   ,'[Technorail].[dbo].[USP_GetCustomerServiceContacts_SD]'
			   ,'StoredProc'
			   ,'[Technorail].[dbo].[USP_GetServicesToNotify_SD]'
			   ,'IT')
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceExpiryNotificationChannel] WHERE ProductCode = 'SD' AND ChannelType = 'SMS')
BEGIN

	INSERT INTO [dbo].[ServiceExpiryNotificationChannel]
			   ([ChannelType]
			   ,[ProductCode]
			   ,[AN2CompanyId]
			   ,[AN2ServiceType]
			   ,[AN2NotificationTypeSingle]
			   ,[AN2NotificationTypeMultiple]
			   ,[SendOnWeekDays]
			   ,[SendBetweenHours]
			   ,[IsEnabled])
		 VALUES
			   ('SMS'
			   ,'SD'
			   ,'1'
			   ,'ExpiringServices'
			   ,'ExpiringServices'
			   ,null
			   ,'MON-FRI'
			   ,'10:00-12:00'
			   ,0)
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceExpiryNotificationWindow] WHERE ProductCode = 'SD' AND ChannelType = 'SMS' AND WindowID = 'B1825164-6945-47B2-B898-50C3E76C37F8')
BEGIN

	INSERT INTO [dbo].[ServiceExpiryNotificationWindow]
			   ([ChannelType]
			   ,[ProductCode]
			   ,[WindowID]
			   ,[Threshold]
			   ,[Duration])
		 VALUES
			   ('SMS'
			   ,'SD'
			   ,'B1825164-6945-47B2-B898-50C3E76C37F8'
			   ,7
			   ,7)
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceExpiryNotificationChannelRecipient] WHERE ProductCode = 'SD' AND ChannelType = 'SMS')
BEGIN 

	INSERT INTO [dbo].[ServiceExpiryNotificationChannelRecipient]
           ([ChannelType]
           ,[ProductCode]
           ,[RecipientCode]
           ,[Index])
     VALUES
           ('SMS'
           ,'SD'
           ,'AccountCell'
           ,1),
		   ('SMS'
           ,'SD'
           ,'AccountPhone'
           ,2),
		   ('SMS'
           ,'SD'
           ,'InvoicingCell'
           ,3),
		   ('SMS'
           ,'SD'
           ,'InvoicingPhone'
           ,4)

END
GO