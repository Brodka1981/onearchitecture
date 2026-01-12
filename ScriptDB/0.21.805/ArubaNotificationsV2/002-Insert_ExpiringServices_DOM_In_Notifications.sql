SET XACT_ABORT ON

BEGIN TRAN

USE [ArubaNotificationV2]

GO

IF EXISTS (SELECT 1
           FROM   NotificationTypes
           WHERE  NotificationTypeCode = 'ExpiringServices_SD')
  BEGIN
      UPDATE n
      SET    Description = 'Expiring dedicated server notification'
      FROM   Notifications AS n
             INNER JOIN NotificationTypes nt
                     ON n.NotificationTypeID = nt.NotificationTypeID
      WHERE  nt.NotificationTypeCode = 'ExpiringServices_SD'
  END

DECLARE @ExpiringService_ServiceTypeID INT,
        @DOM_NotificationTypeID        INT

SELECT @ExpiringService_ServiceTypeID = ServiceTypeID
FROM   ServiceTypes
WHERE  ServiceTypeCode = 'ExpiringServices'

SELECT @DOM_NotificationTypeID = NotificationTypeID
FROM   NotificationTypes
WHERE  NotificationTypeCode = 'ExpiringServices_DOM'

IF ( @DOM_NotificationTypeID IS NOT NULL )
   AND NOT EXISTS (SELECT 1
                   FROM   Notifications
                   WHERE  ServiceTypeID = @ExpiringService_ServiceTypeID
                          AND NotificationTypeID = @DOM_NotificationTypeID)
  BEGIN
      INSERT INTO Notifications
                  (ServiceTypeID,NotificationTypeID,Description,MaxRetries,CreatedOnUtc,CreatedBy,ModifiedOnUtc,ModifiedBy,CertificationTypeID,Priority,QueueID)
      VALUES      (@ExpiringService_ServiceTypeID,@DOM_NotificationTypeID,'Expiring Hosting Notification',10,Getutcdate(),'admin-infrastructure@aruba.it','','',0,2,2)
  END

COMMIT TRAN

GO
