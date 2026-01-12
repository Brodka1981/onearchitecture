USE [ArubaDelivery]
GO

UPDATE [dbo].[ServiceExpiryNotificationChannel]
   SET [IsEnabled] = 1
 WHERE ChannelType = 'SMS'
  AND ProductCode = 'SD'
GO


