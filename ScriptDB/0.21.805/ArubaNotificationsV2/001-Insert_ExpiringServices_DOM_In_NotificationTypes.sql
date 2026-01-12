SET XACT_ABORT ON

BEGIN TRAN

USE [ArubaNotificationV2]

GO

IF NOT EXISTS (SELECT 1
               FROM   NotificationTypes
               WHERE  NotificationTypeCode = 'ExpiringServices_DOM')
  BEGIN
      UPDATE NotificationTypes
      SET    NotificationTypeCode = 'ExpiringServices_SD',Description = 'Expiring dedicated server notification'
      WHERE  NotificationTypeCode = 'ExpiringServices'

      INSERT INTO NotificationTypes
                  (NotificationTypeCode,Description,CreatedOnUtc,CreatedBy,ModifiedOnUtc,ModifiedBy)
      VALUES      ('ExpiringServices_DOM','Expiring Hosting Notification',Getutcdate(),'admin-infrastructure@aruba.it',NULL,NULL)
  END

COMMIT TRAN

GO
