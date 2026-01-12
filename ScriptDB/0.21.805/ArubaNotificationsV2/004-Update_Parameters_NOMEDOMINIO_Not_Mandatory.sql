SET XACT_ABORT ON

BEGIN TRAN

USE [ArubaNotificationV2]

GO

UPDATE p
SET    p.IsMandatory = 0
FROM   ArubaNotificationV2.dbo.Parameters p
       INNER JOIN ArubaNotificationV2.dbo.Notifications n
               ON p.NotificationID = n.NotificationID
       INNER JOIN ArubaNotificationV2.dbo.NotificationTypes nt
               ON n.NotificationTypeID = nt.NotificationTypeID
WHERE  p.ParameterName = 'NOMEDOMINIO'
       AND nt.NotificationTypeCode = 'ExpiringServices_DOM' 

COMMIT TRAN

GO