SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO


IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryChannels] WHERE [ChannelID] = 3)
BEGIN

	INSERT INTO [DeliveryChannels] ([ChannelID], [Name]) VALUES (3, 'Push')
END


IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryProviderTypes] WHERE [ProviderTypeID] = 3)
BEGIN

	INSERT INTO [DeliveryProviderTypes]
           ([ProviderTypeID]
           ,[ChannelID]
           ,[ProviderName]
           ,[CreatedOnUtc]
           ,[CreatedBy])
     VALUES
           (3
           ,3
           ,'FCM'
           ,GETUTCDATE()
           ,'Release: "NotificationsV2_Rev11"')
END

COMMIT
GO
