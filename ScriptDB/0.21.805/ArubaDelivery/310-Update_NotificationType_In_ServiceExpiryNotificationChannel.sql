USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

BEGIN TRANSACTION
GO

DECLARE @SD_NOTIFICATIONTYPE NVARCHAR(150) = 'ExpiringServices_SD'
DECLARE @DOM_NOTIFICATIONTYPE NVARCHAR(150) = 'ExpiringServices_DOM'

UPDATE ServiceExpiryNotificationChannel
SET    [AN2NotificationTypeSingle] = @SD_NOTIFICATIONTYPE,
       AN2NotificationTypeMultiple = @SD_NOTIFICATIONTYPE
WHERE  ChannelType = 'SMS'
       AND ProductCode = 'SD'

UPDATE ServiceExpiryNotificationChannel
SET    [AN2NotificationTypeSingle] = @DOM_NOTIFICATIONTYPE,
       AN2NotificationTypeMultiple = @DOM_NOTIFICATIONTYPE
WHERE  ChannelType = 'SMS'
       AND ProductCode = 'DOM'

COMMIT
GO